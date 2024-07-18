using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CTipodeservicio
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int Idtservicio { get; set; }

    [Required(ErrorMessage = "El campo Clave es requerido")]
    public string Clave { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;

    [Required(ErrorMessage = "El campo Fecha Inicial de Vigencia es requerido")]
    public DateOnly? Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo Fecha Final de Vigencia es requerido")]
    public DateOnly? Ffvigencia { get; set; }
}
