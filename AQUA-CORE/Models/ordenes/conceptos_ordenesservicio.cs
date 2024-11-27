namespace AQUA_CORE.Models.ordenes
{
    public class conceptos_ordenesservicio
    {
        public int ID { get; set; }
        public string Descripcion { get; set; }
        public int IDDepartamento { get; set; }
        public int IDDireccion { get; set; }
        public int Dias_normal { get; set; }
        public int Dias_urgue { get; set; }
        public bool EN_WEB { get; set; }
        public int IDUsuario { get; set; }

        public string IDUser { get; set; }
    }
}
