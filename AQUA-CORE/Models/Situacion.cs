using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class CSituacion
    {
        [Required(ErrorMessage = "El campo clave de situación es requerido")]
        public int Clave { get; set; } 

        public string Letra { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string Situacion { get; set; } = null!;



        [Required(ErrorMessage = "El campo algoritmo es requerido")]
        public int Algoritmo { get; set; }

        [Required(ErrorMessage = "El campo Tipo es requerido")]
        public TipoEnum Tipo { get; set; }


        
    }


    public enum TipoEnum
    {
        Medición,
        Padrón,
        Hidrómetro
    }
}
