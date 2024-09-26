using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public partial class CAlmacenes
    {
        [Required(ErrorMessage = "El campo ID es requerido")]
        public int IDAlmacenes { get; set; }

        [Required(ErrorMessage = "El campo Nombre del Almacén es requerido")]
        public string Nombre_almacen { get; set; } = null!;

        [Required(ErrorMessage = "El campo Responsable es requerido")]
        public string Responsable { get; set; } = null!;
    }

}
