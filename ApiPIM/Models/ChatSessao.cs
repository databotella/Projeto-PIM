using System;
using System.Collections.Generic;

namespace ApiPIM.Models;

public partial class ChatSessao
{
    public int IdSessao { get; set; }

    public int FkClienteIdUsuario { get; set; }

    public DateTime? DataCriacao { get; set; }

    public string? Titulo { get; set; }

    public virtual ICollection<ChatMensagem> ChatMensagems { get; set; } = new List<ChatMensagem>();

    public virtual Usuario FkClienteIdUsuarioNavigation { get; set; } = null!;
}
