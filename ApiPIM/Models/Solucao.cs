using System;
using System.Collections.Generic;

namespace ApiPIM.Models;

public partial class Solucao
{
    public int IdSolucao { get; set; }

    public string Descricao { get; set; } = null!;

    public DateOnly? DataResolucao { get; set; }

    public int? FkChamadoIdChamado { get; set; }

    public virtual Chamado? FkChamadoIdChamadoNavigation { get; set; }
}
