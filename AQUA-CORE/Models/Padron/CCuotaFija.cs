using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.Padron
{
    public class CCuotaFija
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("CTarifa")]
        public int tarifaId { get; set; } // Relación con la tabla c_tarifas

        public CTarifa tarifa { get; set; } // Propiedad de navegación

        [Required]
        [Range(1900, 2100, ErrorMessage = "El periodo debe estar entre 1900 y 2100")]
        public int periodo { get; set; } // Año en que aplica la cuota

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "La cuota debe ser un número positivo")]
        public decimal cuota { get; set; } // Monto de la cuota

        [Required]
        [StringLength(50)]
        public string tipo_servicio { get; set; } // Puede ser 'Alcantarillado', 'Saneamiento' o 'Tarifa Fija'

        [Required]
        [StringLength(50)]
        public string tipo_cobro { get; set; } // Puede ser 'Fijo', 'Prcentaje'
    }
}
