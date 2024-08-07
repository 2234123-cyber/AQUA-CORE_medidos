using System.ComponentModel.DataAnnotations;
namespace AQUA_CORE.Models

{
    public class Rutas
    {
        [Required(ErrorMessage = "El campo clave ruta es requerido")]
        public int id_ruta { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string Ruta { get; set; }

        [Required(ErrorMessage = "El campo clave región es requerido")]
        public int id_region { get; set; }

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

        
    }

    public enum TomaLecEnum
    {
        S,
        N,
        I
    }

    public enum CapturaEnum
    {
        S,
        N,
        I
    }

    public enum CalculoEnum
    {
        S,
        N,
        I
    }

    public enum AplicacionEnum
    {
        S,
        N,
        I
    }

    public enum CierreEnum
    {
        S,
        N
    }

    public class vrutas
    {
        [Required(ErrorMessage = "El campo clave ruta es requerido")]
        public int id_ruta { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string Ruta { get; set; }

        [Required(ErrorMessage = "El campo clave región es requerido")]
        public string REGION { get; set; }

        [Required(ErrorMessage = "El campo TomaLec es requerido")]
        public vTomaLecEnum TomaLec { get; set; }

        [Required(ErrorMessage = "El campo Captura es requerido")]
        public vCapturaEnum Captura { get; set; }

        [Required(ErrorMessage = "El campo Calculo es requerido")]
        public vCalculoEnum Calculo { get; set; }

        [Required(ErrorMessage = "El campo Aplicacion es requerido")]
        public vAplicacionEnum Aplicacion { get; set; }

        [Required(ErrorMessage = "El campo Cierre es requerido")]
        public vCierreEnum Cierre { get; set; }


    }

    public enum vTomaLecEnum
    {
        S,
        N,
        I
    }

    public enum vCapturaEnum
    {
        S,
        N,
        I
    }

    public enum vCalculoEnum
    {
        S,
        N,
        I
    }

    public enum vAplicacionEnum
    {
        S,
        N,
        I
    }

    public enum vCierreEnum
    {
        S,
        N
    }
}

