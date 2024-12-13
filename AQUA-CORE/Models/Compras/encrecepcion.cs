using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.Compras
{
    public class encrecepcion
    {
        [Key]
        [Required(ErrorMessage = "El campo ID Recepción es requerido")]
        [Display(Name = "ID Recepción")]
        public int IDRecepcion { get; set; }

        [Required(ErrorMessage = "El campo Fecha es requerido")]
        public DateTime Fecha { get; set; }


        [Display(Name = "Observación")]
        public string? Observacion { get; set; }

        [Required(ErrorMessage = "El campo Usuario es requerido")]
        public string Usuario { get; set; }

        [Display(Name = "Documento Factura")]
        public string? DocumentoFactura { get; set; }

        [Required(ErrorMessage = "El campo Subtotal es requerido")]
       
        public decimal Subtotal { get; set; }

        [Required(ErrorMessage = "El campo IVA es requerido")]
   
        public decimal IVA { get; set; }

        [Required(ErrorMessage = "El campo Total es requerido")]
     
        public decimal Total { get; set; }

        [Required(ErrorMessage = "El campo Proveedor es requerido")]
        [Display(Name = "Proveedor")]
        public int IDProveedor { get; set; }

        [Required(ErrorMessage = "El campo Método Pago es requerido")]
        [Display(Name = "Método Pago")]
        public int IDMetodoPago { get; set; }

        [Required(ErrorMessage = "El campo Forma Pago es requerido")]
        [Display(Name = "Forma Pago")]
        public int IDFormaPago { get; set; }

        [Required(ErrorMessage = "El campo Condiciones Pago es requerido")]
        [Display(Name = "Condiciones Pago")]
        public int IDCondicionesPago { get; set; }

        [Required(ErrorMessage = "El campo Uso CFDI es requerido")]
        [Display(Name = "Uso CFDI")]
        public int IDUsoCFDI { get; set; }

        [Required(ErrorMessage = "El campo Status es requerido")]
        [StringLength(20)]
        public string Status { get; set; }


        // Agrega una propiedad de colección para las requisiciones asociadas
        public ICollection<ordencomprarecepcion> ordencomprarecepcion { get; set; }
    }




    public class vencrecepcion
    {
        [Key]
        [Required(ErrorMessage = "El campo ID Recepción es requerido")]
        [Display(Name = "ID Recepción")]
        public int idrecepcion { get; set; }

        [Required(ErrorMessage = "El campo Fecha es requerido")]
        public DateTime Fecha { get; set; }


        [Display(Name = "Observación")]
        public string? Observacion { get; set; }

        [Required(ErrorMessage = "El campo Usuario es requerido")]
        public string Usuario { get; set; }

        [Display(Name = "Documento Factura")]
        public string? documentofactura { get; set; }

        [Required(ErrorMessage = "El campo Subtotal es requerido")]

        public decimal Subtotal { get; set; }

        [Required(ErrorMessage = "El campo IVA es requerido")]

        public decimal IVA { get; set; }

        [Required(ErrorMessage = "El campo Total es requerido")]

        public decimal Total { get; set; }

        [Required(ErrorMessage = "El campo Proveedor es requerido")]
        [Display(Name = "Proveedor")]
        public string Proveedor { get; set; }

        [Required(ErrorMessage = "El campo Método Pago es requerido")]
        [Display(Name = "Método Pago")]
        public string MetodoPago { get; set; }

        [Required(ErrorMessage = "El campo Forma Pago es requerido")]
        [Display(Name = "Forma Pago")]
        public string FormaPago { get; set; }

        [Required(ErrorMessage = "El campo Condiciones Pago es requerido")]
        [Display(Name = "Condiciones Pago")]
        public string CondicionesPago { get; set; }

        [Required(ErrorMessage = "El campo Uso CFDI es requerido")]
        [Display(Name = "Uso CFDI")]
        public string UsoCFDI { get; set; }

        [Required(ErrorMessage = "El campo Status es requerido")]
        [StringLength(20)]
        public string Status { get; set; }
    }
}