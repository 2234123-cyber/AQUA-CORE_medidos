using System.ComponentModel;

namespace AQUA_CORE.Models.rh
{
    public class vacaciones
    {

        public int id_permiso { get; set; }
        public int id_empleado { get; set; }
        [DisplayName("Tipo de solicitud")]
        public string tipo { get; set; }
        [DisplayName("Fecha en que solicita")]
        public DateTime fecha_solicitada { get; set; }
        [DisplayName("Fecha inicial solicitada")]
        public DateTime fecha_inicio { get; set; }
        [DisplayName("Fecha final solicitada")]
        public DateTime fecha_fin { get; set; }
        [DisplayName("Estado de la solicitud")]
        public string estado { get; set; }
        [DisplayName("Con Goce de sueldo")]
        public bool goce_sueldo { get; set; }
        [DisplayName("Quien Autoriza")]
        public string autorizo { get; set; }
        [DisplayName("Fecha de Autorización")]
        public DateTime? fecha_autorizacion { get; set; }
    }
}
