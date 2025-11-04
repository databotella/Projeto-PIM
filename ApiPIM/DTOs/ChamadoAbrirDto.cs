// Arquivo: ApiPIM/DTOs/ChamadoAbrirDto.cs
using System.ComponentModel.DataAnnotations;

namespace ApiPIM.DTOs
{
    public class ChamadoAbrirDto
    {
        [Required]
        public int FkClienteIdUsuario { get; set; }

        [Required]
        public int FkCategoriaIdCategoria { get; set; }

        [Required]
        public string Prioridade { get; set; }

        [Required]
        public string Descricao { get; set; }
    }
}