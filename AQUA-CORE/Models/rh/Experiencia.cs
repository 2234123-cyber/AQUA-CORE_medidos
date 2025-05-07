namespace AQUA_CORE.Models.rh
{
    public class Experiencia
    {
    public int id_experiencia { get; set; }
        public int id_empleado { get; set; }
        public string empresa { get; set; }
        public string puesto { get; set; }
        public DateTime fecha_inicio { get; set; }
        public DateTime fecha_fin { get; set; }
        public string descripcion { get; set; }
        public string contacto_referencia { get; set; }
        public string telefono_referencia { get; set; }
        public string email_referencia { get; set; }
        public string tipo_contrato { get; set; }
        public string motivo_salida { get; set; }
        public string documento { get; set; }
        public bool verificado { get; set; }
        public string observaciones_jefe { get; set; }
      public string ruta { get; set; }

    }
}
