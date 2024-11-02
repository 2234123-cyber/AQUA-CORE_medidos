using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace AQUA_CORE.Models

{
    public class Rutas
    {
        [Required(ErrorMessage = "El campo clave ruta es requerido")]
        public int id_ruta { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [DisplayName("Clave de la ruta")]
        public string claveruta { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string Ruta { get; set; }

        [Required(ErrorMessage = "El campo clave región es requerido")]
        public int id_region { get; set; }

        [Required(ErrorMessage = "El campo TomaLec es requerido")]
        public string TomaLec { get; set; }

        [Required(ErrorMessage = "El campo Captura es requerido")]
        public string Captura { get; set; }

        [Required(ErrorMessage = "El campo Calculo es requerido")]
        public string Calculo { get; set; }

        [Required(ErrorMessage = "El campo Aplicacion es requerido")]
        public string Aplicacion { get; set; }

        [Required(ErrorMessage = "El campo Cierre es requerido")]
        public string Cierre { get; set; }

       
    }

  

    public class vrutas
    {
        [Required(ErrorMessage = "El campo clave ruta es requerido")]
        public int id_ruta { get; set; }

        [DisplayName("Clave Ruta")]
        public string claveruta {  get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string Ruta { get; set; }

        [Required(ErrorMessage = "El campo clave región es requerido")]
        public string REGION { get; set; }

        public int id_region { get; set; }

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

