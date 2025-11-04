using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiPIM.Data;
using ApiPIM.Models;
using ApiPIM.DTOs; 
using BCrypt.Net;   

namespace ApiPIM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase 
    {
        private readonly PIMContext _context;

        public UsuariosController(PIMContext context)
        {
            _context = context;
        }

        // GET: api/Usuarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            var usuarios = await _context.Usuarios.ToListAsync();
            // Nunca retorne senhas em um GET
            usuarios.ForEach(u => u.Senha = null);
            return usuarios;
        }

        // GET: api/Usuarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound();
            }
            // Nunca retorne a senha
            usuario.Senha = null;
            return usuario;
        }

        // PUT: api/Usuarios/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuario(int id, Usuario usuario)
        {
            if (id != usuario.IdUsuario)
            {
                return BadRequest();
            }

            // Garante que a senha não seja modificada neste método
            _context.Entry(usuario).State = EntityState.Modified;
            _context.Entry(usuario).Property(x => x.Senha).IsModified = false;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsuarioExists(id))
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

        // POST: api/Usuarios (Cadastro)
        [HttpPost]
        public async Task<ActionResult<Usuario>> PostUsuario(UsuarioCadastroDto dto)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email))
            {
                return BadRequest("Este e-mail já está em uso.");
            }

            var novoUsuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email,

                Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha),

                TipoUsuario = "cliente"
            };

            try
            {
                _context.Usuarios.Add(novoUsuario);
                await _context.SaveChangesAsync();

                // Não retorne a senha
                novoUsuario.Senha = null;
                return CreatedAtAction(nameof(GetUsuario), new { id = novoUsuario.IdUsuario }, novoUsuario);
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, "Erro ao salvar: " + ex.InnerException?.Message);
            }
        }

        // DELETE: api/Usuarios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("login")]
        public async Task<ActionResult<Usuario>> Login(UsuarioLoginDto dto)
        {
            var usuario = await _context.Usuarios
                                  .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (usuario == null)
            {
                return Unauthorized("Email ou senha inválidos.");
            }

            bool senhaValida = false;
            try
            {
                
                senhaValida = BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.Senha);
            }
            catch (Exception)
            {
                // Pega senhas em texto puro ou hashes inválidos no banco
                return Unauthorized("Erro no formato da senha no banco.");
            }

            if (!senhaValida)
            {
                return Unauthorized("Email ou senha inválidos.");
            }

            // Login OK! Não retorne a senha.
            usuario.Senha = null;
            return Ok(usuario);
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.IdUsuario == id);
        }

    } 
}