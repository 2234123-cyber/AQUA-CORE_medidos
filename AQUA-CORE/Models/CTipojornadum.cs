using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CTipojornadum
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int IdtipoJornada { get; set; }

    [Required(ErrorMessage = "El campo Clave de Tipo Comprobante es requerido")]
    public string ClaveTipoComprobante { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;
}
