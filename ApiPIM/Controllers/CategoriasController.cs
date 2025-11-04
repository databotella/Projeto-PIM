using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiPIM.Data;
using ApiPIM.Models;

namespace ApiPIM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly PIMContext _context;

        public CategoriasController(PIMContext context)
        {
            _context = context;
        }

        // ==========================================================
        // 🔥 CORREÇÃO DO JSONEXCEPTION ESTÁ AQUI
        // ==========================================================
        // GET: api/Categorias
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetCategoria()
        {
            // Retornamos um objeto anônimo (simples)
            // apenas com ID e Nome.
            var categorias = await _context.Categoria
                                    .Select(c => new {
                                        c.IdCategoria,
                                        c.Nome
                                    })
                                    .ToListAsync();

            return Ok(categorias);
        }

        // GET: api/Categorias/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Categorium>> GetCategorium(int id)
        {
            var categorium = await _context.Categoria.FindAsync(id);
            if (categorium == null)
            {
                return NotFound();
            }
            return categorium;
        }

        // PUT: api/Categorias/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategorium(int id, Categorium categorium)
        {
            if (id != categorium.IdCategoria)
            {
                return BadRequest();
            }
            _context.Entry(categorium).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoriumExists(id))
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

        // POST: api/Categorias
        [HttpPost]
        public async Task<ActionResult<Categorium>> PostCategorium(Categorium categorium)
        {
            _context.Categoria.Add(categorium);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetCategorium", new { id = categorium.IdCategoria }, categorium);
        }

        // DELETE: api/Categorias/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategorium(int id)
        {
            var categorium = await _context.Categoria.FindAsync(id);
            if (categorium == null)
            {
                return NotFound();
            }
            _context.Categoria.Remove(categorium);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        private bool CategoriumExists(int id)
        {
            return _context.Categoria.Any(e => e.IdCategoria == id);
        }
    }
}

