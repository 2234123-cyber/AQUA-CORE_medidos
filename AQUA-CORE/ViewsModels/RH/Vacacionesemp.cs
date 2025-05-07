using System.ComponentModel;

namespace AQUA_CORE.ViewsModels.RH
{
    public class Vacacionesemp
    {
        public int id_permiso { get; set; }
        public int id_empleado { get; set; }
        [DisplayName("Número de empleado")]
        public string num_empleado { get; set; }
        [DisplayName("Nombre del empleado")]
        public string nombre_completo { get; set; }
        [DisplayName("Tipo de solicitud")]
        public string tipo { get; set; }
        [DisplayName("Fecha en que solicita")]
        public DateTime? fecha_solicitada { get; set; }
        [DisplayName("Fecha inicial solicitada")]   
        public DateTime? fecha_inicio { get; set; }
        [DisplayName("Fecha final solicitada")]
             public DateTime? fecha_fin { get; set; }
        [DisplayName("Estado de la solicitud")]
        public string estado { get; set; }
        [DisplayName("Con Goce de sueldo")]
        public bool goce_sueldo { get; set; }
        [DisplayName("Quien Autoriza o Niega")]
        public string autorizo { get; set; }
        [DisplayName("Fecha de Autorización o Negación")]
        public DateTime? fecha_autorizacion { get; set; }


    }
}
