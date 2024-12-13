using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models.Compras
{
    public class encordencompra
    {
        [Key]

    

        [Display(Name = "ID Orden Compra")]
        [Required(ErrorMessage = "El campo Descripción es requerido")]
        public int IDOrdenCompra { get; set; }


        [Required(ErrorMessage = "El campo Fecha es requerido")]
        public DateTime Fecha { get; set; }


        [Display(Name = "Número de Meses")]
        [Required(ErrorMessage = "El campo Fecha Requiere es requerido")]
        public DateTime FechaRequiere { get; set; }



        [Required(ErrorMessage = "El campo ID Proveedor es requerido")]
        public int IDProveedor { get; set; }



        [Required(ErrorMessage = "El campo ID Forma Pago es requerido")]
        public int IDFormaPago { get; set; }



        [Required(ErrorMessage = "El campo ID Moneda es requerido")]
        public int IDMoneda { get; set; }



        
        public string? Observacion { get; set; }



        [Required(ErrorMessage = "El campo Subtotal es requerido")]
        public decimal Subtotal { get; set; }



        [Required(ErrorMessage = "El campo IVA es requerido")]
        public decimal IVA { get; set; }


        [Required(ErrorMessage = "El campo Total es requerido")]
        public decimal Total { get; set; }


        [Required(ErrorMessage = "El campo ID Metodo Pago es requerido")]
        public int IDMetodoPago { get; set; }


        [Required(ErrorMessage = "El campo ID Condiciones Pago es requerido")]
        public int IDCondicionesPago { get; set; }


        [Required(ErrorMessage = "El campo Status es requerido")]
        public string Status { get; set; }


        [Required(ErrorMessage = "El campo User ID es requerido")]
        public string UserID { get; set; }



        [Required(ErrorMessage = "El campo Tipo Cambio es requerido")]
        public decimal TipoCambio { get; set; }


        [Required(ErrorMessage = "El campo ID Uso CFDI es requerido")]
        public int IDUsoCFDI { get; set; }



        [Required(ErrorMessage = "El campo Entregaren es requerido")]
        public string Entregaren { get; set; }


        [Required(ErrorMessage = "El campo Ticket es requerido")]
        public string Ticket { get; set; }

        public string Serie { get; set; }

        public int Numero { get; set; }

        // Agrega una propiedad de colección para las requisiciones asociadas
        public ICollection<ordencomprarequisicion> ordencomprarequisiciones { get; set; }

        // Relación con recepcion
        public int IDRecepcion { get; set; }
        public encrecepcion Recepcion { get; set; }

        public ICollection<ordencomprarecepcion> ordencomprarecepcion { get; set; }

    }

    public class Vencordencompra
    {

        [Key]

        public int IDOrdenCompra { get; set; }


        public DateTime Fecha { get; set; }




        public DateTime FechaRequiere { get; set; }



        public string Proveedor { get; set; }




        public string FormaPago { get; set; }



        //public string Moneda { get; set; }




        public string Observacion { get; set; }




        public decimal Subtotal { get; set; }




        public decimal IVA { get; set; }




        public decimal Total { get; set; }



        [Display(Name = "Metodo Pago ")]

        public string MetodoPago { get; set; }



        [Display(Name = "Condiciones Pago ")]

        public string CondicionesPago { get; set; }

        public string Serie { get; set; }

        public int Numero { get; set; }




        public string Status { get; set; }




        public string Usuario { get; set; }



        [Display(Name = " Tipo Cambio ")]

        public decimal TipoCambio { get; set; }



        [Display(Name = "Uso CFDI ")]

        public string UsoCFDI { get; set; }


        [Required(ErrorMessage = "El campo Entregaren es requerido")]
        public string Entregaren { get; set; }


        [Required(ErrorMessage = "El campo Ticket es requerido")]
        public string Ticket { get; set; }
    }
}
