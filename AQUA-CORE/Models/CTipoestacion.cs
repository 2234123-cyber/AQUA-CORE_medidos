using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CTipoestacion
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int Idtestacion { get; set; }

    [Required(ErrorMessage = "El campo Clave Estación es requerido")]
    public string ClaveEstacion { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción de Estación es requerido")]
    public string DescripcionEstacion { get; set; } = null!;

    [Required(ErrorMessage = "El campo Clave de Transporte es requerido")]
    public string? ClaveTransporte { get; set; }

    [Required(ErrorMessage = "El campo Fecha Inicial de Vigencia es requerido")]
    public DateOnly? Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo Fecha Final de Vigencia es requerido")]
    public DateOnly? Ffvigencia { get; set; }
}
