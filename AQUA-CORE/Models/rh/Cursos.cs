using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.rh
{
    public class Cursos
    {
        public int id_curso { get; set; }

        [Required]
        public int id_empleado { get; set; }

        [Required(ErrorMessage = "La institución es obligatoria")]
        public string institucion { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime fecha { get; set; }

        [Required(ErrorMessage = "Las horas son obligatorias")]
        public int horas { get; set; }

        [Required(ErrorMessage = "El tipo es obligatorio")]
        public string tipo { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        public string titulo { get; set; }

        public string descripcion { get; set; }

        public string documento { get; set; }

        public string ruta { get; set; }
    }
}