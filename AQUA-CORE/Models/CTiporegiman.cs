using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CTiporegiman
{
    [Required(ErrorMessage = "El campo ID de Tipo de Regimen es requerido")]
    public int IDTipoRegimen { get; set; }

    [Required(ErrorMessage = "El campo Clave de Tipo de Comprobante es requerido")]
    public int ClaveTipoComprobante { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;
}
