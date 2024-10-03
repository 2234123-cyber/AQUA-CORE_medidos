using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class Declaraciones
    {
        [Display(Name = "id de la declaracion")]
        public int IdDeclaraciones { get; set; }

        [Display(Name = "tipo de declaracion")]
        public string tipo { get; set; }

        [Display(Name = "Descripción de la declaracion")]
        public string Descripcion { get; set; }
        
    }
}
