using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class Regiones
    {
        [Required(ErrorMessage = "El campo Clave Región es requerido")]
        public int idregion { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string clave_region { get; set; }

        [Required(ErrorMessage = "El campo Número de Usuarios es requerido")]
        public string Region { get; set; }
    }
}
