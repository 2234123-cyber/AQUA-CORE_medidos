using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.rh
{
    [Table("nomina")]
    public class nomina
    {
        [Key]
        [Display(Name = "ID Nomina")]
        public int IdNomina { get; set; }
        [Display(Name = "De la Fecha inicial")]
        public DateTime FechaInicial { get; set; }
        [Display(Name = "A la Fecha final")]
        public DateTime FechaFinal { get; set; }
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
        [Display(Name = "Documento anexo")]
        public string documento{ get; set; }
        [Display(Name = "Ruta del archivo")]
        public string ruta { get; set; }
    }
}
