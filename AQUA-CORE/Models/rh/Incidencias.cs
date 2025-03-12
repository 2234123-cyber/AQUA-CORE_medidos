namespace AQUA_CORE.Models.rh
{
    public class Incidencias
    {
        public int IdIncidencia { get; set; }
        public int IdEmpleado { get; set; }
        public string TipoIncidencia { get; set; }
        public string Gravedad { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaIncidencia { get; set; }
        public DateTime? FechaResolucion { get; set; }
        public string Responsable { get; set; }
        public string AccionTomada { get; set; }
        public string Estado { get; set; }
        public string Observaciones { get; set; }
        public string DocumentoAdjunto { get; set; }
        
       
        public string ImpactoDesempeno { get; set; }
        public string NotasComite { get; set; }
        public string FirmaSupervisor { get; set; }

    }

}
