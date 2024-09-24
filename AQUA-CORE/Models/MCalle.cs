using System;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public partial class MCalle
    {
        [Required(ErrorMessage = "El campo ID País es requerido")]
        public int id_materialcalle { get; set; }

        [Required(ErrorMessage = "El campo Código es requerido")]
        public string material { get; set; } = null!;

    }
}
