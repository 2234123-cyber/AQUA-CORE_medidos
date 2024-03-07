using System.ComponentModel.DataAnnotations;
namespace AQUA_CORE.Models

{
    public class Rutas
    {
        [Required(ErrorMessage = "El campo clave ruta es requerido")]
        public string Id { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El campo clave región es requerido")]
        public string IdRegion { get; set; }

        [Required(ErrorMessage = "El campo TomaLec es requerido")]
        public TomaLecEnum TomaLec { get; set; }

        [Required(ErrorMessage = "El campo Captura es requerido")]
        public CapturaEnum Captura { get; set; }

        [Required(ErrorMessage = "El campo Calculo es requerido")]
        public CalculoEnum Calculo { get; set; }

        [Required(ErrorMessage = "El campo Aplicacion es requerido")]
        public AplicacionEnum Aplicacion { get; set; }

        [Required(ErrorMessage = "El campo Cierre es requerido")]
        public CierreEnum Cierre { get; set; }

        [Required(ErrorMessage = "El campo número de usuarios es requerido")]
        public double NUsuarios { get; set; }
    }

    public enum TomaLecEnum
    {
        S,
        N
    }

    public enum CapturaEnum
    {
        S,
        N
    }

    public enum CalculoEnum
    {
        S,
        N
    }

    public enum AplicacionEnum
    {
        S,
        N
    }

    public enum CierreEnum
    {
        S,
        N
    }
}

