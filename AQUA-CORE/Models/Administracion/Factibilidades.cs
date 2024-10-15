using System;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class Factibilidad
    {
        [Display(Name = "ID de Factibilidad")]
        public int ID_Factibilidad { get; set; }

        [Display(Name = "ID de Solicitud")]
        public int? ID_Solicitud { get; set; }

        [Display(Name = "Fecha de Inspección")]
        public DateTime? Fecha_Inspeccion { get; set; }

        [Display(Name = "ID de Tipo Verificado")]
        public int? ID_Tipo_Verificado { get; set; }

        [Display(Name = "ID de Brigada")]
        public int? ID_Brigada { get; set; }

        [Display(Name = "Fecha de Visita")]
        public DateTime? Visita { get; set; }

        [Display(Name = "Fecha de Visitas 2")]
        public DateTime? Visitas_2 { get; set; }

        [Display(Name = "ID de Diámetro Toma")]
        public int? ID_Diametro_Toma { get; set; }
    }
}
