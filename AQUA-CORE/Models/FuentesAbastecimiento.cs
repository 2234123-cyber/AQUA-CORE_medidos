using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class FuentesAbastecimiento
    {
        [Required(ErrorMessage = "El campo clave fuente es requerido")]
        public string id_fuente { get; set; }

        [Required(ErrorMessage = "El campo Nombre Fuente es requerido")]
        public string NombreFuenteAbastecimiento { get; set; }

        [Required(ErrorMessage = "El campo Metros Cúbicos es requerido")]
        public int MetrosCubicos { get; set; }
        
    }
}

