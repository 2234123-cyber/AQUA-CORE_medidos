using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.rh
{
    [Table("evaluadores")]
    public class Evaluador
    {
        [Key]
        [Display(Name = "ID Evaluador")]
        public int id_evaluador { get; set; }

        [Display(Name = "Es interno")]
        public bool es_interno { get; set; }

        [Display(Name = "ID Empleado")]
        public int? id_empleado { get; set; }  // Nullable si puede ser externo

        [Required]
        [StringLength(200)]
        [Display(Name = "Nombre")]
        public string nombre { get; set; }

        [StringLength(13)]
        [Display(Name = "RFC")]
        public string rfc { get; set; }

        [StringLength(200)]
        [Display(Name = "Empresa")]
        public string empresa { get; set; }

        [StringLength(250)]
        [Display(Name = "Dirección")]
        public string direccion { get; set; }

        [StringLength(20)]
        [Display(Name = "Teléfono")]
        public string telefono { get; set; }

        [StringLength(100)]
        [EmailAddress]
        [Display(Name = "Correo Electrónico")]
        public string email { get; set; }

        [Display(Name = "Activo")]
        public bool activo { get; set; }
    }
}