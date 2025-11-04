using System;
using System.Collections.Generic;

namespace ApiPIM.Models;

public partial class VChamadosCriticosAberto
{
    public int IdChamado { get; set; }

    public DateOnly? DataAbertura { get; set; }

    public string? Prioridade { get; set; }

    public string NomeCategoria { get; set; } = null!;

    public string NomeCliente { get; set; } = null!;

    public string? NomeAtendenteResponsavel { get; set; }

    public string Status { get; set; } = null!;

    public int? DiasEmAberto { get; set; }
}
