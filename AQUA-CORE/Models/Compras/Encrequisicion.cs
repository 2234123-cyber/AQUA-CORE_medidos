using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models.Compras
{
    public class Encrequisicion
    {

        [Key]

        [Required(ErrorMessage = "El campo ID Requisicion es requerido")]
        public int IDRequisicion { get; set; }


        [Required(ErrorMessage = "El campo Fecha es requerido")]
        public DateTime Fecha { get; set; }



        [Display(Name = "Fecha Requerimiento ")]
        [Required(ErrorMessage = "El campo Fecha Requiere es requerido")]
        public DateTime FechaRequiere { get; set; }


        [Display(Name = "Proveedor ")]
        [Required(ErrorMessage = "El campo ID Proveedor es requerido")]
        public int IDProveedor { get; set; }



        [Display(Name = "Forma Pago ")]
        [Required(ErrorMessage = "El campo ID FormaPago es requerido")]
        public int IDFormaPago { get; set; }


        [Display(Name = "Moneda ")]
        [Required(ErrorMessage = "El campo ID Moneda es requerido")]
        public int IDMoneda { get; set; }



        public string? Observacion { get; set; }



        [Required(ErrorMessage = "El campo Subtotal es requerido")]
        public decimal Subtotal { get; set; }



        [Required(ErrorMessage = "El campo IVA es requerido")]
        public decimal IVA { get; set; }



        [Required(ErrorMessage = "El campo Total es requerido")]
        public decimal Total { get; set; }



        [Display(Name = "Metodo Pago ")]
        [Required(ErrorMessage = "El campo ID Metodo Pago es requerido")]
        public int IDMetodoPago { get; set; }



        [Display(Name = "Condiciones Pago ")]
        [Required(ErrorMessage = "El campo ID Condiciones Pago es requerido")]
        public int IDCondicionesPago { get; set; }



        [Required(ErrorMessage = "El campo Status es requerido")]
        public string Status { get; set; }



        [Display(Name = " User ID ")]
        [Required(ErrorMessage = "El campo User ID es requerido")]
        public string UserID { get; set; }



        [Display(Name = " Tipo Cambio ")]
        [Required(ErrorMessage = "El campo Tipo Cambio es requerido")]
        public decimal TipoCambio { get; set; }



        [Display(Name = "Uso CFDI ")]
        [Required(ErrorMessage = "El campo ID Uso CFDI es requerido")]
        public int IDUsoCFDI { get; set; }

        // Relación con encordencompra
        public int IDOrdenCompra { get; set; }
        public encordencompra OrdenCompra { get; set; }

        public ICollection<ordencomprarequisicion> ordencomprarequisiciones { get; set; }
    }

    public class VEncrequisicion
    {

        [Key]

         public int IDRequisicion { get; set; }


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



       
        public string Status { get; set; }



       
        public string Usuario { get; set; }



        [Display(Name = " Tipo Cambio ")]
   
        public decimal TipoCambio { get; set; }



        [Display(Name = "Uso CFDI ")]
       
        public string UsoCFDI { get; set; }
    }
}
