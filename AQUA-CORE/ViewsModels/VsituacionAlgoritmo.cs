using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.ViewsModels
{
    public class VsituacionAlgoritmo
    {
        [Key]
        public int Clave { get; set; } // Llave primaria de la situación

        [Required]
        [StringLength(10)] // Ajusta el tamaño según la base de datos
        public string Letra { get; set; } // Letra asociada a la situación

        [Required]
        [StringLength(255)] // Ajusta el tamaño según la base de datos
        public string Situacion { get; set; } // Descripción de la situación

        public int IDAlgoritmo { get; set; } // ID del algoritmo asociado

        [Required]
        [StringLength(50)] // Ajusta el tamaño según la base de datos
        public string Tipo { get; set; } // Tipo de la situación

        [StringLength(255)] // Ajusta el tamaño según la base de datos
        public string Algoritmo { get; set; } // Descripción del algoritmo

        [StringLength(255)] // Ajusta el tamaño según la base de datos
        public string Accion { get; set; } // Acción del algoritmo

        public int NodeMeses { get; set; } // Número de meses asociado al algoritmo

        public int IDEstadoToma { get; set; } // ID del estado de toma

        [StringLength(255)] // Ajusta el tamaño según la base de datos
        public string EstadoToma { get; set; } // Descripción del estado de toma

        [StringLength(255)] // Ajusta el tamaño según la base de datos
        public string CFondo { get; set; } // Fondo del estado de toma
    }
}
