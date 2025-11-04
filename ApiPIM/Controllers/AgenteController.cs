/*
-----------------------------------------------------------------
-- AgenteController.cs (Versão 4 - IA Proativa)
--
-- Esta versão corrige o "prompt" (systemInstruction) para que
-- a IA gere ativamente os campos (título, prioridade) em vez
-- de perguntar por eles ao cliente.
-----------------------------------------------------------------
*/

using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using ApiPIM.Data;
using ApiPIM.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiPIM.Controllers
{
    // ---
    // DTO de Pedido (vinda do Frontend)
    // ---
    public class PedidoAgenteChat
    {
        public string Texto { get; set; } = "";
        public int? IdSessao { get; set; } = null;

        // TODO: Substituir pela autenticação do Token JWT
        public int IdClienteTeste { get; set; } = 1;
    }

    // ---
    // DTO de Resposta (enviada para o Frontend)
    // ---
    public class RespostaAgenteChat
    {
        public int IdSessao { get; set; }
        public string RespostaTexto { get; set; } = "";
        public object? ChamadoCriado { get; set; } = null;
        public string Remetente { get; set; } = "model";
    }


    [ApiController]
    [Route("api/[controller]")]
    public class AgenteController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly PIMContext _context;
        private readonly string _apiKey;

        // TODO: Substituir este ID fixo pela autenticação do Token JWT
        private const int ID_CLIENTE_TESTE_FIXO = 1;

        public AgenteController(IHttpClientFactory httpClientFactory, PIMContext context, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
            _apiKey = configuration["GoogleApiKey"] ?? "";
        }

        [HttpPost("processarChat")]
        public async Task<IActionResult> ProcessarChat([FromBody] PedidoAgenteChat pedido)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                return StatusCode(500, "A chave 'GoogleApiKey' não foi encontrada.");
            }
            if (pedido == null || string.IsNullOrEmpty(pedido.Texto))
            {
                return BadRequest("O pedido deve conter 'texto'.");
            }

            // ---
            // 1. CARREGAR OU CRIAR A SESSÃO DE CHAT
            // ---

            int idUsuarioCliente = ID_CLIENTE_TESTE_FIXO;
            ChatSessao sessao;

            // Verifique os nomes dos DbSets no seu PIMContext.cs!
            // (Assumindo "ChatSessaos" e "ChatMensagems")

            if (pedido.IdSessao == null)
            {
                sessao = new ChatSessao
                {
                    FkClienteIdUsuario = idUsuarioCliente,
                    DataCriacao = DateTime.Now
                };
                _context.ChatSessaos.Add(sessao);
                await _context.SaveChangesAsync();
            }
            else
            {
                sessao = await _context.ChatSessaos
                    .FirstOrDefaultAsync(s => s.IdSessao == pedido.IdSessao && s.FkClienteIdUsuario == idUsuarioCliente);

                if (sessao == null)
                {
                    return Unauthorized("Sessão de chat não encontrada ou não pertence a este usuário.");
                }
            }

            // ---
            // 2. SALVAR A MENSAGEM DO USUÁRIO NO BANCO
            // ---
            var msgUsuario = new ChatMensagem
            {
                FkSessaoIdSessao = sessao.IdSessao,
                Remetente = "user",
                Texto = pedido.Texto,
                DataEnvio = DateTime.Now
            };
            _context.ChatMensagems.Add(msgUsuario);
            await _context.SaveChangesAsync();

            // ---
            // 3. MONTAR A JANELA DE CONTEXTO (HISTÓRICO)
            // ---
            var historico = await _context.ChatMensagems
                .Where(m => m.FkSessaoIdSessao == sessao.IdSessao)
                .OrderBy(m => m.DataEnvio)
                .Select(m => new {
                    role = m.Remetente,
                    parts = new[] { new { text = m.Texto } }
                })
                .ToListAsync();


            // ---
            // 4. PREPARAR E CHAMAR A API DO GEMINI
            // ---

            // Lógica "Pense em SQL": Busca categorias do banco
            var nomesCategorias = await _context.Categoria.Select(c => c.Nome).ToListAsync();
            if (!nomesCategorias.Any()) nomesCategorias = new List<string> { "Geral" };

            var httpClient = _httpClientFactory.CreateClient("GoogleGemini");
            var url = $"models/gemini-2.5-flash:generateContent?key={_apiKey}";

            // --- ### (Descrição das Ferramentas) ### ---
            var toolDefinition = new
            {
                functionDeclarations = new[] {
                    new {
                        name = "criar_chamado",
                        description = "Cria um novo chamado de suporte técnico no sistema.",
                        parameters = new {
                            type = "OBJECT",
                            properties = new {
                                // A IA DEVE GERAR ISSO
                                titulo = new {
                                    type = "STRING",
                                    description = "Um título breve (5-10 palavras) GERADO POR VOCÊ, que resume o problema do usuário."
                                },
                                // A IA DEVE GERAR ISSO
                                descricao = new {
                                    type = "STRING",
                                    description = "Uma descrição detalhada GERADA POR VOCÊ, combinando o(s) relato(s) do usuário em um parágrafo técnico."
                                },
                                // A IA DEVE DEDUZIR ISSO
                                nomeCategoria = new {
                                    type = "STRING",
                                    description = "A categoria que VOCÊ DEDUZIU ser a correta da lista.",
                                    @enum = nomesCategorias
                                },
                                // A IA DEVE DEDUZIR ISSO
                                prioridade = new {
                                    type = "STRING",
                                    description = "A prioridade ('Alta', 'Média', 'Baixa') que VOCÊ DEDUZIU com base no impacto e urgência.",
                                    @enum = new[] { "Alta", "Média", "Baixa" }
                                }
                            },
                            required = new[] { "titulo", "descricao", "nomeCategoria", "prioridade" }
                        }
                    }
                }
            };

            // --- ### MUDANÇA (Instrução de Sistema) ### ---
            var systemInstruction = new
            {
                parts = new
                {
                    text = @"Você é um assistente de TI especialista em diagnóstico. Seu trabalho é conversar com o cliente para coletar informações e, por fim, criar um chamado técnico.

REGRAs:
1. Seu principal objetivo é tentar resolver o problema com um suporte automatico e rapido
1.1 caso nao consiga ajudar rapido e/ou sempre pergunte ao cliente se quer abrir chamado entao preencher e usar a ferramenta 'criar_chamado'.
2. Seu trabalho é **GERAR** o 'titulo', 'descricao' e 'prioridade' com base na conversa, NÃO pedir por eles.
3. **NUNCA PERGUNTE** ao cliente: 'Qual o título?', 'Qual a prioridade?' ou 'Qual a descrição?'. Você decide isso.
4. Se o problema do usuário for vago (ex: 'meu pc quebrou'), faça perguntas de **DIAGNÓSTICO** para entender o *problema* (ex: 'Qual o modelo?', 'Aparece alguma luz?', 'É notebook ou desktop?').
5. Use a ferramenta 'criar_chamado' apenas quando tiver informações de diagnóstico suficientes para preencher *todos* os campos com confiança."
                }
            };

            var requestBody = new
            {
                systemInstruction,
                contents = historico, // <-- Janela de Contexto
                tools = new[] { toolDefinition }
            };

            var jsonBody = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            HttpResponseMessage response;
            try
            {
                response = await httpClient.PostAsync(url, content);
                if (!response.IsSuccessStatusCode)
                {
                    string errorBody = await response.Content.ReadAsStringAsync();
                    return StatusCode((int)response.StatusCode, $"Erro da API do Gemini: {response.StatusCode}. Detalhes: {errorBody}");
                }
            }
            catch (HttpRequestException e)
            {
                return StatusCode(500, $"Erro de conexão: {e.Message}");
            }

            // ---
            // 5. PROCESSAR, SALVAR E ENVIAR A RESPOSTA DA IA
            // ---
            var jsonResponse = await response.Content.ReadAsStringAsync();
            var responseNode = JsonNode.Parse(jsonResponse);
            if (responseNode == null) return StatusCode(500, "Erro ao 'parsear' a resposta do Gemini.");

            try
            {
                var functionCall = responseNode["candidates"]?[0]?["content"]?["parts"]?[0]?["functionCall"];
                string respostaTextoFinal;
                object? chamadoCriado = null;

                if (functionCall != null && functionCall["name"]?.ToString() == "criar_chamado")
                {
                    // --- A IA DECIDIU CRIAR O CHAMADO ---

                    var args = functionCall["args"];
                    if (args == null) return StatusCode(500, "IA chamou a função mas não enviou argumentos.");

                    string titulo = args["titulo"]?.ToString() ?? "Chamado via IA";
                    string descricao = args["descricao"]?.ToString() ?? "N/A";
                    string nomeCategoria = args["nomeCategoria"]?.ToString() ?? "Geral";
                    string prioridade = args["prioridade"]?.ToString() ?? "Baixa";

                    // (Lógica de Balanceamento de Carga)
                    var categoria = await _context.Categoria
                        .Include(c => c.FkUsuarioIdUsuarios)
                        .FirstOrDefaultAsync(c => c.Nome.ToLower() == nomeCategoria.ToLower());

                    int? atendenteId = null;
                    if (categoria != null && categoria.FkUsuarioIdUsuarios.Any())
                    {
                        var especialistasIds = categoria.FkUsuarioIdUsuarios.Select(u => u.IdUsuario).ToList();
                        var cargaTrabalho = await _context.Chamados
                            .Where(ch => ch.Status == "Aberto" && ch.FkAtendenteIdUsuario.HasValue && especialistasIds.Contains(ch.FkAtendenteIdUsuario.Value))
                            .GroupBy(ch => ch.FkAtendenteIdUsuario)
                            .Select(g => new { AtendenteId = g.Key.Value, Contagem = g.Count() })
                            .ToDictionaryAsync(x => x.AtendenteId, x => x.Contagem);

                        foreach (var id in especialistasIds)
                        {
                            if (!cargaTrabalho.ContainsKey(id))
                            {
                                cargaTrabalho[id] = 0;
                            }
                        }

                        var atendenteMenosOcupado = cargaTrabalho.OrderBy(kvp => kvp.Value).First();
                        atendenteId = atendenteMenosOcupado.Key;
                    }

                    var novoChamado = new Chamado
                    {
                        Descricao = $"[ {titulo} ] --- {descricao}",
                        FkCategoriaIdCategoria = categoria?.IdCategoria, // Usa ? para caso a categoria seja nula
                        Prioridade = prioridade,
                        FkClienteIdUsuario = idUsuarioCliente,
                        FkAtendenteIdUsuario = atendenteId
                    };
                    _context.Chamados.Add(novoChamado);
                    await _context.SaveChangesAsync();

                    chamadoCriado = novoChamado;

                    if (atendenteId.HasValue)
                        respostaTextoFinal = $"OK. Criei o chamado #{novoChamado.IdChamado} para você e já atribuí a um especialista. Acompanhe por aqui.";
                    else
                        respostaTextoFinal = $"OK. Criei o chamado #{novoChamado.IdChamado} e ele está na fila para o próximo especialista disponível.";
                }
                else
                {
                    // --- A IA DECIDIU FAZER UMA PERGUNTA DE VOLTA ---
                    respostaTextoFinal = responseNode["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString()
                                         ?? "Desculpe, não entendi. Pode repetir?";
                }

                // ---
                // 6. SALVAR A RESPOSTA DA IA NO BANCO
                // ---
                var msgModelo = new ChatMensagem
                {
                    FkSessaoIdSessao = sessao.IdSessao,
                    Remetente = "model",
                    Texto = respostaTextoFinal,
                    DataEnvio = DateTime.Now
                };
                _context.ChatMensagems.Add(msgModelo);
                await _context.SaveChangesAsync();

                // ---
                // 7. RETORNAR A RESPOSTA PARA O FRONTEND
                // ---
                var respostaParaFront = new RespostaAgenteChat
                {
                    IdSessao = sessao.IdSessao,
                    RespostaTexto = respostaTextoFinal,
                    ChamadoCriado = chamadoCriado
                };

                return Ok(respostaParaFront);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao processar resposta da IA: {ex.Message}. Resposta crua: {jsonResponse}");
            }
        }
    }
}

