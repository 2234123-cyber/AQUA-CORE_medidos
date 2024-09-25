using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models
{
    public class MToma
    {
        [Required(ErrorMessage = "El campo ID Material Toma es requerido")]
        public int id_materialtoma { get; set; }

        [Required(ErrorMessage = "El campo Material es requerido")]
        public string material { get; set; } = null!;
    }
}
