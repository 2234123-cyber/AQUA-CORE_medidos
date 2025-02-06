using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.Padron
{
    public class CCuotasmedidas
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("CTarifa")]
        public int TarifaId { get; set; } // Relación con la tabla c_tarifas

        public CTarifa Tarifa { get; set; } // Propiedad de navegación

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "La cuota debe ser un número positivo")]
        public decimal Cuota { get; set; } // Monto de la cuota

        [Required]
        [StringLength(50)]
        public string TipoServicio { get; set; } // Puede ser 'Alcantarillado', 'Saneamiento' o 'Tarifa Fija'

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "El periodo debe ser un valor numérico positivo")]
        public decimal Periodo { get; set; } // Periodo en el cual aplica la cuota (puede ser mensual, trimestral, etc.)

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "El rango inferior debe ser un valor numérico positivo")]
        public decimal RangoInferior { get; set; } // Rango inferior del consumo

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "El rango superior debe ser un valor numérico positivo")]
        public decimal RangoSuperior { get; set; } // Rango superior del consumo

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser un número positivo")]
        public decimal Monto { get; set; } // Monto de la cuota en función del rango
    }
}
