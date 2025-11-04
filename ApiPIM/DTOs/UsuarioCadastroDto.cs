// Arquivo: ApiPIM/DTOs/UsuarioCadastroDto.cs
using System.ComponentModel.DataAnnotations;

namespace ApiPIM.DTOs
{
    public class UsuarioCadastroDto
    {
        [Required]
        public string Nome { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Senha { get; set; }
    }
}