using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CSubtiporem
{
    [Required(ErrorMessage = "El campo ID Tipo de Remolque es requerido")]
    public int Idtremolque { get; set; }

    [Required(ErrorMessage = "El campo Clave Tipo de Región es requerido")]
    public string ClaveTipoRemolque { get; set; } = null!;

    [Required(ErrorMessage = "El campo Remolque Semi es requerido")]
    public string RemoSemi { get; set; } = null!;

    [Required(ErrorMessage = "El campo Fecha Inicial de Vigencia es requerido")]
    public DateOnly? Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo Fecha Final de Vigencia es requerido")]
    public DateOnly? Ffvigencia { get; set; }
}
