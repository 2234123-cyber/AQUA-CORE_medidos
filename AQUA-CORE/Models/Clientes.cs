using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.Clientes
{
    public class Cliente
    {
        [Key]
        public int IDCliente { get; set; }

        [Required]
        [Display(Name = "Régimen Fiscal")]
        public int IDRegimenFiscal { get; set; }

        [Required(ErrorMessage = "El nombre de la empresa es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Nombre de la Empresa")]
        public string? Empresa { get; set; }

        [StringLength(100)]
        [Display(Name = "Calle")]
        public string? Calle { get; set; }

        [StringLength(100)]
        [Display(Name = "Número Exterior")]
        public string? NoExt { get; set; }

        [StringLength(50)]
        [Display(Name = "Número Interior")]
        public string? NoInt { get; set; }

        [StringLength(100)]
        [Display(Name = "Colonia")]
        public string? Colonia { get; set; }

        [StringLength(100)]
        [Display(Name = "Municipio")]
        public string? Municipio { get; set; }

        [Required(ErrorMessage = "El código postal es obligatorio")]
        [StringLength(5)]
        [Display(Name = "Código Postal")]
        public string? CP { get; set; }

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
        [Display(Name = "Forma de Pago")]
        public int IDFormaPago { get; set; }

        [Required]
        [Display(Name = "Método de Pago")]
        public int IDMetodoPago { get; set; }

        [Required]
        [Display(Name = "Estado")]
        [StringLength(30)]
        public string? Status { get; set; }

        [Display(Name = "Condiciones de Pago")]
        public int IDCondicionesPago { get; set; }

        [StringLength(20)]
        [Display(Name = "Teléfono 1")]
        public string? Telefonouno { get; set; }

        [StringLength(20)]
        [Display(Name = "Teléfono 2")]
        public string? Telefonodos { get; set; }

        [Required(ErrorMessage = "El RFC es obligatorio")]
        [StringLength(13)]
        [Display(Name = "RFC")]
        public string? RFC { get; set; }

        [Required]
        [Display(Name = "IVA")]
        public int IDTipoIVA { get; set; }

        [StringLength(50)]
        [Display(Name = "Cuenta Contable")]
        public string? cuentaContable { get; set; }

        [Required]
        [Display(Name = "Uso CFDI")]
        public int IDUsoCFDI { get; set; }
    }

    public class vclientes
    {
        public int IDCliente { get; set; }

        public int IDRegimenFiscal { get; set; }
        public string? RegimenFiscal { get; set; }

        public int IDUsoCFDI { get; set; }
        public string? UsoCFDI { get; set; }

        public string? Empresa { get; set; }
        public string? Calle { get; set; }
        public string? NoExt { get; set; }
        public string? NoInt { get; set; }
        public string? Colonia { get; set; }
        public string? Municipio { get; set; }
        public string? CP { get; set; }

        public int IDEstado { get; set; }
        public string? Estado { get; set; }

        public int IDPais { get; set; }
        public string? Pais { get; set; }

        public int IDMoneda { get; set; }
        public string? Moneda { get; set; }

        public int IDFormaPago { get; set; }
        public string? ClaveFormaPago { get; set; }
        public string? FormaPago { get; set; }

        public int IDMetodoPago { get; set; }
        public string? ClaveMetodoPago { get; set; }
        public string? MetodoPago { get; set; }

        public string? Status { get; set; }

        public int IDCondicionesPago { get; set; }
        public string? ClaveCondicionesPago { get; set; }
        public string? Condiciones { get; set; }

        public string? Telefonouno { get; set; }
        public string? Telefonodos { get; set; }
        public string? RFC { get; set; }

        public int IDTipoIVA { get; set; }
        public decimal Tasa { get; set; }

        public string? cuentaContable { get; set; }
    }
}
