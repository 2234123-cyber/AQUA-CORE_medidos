using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class FuentesAbastecimiento
    {
        [Required(ErrorMessage = "El campo clave ruta es requerido")]
        public string id_fuente { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string NombreFuenteAbastecimiento { get; set; }

        [Required(ErrorMessage = "El campo clave región es requerido")]
        public int MetrosCubicos { get; set; } // Cambiado a int
    }
}
