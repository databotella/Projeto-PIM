using System;
using System.Collections.Generic;

namespace ApiPIM.Models;

public partial class VRelatorioKpi
{
    public int IdChamado { get; set; }

    public DateOnly? DataAbertura { get; set; }

    public string Status { get; set; } = null!;

    public string? Prioridade { get; set; }

    public int IdCategoria { get; set; }

    public string NomeCategoria { get; set; } = null!;

    public int IdCliente { get; set; }

    public string NomeCliente { get; set; } = null!;

    public int? IdAtendente { get; set; }

    public string? NomeAtendenteResponsavel { get; set; }

    public int? IdSolucao { get; set; }

    public DateOnly? DataResolucao { get; set; }

    public int? DiasParaResolver { get; set; }
}
