namespace AQUA_CORE.Models.GC
{
    public class Correspondencia
    {


    public int ID { get; set; }

    public string Clasificacion { get; set; }

    public string NoOficio { get; set; }

    public int IDTipoDocto { get; set; }

    public DateTime FechaHora { get; set; }

    public string EntidadEmisora { get; set; }

    public string Asunto { get; set; }

    public string Telefono { get; set; }

     public string SellosCorrespondientes { get; set; }

        public string UsuarioFirma { get; set; }

        public string Observaciones { get; set; }

        public int IDEstado { get; set; }

        public string Area { get; set; }

        public string DepartamentoDirigido { get; set; }

        public bool ReciboApoyo { get; set; }

        public int IDBeneficio { get; set; }

        public string PorcentajeBeneficio { get; set; }

        public decimal ApoyoEconomicoMonto { get; set; }

        public string Facebook { get; set; }

        public string Twitter { get; set; }

        public string OtraRedSocial { get; set; }

        public string Status { get; set; }

        public string Ruta { get; set; }

        public string Documento { get; set; }
    }
}
