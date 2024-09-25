
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.Compras
{

    public class Proveedor
    {
        [Key]
       
        public int IDProveedor { get; set; }

        [Display(Name = "Nombre de la empresa")]
        [Required(ErrorMessage = "El nombre de la empresa es obligatorio")]
        [StringLength(100)]
        public string Empresa { get; set; }


        [Required]
        [Display(Name = "Regimen Fiscal")]
        public int IDRegimenFiscal { get; set; }

       

        [StringLength(100)]
        [Display(Name = "Calle")]
        public string Calle { get; set; }

        [StringLength(100)]
        [Display(Name = "Num Exterior")]
        public string NoExt { get; set; }

        [StringLength(50)]
        [Display(Name = "Numero interior")]
        public string NoInt { get; set; }

        [StringLength(100)]
        [Display(Name = "Colonia")]
        public string Colonia { get; set; }

        [StringLength(100)]
        [Display(Name = "Municipio")]
        public string Municipio { get; set; }

        [Required(ErrorMessage = "El codigo postal es obligatorio")]
        [StringLength(5)]
        [Display(Name = "Código Postal")]
        public string CP { get; set; }

        [Required]
        [Display(Name = "Estado")]
        public int IDEstado { get; set; }

        [Required]
        [Display(Name = "País")]
        public int IDPais { get; set; }

        [Required]
        [Display(Name = "Moneda")]
        public int IDMoneda { get; set; }

        [Required]
        [Display(Name = "Forma de pago")]

        public int IDFormaPago { get; set; }

        [Required]
        [Display(Name = "Uso CFDI")]

        public int IDUsoCFDI { get; set; }

        [Required]
        [Display(Name = "Metodo de pago")]

        public int IDMetodoPago { get; set; }

        [StringLength(30)]
        [Required]
        [Display(Name = "Status")]

        public string Status { get; set; }

        [Display(Name = "Condiciones de pago")]
        public int IDCondicionesPago { get; set; }

        [StringLength(100)]
        [Display(Name = "Producto")]
        public string Producto { get; set; }

        [StringLength(30)]
        [Display(Name = "Confianza")]
        public string Confianza { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Servicio")]
        public decimal Servicio { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Tiempo de entrega")]
        public decimal Tentrego { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Calidad")]

        public decimal Calidad { get; set; }

        [StringLength(20)]
        [Display(Name = "Teléfono 1")]

        public string Telefonouno { get; set; }

        [StringLength(20)]
        [Display(Name = "Teléfono 2")]
        public string Telefonodos { get; set; }

        [StringLength(13)]
        [Display(Name = "RFC")]
        [Required]
        public string RFC { get; set; }

        [Required]
        [Display(Name = "IVA")]
        public int IDTipoIVA { get; set; }

        [StringLength(50)]
        [Display(Name = "Cuenta contable")]
        public string cuentaContable { get; set; }
    }

    public class vproveedor : Proveedor
    {
       
        public string ClaveTipoComprobante { get; set; }

        [StringLength(100)]
        public string RegimenFiscal { get; set; }

      
        public string Estado { get; set; }

      
        public string Pais { get; set; }

      
        public string Moneda { get; set; }

      
        public string ClaveFormaPago { get; set; }

        [StringLength(100)]
        public string FormaPago { get; set; }

       

        [StringLength(50)]
        public string ClaveMetodoPago { get; set; }

        [StringLength(100)]
        public string MetodoPago { get; set; }


        public string ClaveCondicionesPago { get; set; }

        [StringLength(100)]
        public string Condiciones { get; set; }

        public decimal Tasa { get; set; }

        [StringLength(50)]
        public string CuentaContable { get; set; }
    }
}
