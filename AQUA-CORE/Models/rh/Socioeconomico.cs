using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;


namespace AQUA_CORE.Models.rh
{
    [Table("socio_estudio")]
    public class Socioeconomico
    {
        [Key]
        public long id_estudio { get; set; }

        [Required]
        public int cuenta { get; set; }

        public int? idusuario_padron { get; set; }

        //public DateTime fecha_levantamiento { get; set; } = DateTime.UtcNow;

        // ⚠️ Mejor NO poner default en C# si la BD ya lo define; ver nota abajo.
        public DateTime fecha_levantamiento { get; set; }   // fecha/hora local recomendada

        public DateTime? fecha_vencimiento { get; set; }    // se calcula: +1 año
        public bool activo { get; set; }                    // vigente = true / vencido = false


        [StringLength(30)]
        public string? folio_interno { get; set; }

        // Snapshot solicitante (mínimo para Index)
        [Required, StringLength(150)]
        public string nombre_solicitante { get; set; } = null!;


        [Column("ap_paterno")]
        [StringLength(100)]
        public string? ApPaterno { get; set; }  // <- nullable

        [Column("ap_materno")]
        [StringLength(100)]
        public string? ApMaterno { get; set; }  // <- nullable


        [Column("fecha_nacimiento")]
        public DateTime? FechaNacimiento { get; set; }

        [Column("edad")]
        public int? Edad { get; set; }

        [Column("telefono")]
        [StringLength(30)]
        public string Telefono { get; set; }

        [Column("celular")]
        [StringLength(30)]
        public string Celular { get; set; }

        // Snapshot domicilio
        [Column("calle")]
        [StringLength(200)]
        public string Calle { get; set; }

        [Column("num_ext")]
        [StringLength(20)]
        public string NumExt { get; set; }

        [Column("num_int")]
        [StringLength(20)]
        public string? NumInt { get; set; }

        [Column("colonia")]
        [StringLength(200)]
        public string Colonia { get; set; }

        [Column("cp")]
        [StringLength(10)]
        public string CP { get; set; }

        [Column("comunidad")]
        [StringLength(200)]
        public string Comunidad { get; set; }

        [Column("municipio")]
        [StringLength(200)]
        public string Municipio { get; set; }

        [Column("estado")]
        [StringLength(200)]
        public string Estado { get; set; }

        // Estado civil y discapacidad
        [Column("estado_civil")]
        [StringLength(20)]
        public string EstadoCivil { get; set; }

        [Column("discapacidad")]
        [StringLength(20)]
        public string Discapacidad { get; set; } = "Ninguna";

        [Column("cabeza_familia")]
        [StringLength(2)] // "Sí" o "No"
        public string CabezaFamilia { get; set; } = "No";


        // Tenencia de la vivienda
        [Column("tenencia_vivienda")]
        [StringLength(30)]
        public string TenenciaVivienda { get; set; }

        // Observaciones generales
        [Column("observaciones")]
        [StringLength(500)]
        public string? Observaciones { get; set; }

        // Útil para la UI (no se guarda en BD)
        [NotMapped]
        public bool Vencido => fecha_vencimiento.HasValue && DateTime.Today >= fecha_vencimiento.Value.Date;

    }

    // Modelo solo-lectura para la vista vusuario (búsqueda)
    public class VUsuarioRh
    {
        public int cuenta { get; set; }
        public int? IDUsuario { get; set; }
        public string? Nombre { get; set; }

        public int? IDcalle { get; set; }
        public string? Calle { get; set; }
        public string? NumExt { get; set; }
        public string? Numint { get; set; }

        public int? IDColonia { get; set; }
        public string? NombreAsentamiento { get; set; } // colonia
        public string? CP { get; set; }

        public string? Comunidad { get; set; }
        public string? Municipio { get; set; }
        public string? Estado { get; set; }

        public string? Direccion { get; set; } // concatenada (opcional)
        public string? Telefono { get; set; }
        public string? Telefono2 { get; set; }
        public string? Region { get; set; }
        public string? Ruta { get; set; }
        public string? email { get; set; }
        public int? UltimaLectura { get; set; }
    }


    [Table("socio_vivienda")]
    public class SocioVivienda
    {
        [Key] public long id_estudio { get; set; }
        public string? tipo_vivienda { get; set; }  // 'Casa','Departamento','Condominio','Otro'

        public byte? plantas { get; set; }
        public byte? no_recamaras { get; set; }
        public byte? no_banos { get; set; }
        public bool tiene_sala { get; set; }
        public bool tiene_comedor { get; set; }
        public bool tiene_cocina { get; set; }
        public bool tiene_patio { get; set; }
        public bool tiene_cochera { get; set; }
        public string? piso { get; set; }         // 'Tierra','Cemento'
        public string? techo { get; set; }        // 'Ladrillo','Concreto','Lamina','Carton'
        public string? automovil { get; set; }    // 'Propio','Prestado','No tiene'
        public string? condicion_vivienda { get; set; } // 'Muy buenas','Buenas','Regulares','Malas'
        public string? especificacion_espacio { get; set; }

        // servicios de equipamiento
        public bool srv_energia_electrica { get; set; }
        public bool srv_drenaje { get; set; }
        public bool srv_agua_potable { get; set; }
        public bool srv_instalacion_gas { get; set; }
        public bool srv_telefono_fijo { get; set; }
        public bool srv_telefono_celular { get; set; }
        public bool srv_internet { get; set; }

        // equipamiento del hogar
        public bool eq_television { get; set; }
        public bool eq_microondas { get; set; }
        public bool eq_radio_stereo { get; set; }
        public bool eq_computadora { get; set; }
        public bool eq_videojuegos { get; set; }
        public bool eq_refrigerador { get; set; }
        public bool eq_lavadora { get; set; }
        public bool eq_sala { get; set; }
        public bool eq_comedor { get; set; }
    }

    [Table("socio_gastos")]
    public class SocioGastos
    {
        [Key] public long id_estudio { get; set; }
        public decimal alimentacion { get; set; }
        public decimal transporte { get; set; }
        public decimal gas { get; set; }
        public decimal plan_celular { get; set; }
        public decimal educacion { get; set; }
        public decimal renta { get; set; }
        public decimal luz { get; set; }
        public decimal ropa_calzado { get; set; }
        public decimal diversiones { get; set; }
        public decimal servicios_tv { get; set; }
        public decimal agua { get; set; }
        public decimal internet { get; set; }
        public decimal ahorros_tandas { get; set; }
        public string? otros_descripcion { get; set; }
        public decimal otros_monto { get; set; }
        public decimal combustible { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal total_mensual { get; set; }   // <- calculada en BD
    }

    [Table("socio_salud")]
    public class SocioSalud
    {
        [Key] public long id_estudio { get; set; }
        // Coberturas
        public bool srv_imss { get; set; }
        public bool srv_issste { get; set; }
        public bool srv_seguro_bienestar { get; set; }
        public bool srv_particular { get; set; }
        // Enf
        public bool enf_cancer { get; set; }
        public bool enf_presion_baja { get; set; }
        public bool enf_cardiopata { get; set; }
        public bool enf_hipertension { get; set; }
        public bool enf_cardiacos { get; set; }
        public bool enf_alzheimer { get; set; }
        public bool enf_epilepsia { get; set; }
        public bool enf_renales { get; set; }
        public bool enf_diabetes { get; set; }
        public string? enf_otros_texto { get; set; }
    }

    [Table("socio_integrante")]
    public class SocioIntegrante
    {
        [Key] public long id_integrante { get; set; }
        public long id_estudio { get; set; }
        [Required] public string nombre { get; set; } = null!;
        public int? edad { get; set; }
        public string? parentesco { get; set; }
        public string? escolaridad { get; set; }
        public string? ocupacion { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Ingreso no negativo")]
        public decimal ingreso_mensual { get; set; }
    }

    [Table("socio_salud_familiar")]
    public class SocioSaludFamiliar
    {
        [Key] public long id_salud_fam { get; set; }
        public long id_estudio { get; set; }
        [Required] public string nombre_completo { get; set; } = null!;
        [Required] public string enfermedad { get; set; } = null!;
        public string? parentesco { get; set; }
    }




    public class EstudioExcelDto
    {
        public long IdEstudio { get; set; }
        public int Cuenta { get; set; }
        public DateTime FechaLevantamiento { get; set; }
        public string? FolioInterno { get; set; }

        public string? NombreSolicitante { get; set; }
        public int? Edad { get; set; }
        public string? EstadoCivil { get; set; }
        public bool CabezaFamiliaBool { get; set; } // usa bool en DTO para imprimir “Sí/No”
        public string? Discapacidad { get; set; }

        public string? Calle { get; set; }
        public string? NumExt { get; set; }
        public string? NumInt { get; set; }
        public string? Colonia { get; set; }
        public string? CP { get; set; }
        public string? Comunidad { get; set; }
        public string? Municipio { get; set; }
        public string? Estado { get; set; }

        // Vivienda
        public string? TipoVivienda { get; set; }
        public int? Plantas { get; set; }
        public int? Recamaras { get; set; }
        public int? Banos { get; set; }
        public string? Piso { get; set; }
        public string? Techo { get; set; }
        public string? Automovil { get; set; }
        public string? Condicion { get; set; }
        public bool SrvElectricidad { get; set; }
        public bool SrvDrenaje { get; set; }
        public bool SrvAgua { get; set; }
        public bool SrvGas { get; set; }
        public bool SrvTelefono { get; set; }
        public bool SrvCelular { get; set; }
        public bool SrvInternet { get; set; }

        // Gastos
        public decimal GtoAlimentacion { get; set; }
        public decimal GtoTransporte { get; set; }
        public decimal GtoGas { get; set; }
        public decimal GtoPlanCelular { get; set; }
        public decimal GtoEducacion { get; set; }
        public decimal GtoCombustible { get; set; }
        public decimal GtoRenta { get; set; }
        public decimal GtoLuz { get; set; }
        public decimal GtoRopaCalzado { get; set; }
        public decimal GtoDiversiones { get; set; }
        public decimal GtoServiciosTv { get; set; }
        public decimal GtoAgua { get; set; }
        public decimal GtoInternet { get; set; }
        public decimal GtoAhorrosTandas { get; set; }
        public decimal GtoOtrosMonto { get; set; }
        public decimal GtoTotal { get; set; }

        // Resumen familia
        public int NumIntegrantes { get; set; }
        public decimal SumaIngresosIntegrantes { get; set; }
        public int NumSaludFamilia { get; set; }

        public string? Observaciones { get; set; }
    }

    public class IntegranteExcelDto
    {
        public long IdEstudio { get; set; }
        public string? Nombre { get; set; }
        public int? Edad { get; set; }
        public string? Parentesco { get; set; }
        public string? Escolaridad { get; set; }
        public string? Ocupacion { get; set; }
        public decimal IngresoMensual { get; set; }
    }

    public class SaludFamExcelDto
    {
        public long IdEstudio { get; set; }
        public string? NombreCompleto { get; set; }
        public string? Enfermedad { get; set; }
        public string? Parentesco { get; set; }
    }

    public class EstudiosExcelResult
    {
        public List<EstudioExcelDto> Estudios { get; set; } = new();
        public List<IntegranteExcelDto> Integrantes { get; set; } = new();
        public List<SaludFamExcelDto> SaludFam { get; set; } = new();
    }









    // ViewModel de creación (una sola forma)
    public class SocioEstudioCreateVM
    {
        public Socioeconomico Estudio { get; set; } = new Socioeconomico();
        public SocioVivienda Vivienda { get; set; } = new SocioVivienda();
        public SocioGastos Gastos { get; set; } = new SocioGastos();
        public SocioSalud Salud { get; set; } = new SocioSalud();
        public List<SocioIntegrante> Integrantes { get; set; } = new();
        public List<SocioSaludFamiliar> SaludFamilia { get; set; } = new();
    }
}

