namespace AQUA_CORE.Models.Lecturas
{
    public class lecturas
    {
        public int? Id { get; set; }

        public int Cuenta { get; set; }

        public string Nombre { get; set; }
        public string? Comunidad { get; set; }

        public string? Colonia { get; set; }
        public string? Tarifa { get; set; }

        public int An_per { get; set; }

        public string? Mes { get; set; }

        public int Lectura_anterior { get; set; }
        public int Lectura_actual { get; set; }
        public int Consumom3 { get; set; }

        public string? SituacionPadron { get; set; }

        public string? SituacionHidrometro { get; set; }

        public string? SituacionMedicion { get; set; }
        public decimal Monto { get; set; }

        public string Observacion { get; set; }

        public int IdLecturista { get; set; }

        public int manaza { get; set; }
        public int lote { get; set; }
    }
}
