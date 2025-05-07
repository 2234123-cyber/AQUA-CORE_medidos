
using Google.Protobuf.WellKnownTypes;

namespace AQUA_CORE.Models.rh
{
    public class Documento
    {
        public int id_documento { get; set; }
        public int id_empleado { get; set; }
        public string tipo { get; set; }
        public string archivo { get; set; }
        public DateTime? fecha_subida { get; set; }
        public string ruta { get; set; }
    }
}
