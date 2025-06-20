namespace AQUA_CORE.Models.GC
{
    public class TurnoCorrespondencia
    {

        public int ID { get; set; }

        public int IDCorrespondencia { get; set; }

        public string Clasificacion { get; set; }

        public string TurnadoPor { get; set; }

        public string TurnadoA { get; set; }

        public string DepartamentoDestino { get; set; }

        public string Area { get; set; }

        public DateTime FechaHoraTurno { get; set; }

       

    }
}
