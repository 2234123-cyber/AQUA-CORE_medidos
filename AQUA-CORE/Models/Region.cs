using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class Region
    {
        [Required(ErrorMessage = "El campo Clave Región es requerido")]
        public string idRegion { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string NombreRegion { get; set; }

        [Required(ErrorMessage = "El campo Número de Usuarios es requerido")]
        public double N_Usuarios { get; set; }
    }
}
