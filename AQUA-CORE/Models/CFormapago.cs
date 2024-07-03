using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CFormapago
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int IdformaPago { get; set; }

    [Required(ErrorMessage = "El campo Clave de Forma de Pago es requerido")]
    public string ClaveFormaPago { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;
}
