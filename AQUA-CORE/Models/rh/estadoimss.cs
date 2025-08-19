namespace AQUA_CORE.Models.rh
{
    public class estadoimss
    {
        public int ID { get; set; }

        public string Mes { get; set; } = string.Empty;

        public int Año { get; set; }

        public string? Observacion { get; set; }

        public string? Ruta { get; set; }

        public string? Documento { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}
