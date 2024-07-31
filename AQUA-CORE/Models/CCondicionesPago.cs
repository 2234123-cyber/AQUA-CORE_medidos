using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class CCondicionesPago
    {
        [Key]

        [Required(ErrorMessage = "El campo id_condicionesPago es requerido")]
        public int id_condicionesPago { get; set; }


        [Display(Name = "Clave de Condiciones de Pago")]

        [Required(ErrorMessage = "El campo Clave de Condiciones de Pago es requerido")]
        public string ClaveCondicionesPago { get; set; }


        [Required(ErrorMessage = "El campo Descripcion es requerido")]
        public string Descripcion { get; set; }


        [Display(Name = "Dias de Crédito")]

        [Required(ErrorMessage = "El campo Dias de Crédito es requerido")]
        public int Dias_Credito { get; set; }
     
    }
}
