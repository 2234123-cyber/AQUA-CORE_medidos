using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TuProyecto.Models
{
    [Table("Estados")]
    public class Estado
    {
        private string estado;

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDEstado { get; set; }

        [Required]
        [StringLength(50)]
        public string nombre { get => estado; set => estado = value; }  // Campo de tipo texto como "Activo", "Inactivo", etc.
    }
}
