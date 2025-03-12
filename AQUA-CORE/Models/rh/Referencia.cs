namespace AQUA_CORE.Models.rh
{
    public class Referencia
    {

        public int id_referencia { get; set; }
        public int id_empleado { get; set; }
        public string tipo { get; set; }
        public string nombre { get; set; }
        public int edad { get; set; }
        public bool dependiente { get; set; }
        public string Telefono { get; set; }
    }
}
