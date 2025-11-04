using System;
using System.Collections.Generic;

namespace ApiPIM.Models;

public partial class VSumarioCategoria
{
    public int IdCategoria { get; set; }

    public string NomeCategoria { get; set; } = null!;

    public int? TotalChamados { get; set; }

    public int? TotalAbertos { get; set; }

    public int? TotalFechados { get; set; }

    public int? MediaDiasResolucao { get; set; }
}
