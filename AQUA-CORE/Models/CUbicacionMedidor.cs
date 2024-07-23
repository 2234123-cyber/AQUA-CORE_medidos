using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class CUbicacionMedidor
    {
        [Key]
        public int id_ubiMedidor { get; set; }

        [Required(ErrorMessage = "El campo Descripción es requerido")]
        public string Descripcion { get; set; }

    }
}
