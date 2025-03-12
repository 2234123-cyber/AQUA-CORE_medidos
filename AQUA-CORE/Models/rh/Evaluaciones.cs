using Google.Protobuf.WellKnownTypes;

namespace AQUA_CORE.Models.rh
{
    public class Evaluaciones
    {
        public int id_evaluacion { get; set; }
        public int id_puesto { get; set; }
        public int id_supervisor { get; set; }
        public DateTime fecha_evaluacion { get; set; }
        public string comentario { get; set; }
        public decimal calificacion_general { get; set; }
        public decimal trabajo_equipo { get; set; }
        public decimal responsabilidad { get; set; }
        public decimal innovacion { get; set; }
        public string recomendaciones { get; set; }
        public bool candidato_ascenso { get; set; }
    }
}
