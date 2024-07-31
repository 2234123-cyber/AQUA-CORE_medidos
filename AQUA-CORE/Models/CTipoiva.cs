using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CTipoiva
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int IDTipoIva { get; set; }

    [Required(ErrorMessage = "El campo Tasa es requerido")]
    public decimal Tasa { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;
}
