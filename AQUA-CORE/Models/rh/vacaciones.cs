namespace AQUA_CORE.Models.rh
{
    public class vacaciones
    {

        public int id_permiso { get; set; }
        public int id_empleado { get; set; }
        public string tipo { get; set; }
        public DateTime fecha_solicitada { get; set; }
        public DateTime fecha_inicio { get; set; }
        public DateTime fecha_fin { get; set; }
        public string estado { get; set; }
        public bool goce_sueldo { get; set; }
    }
}
