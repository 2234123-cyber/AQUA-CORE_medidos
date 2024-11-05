using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models.solicitudes
{
    public class expedienteelectronico
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [StringLength(255)]
        public string Ruta { get; set; }

        [StringLength(250)]
        public string NombredeArchivo { get; set; }

        public DateTime? Fecha { get; set; }

        [Required]
        public int IDExterna { get; set; }
        [Required]
        public string Modulo { get; set; }
    }
}
