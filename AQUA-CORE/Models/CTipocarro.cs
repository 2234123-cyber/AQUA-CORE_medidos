using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CTipocarro
{
    [Required(ErrorMessage = "El campo ID Tipo de Carro es requerido")]
    public int IdtipoCarro { get; set; }

    [Required(ErrorMessage = "El campo Clave es requerido")]
    public string? Clave { get; set; }

    [Required(ErrorMessage = "El campo Tipo de Carro es requerido")]
    public string? TipoCarro { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El campo Fecha Inicial de Vigencia es requerido")]
    public DateOnly? Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo Fecha Final de Vigencia es requerido")]
    public DateOnly? Ffvigencia { get; set; }
}
