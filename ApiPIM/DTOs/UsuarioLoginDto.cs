// Arquivo: ApiPIM/DTOs/UsuarioLoginDto.cs
using System.ComponentModel.DataAnnotations;

namespace ApiPIM.DTOs
{
    public class UsuarioLoginDto
    {
        [Required(ErrorMessage = "O email é obrigatório")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória")]
        public string Senha { get; set; }
    }
}