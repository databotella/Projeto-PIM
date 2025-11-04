using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiPIM.Data;
using ApiPIM.Models;
using ApiPIM.DTOs; // 👈 Adicionado para o DTO

namespace ApiPIM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChamadoesController : ControllerBase
    {
        private readonly PIMContext _context;

        public ChamadoesController(PIMContext context)
        {
            _context = context;
        }

        // GET: api/Chamadoes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Chamado>>> GetChamados()
        {
            return await _context.Chamados.ToListAsync();
        }

        // GET: api/Chamadoes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Chamado>> GetChamado(int id)
        {
            var chamado = await _context.Chamados.FindAsync(id);

            if (chamado == null)
            {
                return NotFound();
            }

            return chamado;
        }

        // PUT: api/Chamadoes/5
        // (Este é o seu método original)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutChamado(int id, Chamado chamado)
        {
            if (id != chamado.IdChamado)
            {
                return BadRequest();
            }

            _context.Entry(chamado).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ChamadoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // ==================================================================
        // 👇 MÉTODO [POST] CORRIGIDO PARA USAR O DTO (MAIS SEGURO)
        // ==================================================================
        [HttpPost]
        public async Task<ActionResult<Chamado>> PostChamado(ChamadoAbrirDto dto)
        {
            // 1. Criar a nova entidade 'Chamado'
            var novoChamado = new Chamado
            {
                // Mapear com segurança apenas os dados do DTO
                FkClienteIdUsuario = dto.FkClienteIdUsuario,
                FkCategoriaIdCategoria = dto.FkCategoriaIdCategoria,
                Prioridade = dto.Prioridade,
                Descricao = dto.Descricao,

                // 2. Definir valores padrão (como no seu código original)
                Status = "Aberto",
                DataAbertura = DateOnly.FromDateTime(DateTime.Now), // Respeitando seu modelo com DateOnly
                FkAtendenteIdUsuario = null
            };

            try
            {
                // 3. Salvar no banco
                _context.Chamados.Add(novoChamado);
                await _context.SaveChangesAsync();

                // 4. Retornar o chamado criado (Boa prática)
                return CreatedAtAction(nameof(GetChamado), new { id = novoChamado.IdChamado }, novoChamado);
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, "Erro ao salvar chamado: " + ex.InnerException?.Message);
            }
        }

        // DELETE: api/Chamadoes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChamado(int id)
        {
            var chamado = await _context.Chamados.FindAsync(id);
            if (chamado == null)
            {
                return NotFound();
            }

            _context.Chamados.Remove(chamado);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ChamadoExists(int id)
        {
            return _context.Chamados.Any(e => e.IdChamado == id);
        }

        // POST /api/Chamadoes/{id}/Resolver
        // (Este é o seu método original)
        [HttpPost("{id}/Resolver")]
        public async Task<IActionResult> ResolverChamado(int id, [FromBody] Solucao solucaoRequest)
        {
            // 1. Tenta encontrar o chamado pelo ID
            var chamado = await _context.Chamados.FindAsync(id);
            if (chamado == null)
            {
                return NotFound(new { message = "Chamado não encontrado." });
            }

            // 2. Verifica se o chamado já não está fechado
            if (chamado.Status == "Fechado")
            {
                return BadRequest(new { message = "Este chamado já foi fechado." });
            }

            // 3. Prepara o novo objeto Solucao
            var novaSolucao = new Solucao
            {
                Descricao = solucaoRequest.Descricao,
                DataResolucao = DateOnly.FromDateTime(DateTime.Now), // Respeitando seu modelo com DateOnly
                FkChamadoIdChamado = id
            };

            // 4. Atualiza o status do chamado principal
            chamado.Status = "Fechado";

            // 5. Adiciona e Salva tudo no banco
            try
            {
                _context.Solucaos.Add(novaSolucao);
                await _context.SaveChangesAsync();
                return Ok(novaSolucao);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Erro interno ao salvar: {ex.Message}" });
            }
        }
    }
}