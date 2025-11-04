using System;
using System.Collections.Generic;

namespace ApiPIM.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Email { get; set; } = null!;

    public string Nome { get; set; } = null!;

    public string Senha { get; set; } = null!;

    public string TipoUsuario { get; set; } = null!;

    public virtual ICollection<Chamado> ChamadoFkAtendenteIdUsuarioNavigations { get; set; } = new List<Chamado>();

    public virtual ICollection<Chamado> ChamadoFkClienteIdUsuarioNavigations { get; set; } = new List<Chamado>();

    public virtual ICollection<ChatSessao> ChatSessaos { get; set; } = new List<ChatSessao>();

    public virtual ICollection<Categorium> FkCategoriaIdCategoria { get; set; } = new List<Categorium>();
}
