using System.ComponentModel.DataAnnotations;

namespace AutomacaoGoogleAPI.Models
{
    public class Empresas
    {
        [Key]
        public int EmpresasId { get; set; }

        public string? NomeDaEmpresa { get; set; }

        public string? EmailDaEmpresa { get; set; }

        public bool? Enviado { get; set; }
        public string? TipoContato { get; set; }


        
    }
}
