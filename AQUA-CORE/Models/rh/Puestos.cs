namespace AQUA_CORE.Models.rh
{
    public class Puestos
    {

    public int id_puesto { get; set; }
        public int id_empleado { get; set; }
        public string puesto { get; set; }
        public DateTime fecha_asignacion { get; set; }
        public DateTime fecha_final { get; set; }
        public string observacion { get; set; }
        public string documento { get; set; }
    }
}
