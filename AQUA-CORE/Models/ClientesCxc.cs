namespace AQUA_CORE.Models
{

    public class ClientesCxc
    {
        public int idclientescxc { get; set; }
        public int IDCliente { get; set; }
        public string? IdConceptos { get; set; }
        public decimal Subtotal { get; set; }
        public decimal IVA { get; set; }
        public decimal Total { get; set; }
        public bool Pagado { get; set; }  
        public decimal subtotalresta { get; set; }  
        public decimal ivaresta { get; set; }  
        public decimal totalresta { get; set; }

    }

    public class VClientescxc
    {

     public int idclientescxc { get; set; }
        public int IDCliente { get; set; }

        public string? Empresa { get; set; }

        public string? IdConceptos { get; set; }

        public decimal Subtotal { get; set; }

        public decimal IVA { get; set; }

        public decimal Total { get; set; }



     

    }
}