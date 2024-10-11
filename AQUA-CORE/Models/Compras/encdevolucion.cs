using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.Compras
{
    public class encdevolucion
    {
        [Key]
        [Required(ErrorMessage = "El campo ID Devolución es requerido")]
        [Display(Name = "ID Devolución")]
        public int IDDevolucion { get; set; }

        [Required(ErrorMessage = "El campo Fecha es requerido")]
        public DateTime Fecha { get; set; }


        [Display(Name = "Observación")]
        public string Observacion { get; set; }

        public string Usuario { get; set; }

        [Display(Name = "Documento Factura")]
        public string DocumentoFactura { get; set; }

        [Required(ErrorMessage = "El campo Subtotal es requerido")]

        public decimal Subtotal { get; set; }

        [Required(ErrorMessage = "El campo IVA es requerido")]
        public decimal IVA { get; set; }

        [Required(ErrorMessage = "El campo Total es requerido")]
       
        public decimal Total { get; set; }

        [Required(ErrorMessage = "El campo ID Proveedor es requerido")]
        [Display(Name = "ID Proveedor")]
        public int IDProveedor { get; set; }

        [Required(ErrorMessage = "El campo ID Método Pago es requerido")]
        [Display(Name = "ID Método Pago")]
        public int IDMetodoPago { get; set; }

        [Required(ErrorMessage = "El campo ID Forma Pago es requerido")]
        [Display(Name = "ID Forma Pago")]
        public int IDFormaPago { get; set; }

        [Required(ErrorMessage = "El campo ID Moneda es requerido")]
        [Display(Name = "ID Moneda")]
        public int IDMoneda { get; set; }

        [Required(ErrorMessage = "El campo ID Condiciones Pago es requerido")]
        [Display(Name = "ID Condiciones Pago")]
        public int IDCondicionesPago { get; set; }

        [Required(ErrorMessage = "El campo ID Almacen es requerido")]
        [Display(Name = "ID Almacen")]
        public int IDAlmacen { get; set; }

        [Required(ErrorMessage = "El campo ID Uso CFDI es requerido")]
        [Display(Name = "ID Uso CFDI")]
        public int IDUsoCFDI { get; set; }

        [Required(ErrorMessage = "El campo Tipo Cambio es requerido")]
        [Display(Name = "Tipo Cambio")]
      
        public decimal TipoCambio { get; set; }

        [Required(ErrorMessage = "El campo Status es requerido")]
        [StringLength(20)]
        public string Status { get; set; }

    }






    public class vencdevolucion
    {
        [Key]
        [Required(ErrorMessage = "El campo ID Devolucion es requerido")]
        [Display(Name = "ID Devolución")]
        public int iddevolucion { get; set; }

        [Required(ErrorMessage = "El campo Fecha es requerido")]
        public DateTime Fecha { get; set; }


        [Display(Name = "Observación")]
        public string? Observacion { get; set; }

        [Required(ErrorMessage = "El campo Usuario es requerido")]
        public string Usuario { get; set; }

        [Display(Name = "Documento Factura")]
        public string documentofactura { get; set; }

        [Required(ErrorMessage = "El campo Subtotal es requerido")]

        public decimal Subtotal { get; set; }

        [Required(ErrorMessage = "El campo IVA es requerido")]

        public decimal IVA { get; set; }

        [Required(ErrorMessage = "El campo Total es requerido")]

        public decimal Total { get; set; }

        [Required(ErrorMessage = "El campo ID Proveedor es requerido")]
        [Display(Name = "ID Proveedor")]
        public string Proveedor { get; set; }

        [Required(ErrorMessage = "El campo ID Método Pago es requerido")]
        [Display(Name = "ID Método Pago")]
        public string MetodoPago { get; set; }

        [Required(ErrorMessage = "El campo ID Forma Pago es requerido")]
        [Display(Name = "ID Forma Pago")]
        public string FormaPago { get; set; }

        [Required(ErrorMessage = "El campo ID Condiciones Pago es requerido")]
        [Display(Name = "ID Condiciones Pago")]
        public string CondicionesPago { get; set; }

        [Required(ErrorMessage = "El campo ID Uso CFDI es requerido")]
        [Display(Name = "ID Uso CFDI")]
        public string UsoCFDI { get; set; }


        [Required(ErrorMessage = "El campo Tipo Cambio es requerido")]
        [Display(Name = "Tipo Cambio")]
        public decimal TipoCambio { get; set; }


        [Required(ErrorMessage = "El campo Status es requerido")]
        [StringLength(20)]
        public string Status { get; set; }
    }
}