using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.rh
{
    [Table("gestion_puestos")]
    public class gestion_puestos
    {
        [Key]
        public int id_gestionpuesto { get; set; }

        [Display(Name = "Empleado")]
        public int id_empleado { get; set; }
        [Display(Name = "Departamento")]
        public int id_departamento { get; set; }
        [Display(Name = "Puesto")]
        public int id_puesto { get; set; }
        [Display(Name = "Fecha de asignación")]
        public DateTime fecha_asignacion { get; set; }

        [Display(Name = "Fecha final")]
        public DateTime? fecha_final { get; set; }
        [StringLength(255)]

        [Display(Name = "Observación")]
        public string? observacion { get; set; }
        [StringLength(255)]

        [Display(Name = "Documento")]
        public string? documento { get; set; }
        [Display(Name = "Ruta")]
        public string? ruta { get; set; }
    }
}
