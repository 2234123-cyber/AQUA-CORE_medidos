namespace AQUA_CORE.Models.GC
{
    public class SeguimientoCorrespondencia
    {

        public int IDSeguimiento { get; set; }

        public int IDCorrespondencia { get; set; }

        public string TipoCorrespondencia { get; set; }

        public DateTime FechaSeguimiento { get; set; }

        public string UsuarioResponsable { get; set; }

        public string Observaciones { get; set; }

        public string AccionesTomadas { get; set; }

        public int IDEstado { get; set; }

        public string DocumentoAdjunto { get; set; }

        public string RutaAdjunto { get; set; }

      
    }
}

