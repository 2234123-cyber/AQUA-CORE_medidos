using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.ViewsModels
{
    public class ValgoritmoEstToma
    {
        [Key]
        public int Clave { get; set; } // Llave primaria del algoritmo

        [Required]
        [StringLength(255)] // Ajusta el tamaño según la base de datos
        public string Algoritmo { get; set; } // Descripción del algoritmo

        [StringLength(255)] // Ajusta el tamaño según la base de datos
        public string Accion { get; set; } // Acción asociada al algoritmo

        public int NodeMeses { get; set; } // Número de meses

        public int IDEstadoToma { get; set; } // ID del estado de toma

        [StringLength(255)] // Ajusta el tamaño según la base de datos
        public string EstadoToma { get; set; } // Descripción del estado de toma

        [StringLength(255)] // Ajusta el tamaño según la base de datos
        public string CFondo { get; set; } // Fondo del estado de toma
    }
}
