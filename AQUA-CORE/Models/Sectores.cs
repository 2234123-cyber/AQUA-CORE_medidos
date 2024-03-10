using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class Sectores
    {
        [Required(ErrorMessage = "El campo clave sección es requerido")]
        public string claveSec { get; set; }

        [Required(ErrorMessage = "El campo descripción es requerido")]
        public string descripcion { get; set; }
    }
}
