using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.ViewModels.Facturacion
{
    public class CierreViewModel
    {
        [Required(ErrorMessage = "El mes es obligatorio")]
        [StringLength(10, ErrorMessage = "Mes no válido")]
        public string Mes { get; set; }

        [Required(ErrorMessage = "El año es obligatorio")]
        [Range(2000, 2100, ErrorMessage = "Año no válido")]
        public int Anio { get; set; }
        public List<string> Errores { get; set; } = new();
    }
}
