using System;

/* * Este arquivo contém as "classes espelho" que o TechAssist (front-end) espera.
 * Usamos isso para formatar o JSON que a API envia.
*/

namespace ApiPIM.Models
{
    // "Espelho" do TechAssist/Models/CategoriaViewModel
    public class CategoriaViewModel
    {
        public int IdCategoria { get; set; }
        public string Nome { get; set; }
    }

    // "Espelho" do TechAssist/Models/UsuarioChamadoViewModel
    public class UsuarioChamadoViewModel
    {
        public int IdChamado { get; set; }
        public DateTime? DataAbertura { get; set; }
        public string Status { get; set; }
        public string Prioridade { get; set; }
        public string NomeCategoria { get; set; }
        public string NomeAtendenteResponsavel { get; set; }
        public DateTime? DataResolucao { get; set; }
        public int? DiasParaResolver { get; set; }
    }
}
