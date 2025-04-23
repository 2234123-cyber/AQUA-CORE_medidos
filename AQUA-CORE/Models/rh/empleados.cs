using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.rh
{
    public class empleados
    {
        [Key]
        public int id_empleado { get; set; }

        [Required]
        [StringLength(20)]
        public string num_empleado { get; set; }

        [Required]
        [StringLength(255)]
        public string nombre_completo { get; set; }

        [Required]
        [StringLength(18)]
        public string curp { get; set; }

        [Required]
        [StringLength(13)]
        public string rfc { get; set; }

        [Required]
        [StringLength(11)]
        public string num_Imss { get; set; }

        [Required]
        [StringLength(50)]
        public string nacionalidad { get; set; }

        public bool es_extranjero { get; set; } = false;

        [StringLength(25)]
        public string? documento_migratorio { get; set; }

        [StringLength(15)]
        public string? telefono { get; set; }

        [StringLength(100)]
        public string? email { get; set; }

        public bool estatus { get; set; } = true;

        [Required]
        [StringLength(100)]
        public string calle_empleado { get; set; }

        [Required]
        [StringLength(30)]
        public string no_int { get; set; }

        [Required]
        [StringLength(30)]
        public string no_ext { get; set; }

        [Required]
        [StringLength(5)]
        public string cp { get; set; }

        [Required]
        [StringLength(100)]
        public string colonia { get; set; }

        // Relación con c_estado
        public int? id_estado { get; set; }

        [ForeignKey("IdEstado")]
        public virtual CEstado? estado { get; set; }


    }


    public class VEmpleados {
        public int id_empleado { get; set; }
        public string num_empleado { get; set; }
        public string nombre_completo { get; set; }
        public string curp { get; set; }
        public string rfc { get; set; }
        public string num_Imss { get; set; }
        public string nacionalidad { get; set; }
        public bool es_extranjero { get; set; }
        public string? documento_migratorio { get; set; }
        public string? telefono { get; set; }
        public string? email { get; set; }
        public bool estatus { get; set; }
        public string calle_empleado { get; set; }
        public string no_int { get; set; }
        public string no_ext { get; set; }
        public string cp { get; set; }
        public string colonia { get; set; }
        public int? id_estado { get; set; }
        // Propiedades adicionales provenientes de la vista
        public string? c_estado { get; set; }
        public string? estado { get; set; }
        public int? IDPais { get; set; }
    }


    public class DetallesEmpleadoViewModel
    {
        public empleados Empleado { get; set; }
        public List<Experiencia> Experiencias { get; set; }
        public List<Estudios> Estudios { get; set; }
        public List<Cursos> Cursos { get; set; }
        public List<Referencia> Referencias { get; set; }
    }


}
