using System;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class Factibilidad
    { 
        public static string? Descripcion { get; internal set; }
        [Display(Name = "ID de Factibilidad")]
        public int ID_Factibilidades { get; set; }

        [Display(Name = "ID de Solicitud")]
        public int? ID_Solicitud { get; set; } 

        [Display(Name = "Fecha de Inspección")]
        [DataType(DataType.Date)]
        public DateTime? Fecha_Inspeccion { get; set; }

        [Display(Name = "ID de Tipo Verificado")]
        public int? ID_Tipo_Verificado { get; set; }

        [Display(Name = "ID de Brigada")]
        public int? ID_Brigada { get; set; }

        [Display(Name = "Fecha de Visita")]
        [DataType(DataType.Date)]
        public DateTime? Visita { get; set; }

        [Display(Name = "Fecha de Visitas 2")]

        [DataType(DataType.Date)]
        public DateTime? Visitas_2 { get; set; }

        [Display(Name = "ID de Diámetro Toma")]
        public int? ID_Diametro_Toma { get; set; }

        [Display(Name = "Capacidad cisterna")]
        public int? Capacidad_Cisterna { get; set; }

        [Display(Name = "Derivacion")]
        public int? Derivacion { get; set; }

        [Display(Name = "Capacidad alberca")]
        public int? Capacidad_Alberca { get; set; }

        [Display(Name = "Capacidad tinaco")]
        public int? Capacidad_Tinaco { get; set; }

        [Display(Name = "Latitud GPS")]
        public decimal? Latitud_GPS { get; set; }

        [Display(Name = "Longitud GPS")]
        public decimal? Longitud_GPS { get; set; }

        [Display(Name = "Estado")]
        [StringLength(100)]
        public string? Estado { get; set; }

        [Display(Name = "Fuente abastecimiento")]
        public int? ID_FuenteAbastecimiento { get; set; }

        [Display(Name = "Observaciones")]
        public string? Observaciones { get; set; }

    }

    public class vfactibilidades
    {
        [Key]
        public int ID_Factibilidades { get; set; }

        [Required]
        [Display(Name = "ID Solicitud")]
        public int ID_Solicitud { get; set; }

        [Required]
        [Display(Name = "Fecha de Inspección")]
        public DateTime Fecha_Inspeccion { get; set; }

        [Required]
        [Display(Name = "ID Tipo Verificado")]
        public int ID_Tipo_Verificado { get; set; }

        [StringLength(100)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required]
        [Display(Name = "ID Brigada")]
        public int ID_Brigada { get; set; }

        [StringLength(100)]
        [Display(Name = "Nombre")]
        public string NOMBRE { get; set; }

        [StringLength(100)]
        [Display(Name = "Visita")]
        public DateTime? Visita { get; set; }

        [StringLength(100)]
        [Display(Name = "Visitas 2")]
        public DateTime? Visitas_2 { get; set; }

        [Required]
        [Display(Name = "ID Diámetro Toma")]
        public int ID_Diametro_Toma { get; set; }

        [StringLength(100)]
        [Display(Name = "Definición")]
        public string Definicion { get; set; }

        [Required]
        [Display(Name = "Capacidad Cisterna")]
        public int Capacidad_Cisterna { get; set; }

        [StringLength(100)]
        [Display(Name = "Derivación")]
        public int Derivacion { get; set; }

        [Required]
        [Display(Name = "Capacidad Alberca")]
        public int Capacidad_Alberca { get; set; }

        [Required]
        [Display(Name = "Capacidad Tinaco")]
        public int Capacidad_Tinaco { get; set; }

        [Display(Name = "Latitud GPS")]
        public decimal Latitud_GPS { get; set; }
        [Display(Name = "Longitud GPS")]
        public decimal Longitud_GPS { get; set; }

        [StringLength(100)]
        [Display(Name = "Estado")]
        public string Estado { get; set; }

        [Display(Name = "ID Fuente Abastecimiento")]
        public int ID_FuenteAbastecimiento { get; set; }

        [StringLength(100)]
        [Display(Name = "Fuente")]
        public string Fuente { get; set; }

        [StringLength(50)]
        [Display(Name = "Observaciones")]
        public string Observaciones { get; set; }
    }

}
