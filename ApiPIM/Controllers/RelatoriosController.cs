using ApiPIM.Data;
using ApiPIM.Models; // 👈 Importa o 'ApiViewModels.cs' que criamos
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace ApiPIM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RelatoriosController : ControllerBase
    {
        private readonly PIMContext _context;

        public RelatoriosController(PIMContext context)
        {
            _context = context;
        }

        // ==========================================================
        // 🔥 CORREÇÃO DO JSONEXCEPTION (CHAMADOS)
        // ==========================================================
        [HttpGet("meus-chamados/{clienteId}")]

        // Agora retornamos a LISTA da classe que o Front-End espera

        public async Task<ActionResult<IEnumerable<UsuarioChamadoViewModel>>> GetMeusChamados(int clienteId)

        {

            var chamados = await _context.VRelatorioKpis

                                 .Where(v => v.IdCliente == clienteId)

                                 .OrderByDescending(v => v.DataAbertura)

                                 // Usamos .Select() para mapear do 'VRelatorioKpi'

                                 // para o 'UsuarioChamadoViewModel'

                                 .Select(v => new UsuarioChamadoViewModel

                                 {

                                     IdChamado = v.IdChamado,

                                     // DataAbertura = v.DataAbertura,

                                     DataAbertura = v.DataAbertura.HasValue ? v.DataAbertura.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,

                                     Status = v.Status,

                                     Prioridade = v.Prioridade,

                                     NomeCategoria = v.NomeCategoria,

                                     NomeAtendenteResponsavel = v.NomeAtendenteResponsavel,

                                     DataResolucao = v.DataResolucao.HasValue ? v.DataResolucao.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,

                                     DiasParaResolver = v.DiasParaResolver

                                 })

                                 .ToListAsync();



            if (chamados == null || !chamados.Any())

            {

                // Retorna uma lista vazia (200 OK), que o Front-End entende

                return Ok(new List<UsuarioChamadoViewModel>());

            }



            return Ok(chamados);

        }
    }
}

