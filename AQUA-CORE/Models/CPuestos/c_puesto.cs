using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AQUA_CORE.Models.CPuestos
{
    public class c_puesto
    {
        [Key]
        [Display(Name = "ID Puesto")]
        public int id_puesto { get; set; }

        [Display(Name = "Puesto")]
        public string nom_puesto { get; set; }

    }
}
