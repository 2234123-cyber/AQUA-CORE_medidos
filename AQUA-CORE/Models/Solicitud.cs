using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models.Solicitud
{
    public class Solicitud
    {
        [Key]
        public int IDSolicitud { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Solicitado por")]
        public string solicitadopor { get; set; }

        [StringLength(50)]
        [Display(Name = "Parentesco")]
        public string parentesco { get; set; }

        [Required]
        [Display(Name = "Comunidad")]
        public int IDComunidad { get; set; }

        [Required]
        [Display(Name = "Estado del Predio")]
        public int IDEstadoPredio { get; set; }

        [Required]
        [Display(Name = "Tipo de Usuario")]
        public int IDTipoUsuario { get; set; }

        [Required]
        [Display(Name = "Tipo de Contrato")]
        public int IDTipoContrato { get; set; }

        [StringLength(255)]
        [Display(Name = "Referencias")]
        public string Referencias { get; set; }

        [Required]
        [Display(Name = "Fecha")]
        public DateTime Fecha { get; set; }

        [Required]
        [Display(Name = "Régimen Fiscal")]
        public int IDRegimenFiscal { get; set; }

        [StringLength(100)]
        [Display(Name = "Nombre del Propietario")]
        public string NombrePropietario { get; set; }

        [Required]
        [Display(Name = "Calle")]
        public int id_calle { get; set; }

        [StringLength(100)]
        [Display(Name = "Número Exterior")]
        public string NoExt { get; set; }

        [StringLength(50)]
        [Display(Name = "Número Interior")]
        public string NoInt { get; set; }

        [Required]
        [Display(Name = "Colonia")]
        public int IDColonia { get; set; }

        [Required]
        [Display(Name = "Municipio")]
        public int IDMunicipio { get; set; }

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
        [Display(Name = "Forma de Pago")]
        public int IDFormaPago { get; set; }

        [Required]
        [Display(Name = "Método de Pago")]
        public int IDMetodoPago { get; set; }

        [StringLength(30)]
        [Display(Name = "Estado de la Solicitud")]
        public string Status { get; set; }

        [Display(Name = "Condiciones de Pago")]
        public int IDCondicionesPago { get; set; }

        [StringLength(20)]
        [Display(Name = "Teléfono 1")]
        public string Telefonouno { get; set; }

        [StringLength(20)]
        [Display(Name = "Teléfono 2")]
        public string Telefonodos { get; set; }

        [StringLength(13)]
        [Display(Name = "RFC")]
        public string RFC { get; set; }

        [Required]
        [Display(Name = "Tipo de IVA")]
        public int IDTipoIVA { get; set; }

        [StringLength(50)]
        [Display(Name = "Cuenta Contable")]
        public string cuentaContable { get; set; }

        [Required]
        [Display(Name = "Uso CFDI")]
        public int IDUsoCFDI { get; set; }

        [Display(Name = "Region")]
        public int idregion { get; set; }

        [StringLength(20)]
        [Display(Name = "Region")]
        public String Region { get; set; }


        [Display(Name = "Ruta")]
        public int id_ruta { get; set; }

        [StringLength(20)]
        [Display(Name = "Ruta")]
        public String Ruta { get; set; }

        [Display(Name = "Manzana")]
        public int Manzana { get; set; }

        [Display(Name = "Lote")]
        public int Lote { get; set; }

        [StringLength(255)]
        [Display(Name = "Ubicacion")]
        public string Ubicacion { get; set; }

    }

    public class vsolicitudusuario
    {
        [Key]
        public int IDSolicitud { get; set; }

        [StringLength(100)]
        [Display(Name = "Solicitado Por")]
        public string SolicitadoPor { get; set; }

        [StringLength(50)]
        [Display(Name = "Parentesco")]
        public string Parentesco { get; set; }

        [Required]
        [Display(Name = "ID Comunidad")]
        public int IDComunidad { get; set; }

        [StringLength(100)]
        [Display(Name = "Comunidad")]
        public string Comunidad { get; set; }

        [Required]
        [Display(Name = "ID Estado Predio")]
        public int IDEstadoPredio { get; set; }

        [StringLength(100)]
        [Display(Name = "Estado del Predio")]
        public string EstadoPredio { get; set; }

        [Required]
        [Display(Name = "ID Tipo Usuario")]
        public int IDTipoUsuario { get; set; }

        [StringLength(100)]
        [Display(Name = "Tipo de Usuario")]
        public string TipoUsuario { get; set; }

        [Required]
        [Display(Name = "ID Tipo Contrato")]
        public int IDTipoContrato { get; set; }

        [StringLength(100)]
        [Display(Name = "Tipo de Contrato")]
        public string TipoContrato { get; set; }

        [StringLength(255)]
        [Display(Name = "Referencias")]
        public string Referencias { get; set; }

        [Required]
        [Display(Name = "Fecha")]
        public DateTime Fecha { get; set; }

        [Required]
        [Display(Name = "ID Régimen Fiscal")]
        public int IDRegimenFiscal { get; set; }

        [StringLength(100)]
        [Display(Name = "Régimen Fiscal")]
        public string RegimenFiscal { get; set; }

        [StringLength(100)]
        [Display(Name = "Nombre del Propietario")]
        public string NombrePropietario { get; set; }

        [Required]
        [Display(Name = "Calle")]
        public int id_calle { get; set; }

        [StringLength(100)]
        [Display(Name = "Número Exterior")]
        public string NoExt { get; set; }

        [StringLength(50)]
        [Display(Name = "Número Interior")]
        public string NoInt { get; set; }

        [Required]
        [Display(Name = "ID Colonia")]
        public int IDColonia { get; set; }

        [StringLength(100)]
        [Display(Name = "Nombre del Asentamiento")]
        public string NombreAsentamiento { get; set; }

        [Required]
        [Display(Name = "ID Municipio")]
        public int IDMunicipio { get; set; }

        [StringLength(100)]
        [Display(Name = "Municipio")]
        public string Municipio { get; set; }

        [StringLength(5)]
        [Display(Name = "Código Postal")]
        public string CP { get; set; }

        [Required]
        [Display(Name = "ID Estado")]
        public int IDEstado { get; set; }

        [StringLength(100)]
        [Display(Name = "Estado")]
        public string Estado { get; set; }

        [Required]
        [Display(Name = "ID País")]
        public int IDPais { get; set; }

        [StringLength(100)]
        [Display(Name = "País")]
        public string Pais { get; set; }

        [Required]
        [Display(Name = "ID Moneda")]
        public int IDMoneda { get; set; }

        [StringLength(100)]
        [Display(Name = "Moneda")]
        public string Moneda { get; set; }

        [Required]
        [Display(Name = "ID Forma de Pago")]
        public int IDFormaPago { get; set; }

        [StringLength(10)]
        [Display(Name = "Clave Forma de Pago")]
        public string ClaveFormaPago { get; set; }

        [StringLength(100)]
        [Display(Name = "Forma de Pago")]
        public string FormaPago { get; set; }

        [Required]
        [Display(Name = "ID Método de Pago")]
        public int IDMetodoPago { get; set; }

        [StringLength(10)]
        [Display(Name = "Clave Método de Pago")]
        public string ClaveMetodoPago { get; set; }

        [StringLength(100)]
        [Display(Name = "Método de Pago")]
        public string MetodoPago { get; set; }

        [Required]
        [Display(Name = "ID Uso CFDI")]
        public int IDUsoCFDI { get; set; }

        [StringLength(10)]
        [Display(Name = "Clave CFDI")]
        public string ClaveCFDI { get; set; }

        [StringLength(100)]
        [Display(Name = "Uso CFDI")]
        public string UsoCFDI { get; set; }

        [StringLength(30)]
        [Display(Name = "Estado")]
        public string Status { get; set; }

        [Required]
        [Display(Name = "ID Condiciones de Pago")]
        public int IDCondicionesPago { get; set; }

        [StringLength(10)]
        [Display(Name = "Clave Condiciones de Pago")]
        public string ClaveCondicionesPago { get; set; }

        [StringLength(100)]
        [Display(Name = "Condiciones de Pago")]
        public string Condiciones { get; set; }

        [StringLength(20)]
        [Display(Name = "Teléfono 1")]
        public string Telefonouno { get; set; }

        [StringLength(20)]
        [Display(Name = "Teléfono 2")]
        public string Telefonodos { get; set; }

        [StringLength(13)]
        [Display(Name = "RFC")]
        public string RFC { get; set; }

        [Required]
        [Display(Name = "ID Tipo IVA")]
        public int IDTipoIVA { get; set; }

        [StringLength(10)]
        [Display(Name = "Tasa IVA")]
        public string Tasa { get; set; }

        [StringLength(50)]
        [Display(Name = "Cuenta Contable")]
        public string CuentaContable { get; set; }

        [Display(Name = "Region")]
        public int idregion { get; set; }

        [StringLength(20)]
        [Display(Name = "Region")]
        public String Region { get; set; }


        [Display(Name = "Ruta")]
        public int id_ruta { get; set; }

        [StringLength(20)]
        [Display(Name = "Ruta")]
        public String Ruta { get; set; }


        [Display(Name = "Manzana")]
        public int Manzana { get; set; }

        [Display(Name = "Lote")]
        public int Lote { get; set; }

        [StringLength(255)]
        [Display(Name = "Ubicacion")]
        public string Ubicacion { get; set; }


    }
}
