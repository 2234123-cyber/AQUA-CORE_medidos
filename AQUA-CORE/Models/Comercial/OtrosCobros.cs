namespace AQUA_CORE.Models.Comercial
{
    public class OtrosCobros
    {


        public int ID { get; set; }

        public int IDUsuario { get; set; }

        public int IDconcepto { get; set; }

        public bool Tieneiva { get; set; }
        public decimal? Subtotal { get; set; }

        public decimal? Total { get; set; }

        public decimal? Subtotalresta { get; set; }

        public decimal? Totalresta { get; set; }

        public string IDUser { get; set; }

    }
}
