namespace AQUA_CORE.Models.Padron
{
    public class Porcentajes
    {
        public int id { get; set; }
        public int tarifa_id { get; set; }
        public int periodo { get; set; }
        public decimal porcentaje { get; set; }
        public string tipo_servicio { get; set; }
    }
}