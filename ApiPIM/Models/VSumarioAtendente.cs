using System;
using System.Collections.Generic;

namespace ApiPIM.Models;

public partial class VSumarioAtendente
{
    public int IdAtendente { get; set; }

    public string NomeAtendente { get; set; } = null!;

    public int? TotalAtribuidos { get; set; }

    public int? TotalAbertos { get; set; }

    public int? TotalFechados { get; set; }

    public int? MediaDiasResolucao { get; set; }
}
