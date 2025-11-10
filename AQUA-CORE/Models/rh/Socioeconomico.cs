using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore; // arriba del archivo, si usas [Precision]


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

        // 👇 NUEVO: ingreso mensual del solicitante (NULL en BD)
        // Socioeconomico
        [Column("ingreso_mensual")]
        [Precision(10, 2)] // o [Column(TypeName = "decimal(10,2)")]
        [Range(typeof(decimal), "0", "9999999999.99", ErrorMessage = "El ingreso mensual debe ser >= 0")]
        public decimal? IngresoMensual { get; set; }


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


    [Table("socio_apoyos")]
    public class SocioApoyos
    {
        [Key]
        public long id_estudio { get; set; }

        [StringLength(2)]
        public string recibio_apoyo { get; set; } = "No";

        [StringLength(200)]
        public string? tipo_apoyo { get; set; }

        [Precision(10, 2)]
        [Range(typeof(decimal), "0", "9999999999.99", ErrorMessage = "El monto debe ser >= 0")]
        public decimal? monto_apoyo { get; set; }

        [StringLength(2)]
        public string otro_familiar_apoyo { get; set; } = "No";

        [StringLength(20)]
        public string? familiar_que_recibe { get; set; }

        [StringLength(150)]
        public string? otro_familiar { get; set; }

        [StringLength(1000)]
        public string? diagnostico { get; set; }

        // 👇 Para la vista (no se guardan en BD)
        [NotMapped]
        public bool RecibioApoyoBool
        {
            get => string.Equals(recibio_apoyo, "Si", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(recibio_apoyo, "Sí", StringComparison.OrdinalIgnoreCase);
            set => recibio_apoyo = value ? "Si" : "No";
        }

        [NotMapped]
        public bool OtroFamiliarApoyoBool
        {
            get => string.Equals(otro_familiar_apoyo, "Si", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(otro_familiar_apoyo, "Sí", StringComparison.OrdinalIgnoreCase);
            set => otro_familiar_apoyo = value ? "Si" : "No";
        }
    }


    [Table("socio_verificacion")]
    public class SocioVerificacion
    {
        [Key]
        public long id_estudio { get; set; }   // clave = misma que socio_estudio

        [Column("metodo_verificacion")]
        [StringLength(20)]
        public string? Metodo { get; set; } = "OFICINA";

        [Column("observaciones_verificacion")]
        [StringLength(500)]
        public string? Observaciones { get; set; }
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
        public decimal? IngresoMensual { get; set; }  // 👈 NUEVO (opcional)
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

        // Apoyo (en PascalCase y tipos útiles)
        public bool? RecibioApoyo { get; set; }         // <- bool? para imprimir Sí/No
        public string? TipoApoyo { get; set; }
        public decimal? MontoApoyo { get; set; }
        public bool? OtroFamiliarApoyo { get; set; }    // <- bool? (no string)
        public string? FamiliarQueRecibe { get; set; }
        public string? OtroFamiliar { get; set; }
        public string? Diagnostico { get; set; }

        // 👇 NUEVO
        // Verificación
        public string? MetodoVerificacion { get; set; }          // "OFICINA", "VISITA_DOMICILIARIA", "VISITA_COLATERAL"
        public string? ObservacionesVerificacion { get; set; }   // comentarios opcionales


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
        // 👇 NUEVO
        public SocioApoyos Apoyos { get; set; } = new SocioApoyos();

        // 👇 NUEVO
        public SocioVerificacion Verificacion { get; set; } = new SocioVerificacion();

        public List<SocioIntegrante> Integrantes { get; set; } = new();
        public List<SocioSaludFamiliar> SaludFamilia { get; set; } = new();


    }





    // tablas firmas y archivo
    public class ArchivoCreate
    {
        public string? Categoria { get; set; }
        public string? NombreOriginal { get; set; }
    }

    public class SocioArchivo
    {
        public long IdArchivo { get; set; }
        public long IdEstudio { get; set; }
        public string NombreOriginal { get; set; } = "";
        public string RutaStorage { get; set; } = "";
        public string ContentType { get; set; } = "";
        public long TamanoBytes { get; set; }
        public string? Categoria { get; set; }
        public string? ChecksumSha256 { get; set; }
        public DateTime CreadoEn { get; set; }
        public int? CreadoPor { get; set; }
    }

    public class FirmaRol
    {
        public int id_firma_rol { get; set; }
        public string nombre { get; set; } = "";
        public string? default_nombre_firmante { get; set; }
        public bool activo { get; set; }
        public int orden { get; set; }
    }

    public class SocioFirma
    {
        public long IdFirma { get; set; }
        public long IdEstudio { get; set; }
        public int IdFirmaRol { get; set; }
        public string RolNombre { get; set; } = "";
        public string? NombreFirmante { get; set; }
        public string RutaImagen { get; set; } = "";
        public DateTime FirmadoEn { get; set; }
        public int? CreadoPor { get; set; }
    }

    // 👇 NUEVO: este es el que usa tu controlador
    public class FirmaCreate
    {
        public int IdFirmaRol { get; set; }
        public string? NombreFirmante { get; set; }
    }




}

