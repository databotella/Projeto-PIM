using System;
using System.Collections.Generic;

namespace ApiPIM.Models;

public partial class Chamado
{
    public int IdChamado { get; set; }

    public DateOnly? DataAbertura { get; set; }

    public string? Prioridade { get; set; }

    public string Descricao { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int? FkClienteIdUsuario { get; set; }

    public int? FkAtendenteIdUsuario { get; set; }

    public int? FkCategoriaIdCategoria { get; set; }

    public virtual Usuario? FkAtendenteIdUsuarioNavigation { get; set; }

    public virtual Categorium? FkCategoriaIdCategoriaNavigation { get; set; }

    public virtual Usuario? FkClienteIdUsuarioNavigation { get; set; }

    public virtual ICollection<Solucao> Solucaos { get; set; } = new List<Solucao>();
}
