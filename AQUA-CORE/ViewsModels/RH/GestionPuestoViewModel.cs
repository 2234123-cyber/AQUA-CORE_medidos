using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.ViewsModels.RH
{
    public class GestionPuestoViewModel
    {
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

        [Display(Name = "Observación")]
        public string? observacion { get; set; }

        [Display(Name = "Documento")]
        public string? documento { get; set; }
        [Display(Name = "Ruta")]
        public string? ruta { get; set; }
        [Display(Name = "No. de empleado")]
        public string? num_empleado { get; set; }
        [Display(Name = "Nombre del empleado")]
        public string? nombre_completo { get; set; }
        [Display(Name = "Departamento")]
        public string? NombreDepartamento { get; set; }
        
        [Display(Name = "Puesto")]
        public string? nom_puesto { get; set; }
    }

}
