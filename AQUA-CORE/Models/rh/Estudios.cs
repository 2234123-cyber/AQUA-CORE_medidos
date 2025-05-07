namespace AQUA_CORE.Models.rh
{
    public class Estudios
    {
        public int id_estudio { get; set; }
        public int id_empleado { get; set; }
        public string institucion { get; set; }
        public string tipo_estudio { get; set; }
        public string carrera { get; set; }
        public string grado_obtenido { get; set; }
        public DateTime  fecha_inicio { get; set; }
        public DateTime fecha_fin { get; set; }
        public bool titulado { get; set; }
        public string num_cedula { get; set; }
        public decimal promedio { get; set; }
        public string documento { get; set; }
        public string observaciones { get; set; }
        public string ruta { get; set; }

    }
}
