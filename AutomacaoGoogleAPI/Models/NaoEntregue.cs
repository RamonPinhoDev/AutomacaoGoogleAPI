namespace AutomacaoGoogleAPI.Models
{
    public class NaoEntregue
    {
        public int NaoEntregueId { get; set; }

        public string? NomeRecruter { get; set; }

        public string? Email { get; set; }

        public bool? Enviado { get; set; }

        public string? TipoContato { get; set; }
    }
}
