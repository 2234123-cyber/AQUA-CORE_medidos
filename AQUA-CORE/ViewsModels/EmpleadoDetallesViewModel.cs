using AQUA_CORE.Models.rh;

namespace AQUA_CORE.ViewsModels
{
    public class EmpleadoDetallesViewModel
    {
        public empleados Empleado { get; set; }
        public IEnumerable<Experiencia> Experiencias { get; set; }
        public IEnumerable<Estudios> Estudios { get; set; }
        public IEnumerable<Cursos> Cursos { get; set; }
        public IEnumerable<Referencia> Referencias { get; set; }
        public IEnumerable<Documento> Documento { get; set; }
    }
}
