using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models
{
    public class MCalle
    {
        [Required(ErrorMessage = "El campo ID País es requerido")]
        public int id_materialcalle { get; set; }

        [Required(ErrorMessage = "El campo Código es requerido")]
        public string material { get; set; } = null!;

    }
}
