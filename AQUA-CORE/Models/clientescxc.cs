namespace AQUA_CORE.Models
{

    public class ClientesCxc
    {
        public int IDCliente { get; set; }
        public string? IdConceptos { get; set; }
        public decimal Subtotal { get; set; }
        public decimal IVA { get; set; }
        public decimal Total { get; set; }
    }
}