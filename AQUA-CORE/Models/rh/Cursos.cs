namespace AQUA_CORE.Models.rh
{
    public class Cursos
    {

        public int id_curso { get;set; }
        public int id_empleado { get; set; }
        public string nombre { get; set; }
        public string institucion { get; set; }
        public DateTime fecha { get; set; }
        public int horas { get; set; }
        public string tipo { get; set; }
        public string titulo { get; set; }
        public string documento { get; set; }
        public string descripcion { get; set; }
        
    }
}
