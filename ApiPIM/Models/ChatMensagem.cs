using System;
using System.Collections.Generic;

namespace ApiPIM.Models;

public partial class ChatMensagem
{
    public int IdMensagem { get; set; }

    public int FkSessaoIdSessao { get; set; }

    public DateTime? DataEnvio { get; set; }

    public string Remetente { get; set; } = null!;

    public string Texto { get; set; } = null!;

    public virtual ChatSessao FkSessaoIdSessaoNavigation { get; set; } = null!;
}
