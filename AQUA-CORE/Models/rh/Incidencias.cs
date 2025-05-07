using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AQUA_CORE.Models.rh
{
    [Table("incidencias")]
    public class Incidencias
    {

        [Key]
        public int IdIncidencia { get; set; }

        [Required]
        [Display(Name = "Empleado")]
        public int id_empleado { get; set; }

        [Required]
        [Display(Name = "Tipo de Incidencia")]
        public string TipoIncidencia { get; set; }

        [Required]
        [Display(Name = "Gravedad")]
        public string Gravedad { get; set; }

        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required]
        [Display(Name = "Fecha de la Incidencia")]
        [DataType(DataType.Date)]
        public DateTime FechaIncidencia { get; set; }

        [Required]
        [Display(Name = "Responsable del seguimiento")]
        public string Responsable { get; set; }

        [Display(Name = "Acción Tomada")]
        public string AccionTomada { get; set; }
        [Display(Name = "Estado de la incidencia")]
        public string Estado { get; set; }

        [Display(Name = "Impacto en el Desempeño")]
        public string ImpactoDesempeno { get; set; }

        [Display(Name = "Fecha de Resolución")]
        [DataType(DataType.Date)]
        public DateTime? FechaResolucion { get; set; }

        [Display(Name = "Firma del Supervisor")]
        public string FirmaSupervisor { get; set; }

        [Display(Name = "Observaciones")]
        public string Observaciones { get; set; }

        [Display(Name = "Notas del Comité")]
        public string NotasComite { get; set; }

        [Display(Name = "Documento")]
        public string documento { get; set; }

        [Display(Name = "Ruta del Documento")]
        public string ruta { get; set; }
    }

 

}
