using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public partial class CAlmacenistas
    {
        [Required(ErrorMessage = "El campo ID es requerido")]
        public int IDAlmacenista { get; set; }

        [Required(ErrorMessage = "El campo Nombre es requerido")]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "El campo Teléfono es requerido")]
        
        public string Telefono { get; set; } = null!;
    }
}
