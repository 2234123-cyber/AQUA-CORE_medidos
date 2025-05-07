using Google.Protobuf.WellKnownTypes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.rh
{
    [Table("evaluaciones_puestos")]
    public class Evaluaciones
    {
        [Key]
        [Display(Name = "Evaluación de Puesto")]
        public int id_evaluacion { get; set; }
        [Display(Name = "Empleado a Evaluar")]
        public int id_empleado { get; set; }
        [Display(Name = "Evaluador")]
        public int id_evaluador { get; set; }
        [Display(Name = "Fecha de evaluación")]
        public DateTime fecha_evaluacion { get; set; }
        [Range(0, 10, ErrorMessage = "El valor debe estar entre 0 y 10.")]
        [Display(Name = "Actitud")]
        public decimal ser_actitud { get; set; }
        [Range(0, 10, ErrorMessage = "El valor debe estar entre 0 y 10.")]
        [Display(Name = "Compromiso")]
        public decimal ser_compromiso { get; set; }
        [Range(0, 10, ErrorMessage = "El valor debe estar entre 0 y 10.")]
        [Display(Name = "Responsabilidad en el trabajo")]
        public decimal ser_responsabilidad { get; set; }
        [Range(0, 10, ErrorMessage = "El valor debe estar entre 0 y 10.")]
        [Display(Name = "Trabajo en equipo")]
        public decimal ser_trabajo_equipo { get; set; }
        [Range(0, 10, ErrorMessage = "El valor debe estar entre 0 y 10.")]
        [Display(Name = "Calidad en el trabajo")]
        public decimal hacer_calidad { get; set; }
        [Range(0, 10, ErrorMessage = "El valor debe estar entre 0 y 10.")]
        [Display(Name = "Desempeño de sus funciones")]
        public decimal hacer_desempeno { get; set; }
        [Range(0, 10, ErrorMessage = "El valor debe estar entre 0 y 10.")]
        [Display(Name = "Productividad")]
        public decimal hacer_productividad { get; set; }
        [Range(0, 10, ErrorMessage = "El valor debe estar entre 0 y 10.")]
        [Display(Name = "Adaptabilidad al puesto")]
        public decimal saber_adaptabilidad { get; set; }
        [Range(0, 10, ErrorMessage = "El valor debe estar entre 0 y 10.")]
        [Display(Name = "Innovación en su área")]
        public decimal saber_innovacion { get; set; }
        [Range(0, 10, ErrorMessage = "El valor debe estar entre 0 y 10.")]
        [Display(Name = "Dominio técnico")]
        public decimal saber_tecnica { get; set; }
        [Range(0, 10, ErrorMessage = "El valor debe estar entre 0 y 10.")]
        [Display(Name = "Calificación general")]
        public decimal calificacion_general { get; set; }
        [Display(Name = "Comentarios Generales")]
        public string comentario { get; set; }
        [Display(Name = "Recomendaciones del Evaluador")]
        public string recomendaciones { get; set; }
        [Display(Name = "Es candiato a ascenso")]
        public bool candidato_ascenso { get; set; }
        [Display(Name = "Nombre Documento")]
        public string documento { get; set; }
        [Display(Name = "Ruta del documento")]
        public string ruta { get; set; }
    }


    public class Evaluacionesresumen
    {
        [Key]
        [Display(Name = "Evaluación de Puesto")]
        public int id_evaluacion { get; set; }
        [Display(Name = "IDEmpleado")]
        public int id_empleado { get; set; }
        [Display(Name = "IDEvaluador")]
        public int id_evaluador { get; set; }
        [Display(Name = "Empleado a Evaluar")]
        public String empleado { get; set; }
        [Display(Name = "Evaluador")]
        public String evaluador { get; set; }

        [Display(Name = "Fecha de evaluación")]
        public DateTime fecha_evaluacion { get; set; }
        [Display(Name = "Ser")]
        public decimal ser { get; set; }
        [Display(Name = "Saber")]
        public decimal saber { get; set; }
        [Display(Name = "Hacer")]
        public decimal hacer { get; set; }
        [Display(Name = "Calificación general")]
        public decimal calificacion_general { get; set; }
    }
}
