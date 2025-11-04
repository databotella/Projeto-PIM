using System;
using System.Collections.Generic;

namespace ApiPIM.Models;

public partial class Categorium
{
    public int IdCategoria { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public virtual ICollection<Chamado> Chamados { get; set; } = new List<Chamado>();

    public virtual ICollection<Usuario> FkUsuarioIdUsuarios { get; set; } = new List<Usuario>();
}
