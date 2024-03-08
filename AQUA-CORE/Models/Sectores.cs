using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class Sectores
    {
        [Required(ErrorMessage = "El campo clave sección es requerido")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "La longitud de la clave sección debe estar entre 3 y 50 caracteres")]
        public string claveSec { get; set; }

        [Required(ErrorMessage = "El campo descripción es requerido")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "La longitud de la descripción debe estar entre 3 y 100 caracteres")]
        public string descripcion { get; set; }
    }
}
