using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CDerechosdepaso
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int Idderecho { get; set; }

    [Required(ErrorMessage = "El campo Clave Paso es requerido")]
    public string ClavePaso { get; set; } = null!;

    [Required(ErrorMessage = "El campo Derecho Paso es requerido")]
    public string DerechoPaso { get; set; } = null!;

    [Required(ErrorMessage = "El campo Entre es requerido")]
    public string Entre { get; set; } = null!;

    [Required(ErrorMessage = "El campo Hasta es requerido")]
    public string Hasta { get; set; } = null!;

    [Required(ErrorMessage = "El campo Otorga Recibe es requerido")]
    public string OtorgaRecibe { get; set; } = null!;

    [Required(ErrorMessage = "El campo Concesionario es requerido")]
    public string Concesionario { get; set; } = null!;

    [Required(ErrorMessage = "El campo Fecha Inicial de Vigencia es requerido")]
    public DateOnly? Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo Fecha Final de Vigencia es requerido")]
    public DateOnly? Ffvigencia { get; set; }
}
