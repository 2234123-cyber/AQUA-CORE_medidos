using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class fuenteAbastecimiento
    {
        [Required(ErrorMessage = "Este campo es requerido")]
        [Display(Name = "ID de Fuente de Abastecimiento")]
        public int id { get; set; }

        [Required(ErrorMessage = "Este campo es requerido")]
        public string nombre { get; set; }
        [Required(ErrorMessage = "Este campo es requerido")]
        public string concesion { get; set; }
        [Required(ErrorMessage = "Este campo es requerido")]
        public DateTime fechacreacion { get; set; }
        [Required(ErrorMessage = "Este campo es requerido")]
        public int volumen { get; set; }
        [Required(ErrorMessage = "Este campo es requerido")]
        public string medida { get; set; }
        [Required(ErrorMessage = "Este campo es requerido")]
        public Decimal Flujovolumen { get; set; }
        [Required(ErrorMessage = "Este campo es requerido")]
        public string medidaflujo { get; set; }
        [Required(ErrorMessage = "Este campo es requerido")]
        [StringLength(50)]
        public string Estatus { get; set; }
    }
}

