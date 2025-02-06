using AQUA_CORE.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models.Padron
{
    public class CCuotasmedidas
    {
        [Key]
        public int id { get; set; }

        [Required]
        [ForeignKey("CTarifa")]
        public int tarifa_id { get; set; } // Relación con la tabla c_tarifas

        public CTarifa Tarifa { get; set; } // Propiedad de navegación

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "La cuota debe ser un número positivo")]
        public decimal Cuota { get; set; } // Monto de la cuota

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "El periodo debe ser un valor numérico positivo")]
        public decimal periodo { get; set; } // Periodo en el cual aplica la cuota (puede ser mensual, trimestral, etc.)

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "El rango inferior debe ser un valor numérico positivo")]
        public decimal rango_inferior { get; set; } // Rango inferior del consumo

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "El rango superior debe ser un valor numérico positivo")]
        public decimal rango_superior { get; set; } // Rango superior del consumo

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser un número positivo")]
        public decimal monto { get; set; } // Monto de la cuota en función del rango
    }
}