using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CCvetransporte
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int Idcve { get; set; }

    [Required(ErrorMessage = "El campo Clave es requerido")]
    public string? Clave { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;

    [Required(ErrorMessage = "El campo Fecha Inicial de Vigencia es requerido")]
    public DateTime? Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo Fecha Final de Vigencia es requerido")]
    public DateTime? Ffvigencia { get; set; }

    [Required(ErrorMessage = "El campo Versión es requerido")]
    public string Version { get; set; } = null!;

    [Required(ErrorMessage = "El campo Revisión es requerido")]
    public int Revision { get; set; }

    [Required(ErrorMessage = "El campo Fecha de la Publicación es requerido")]
    public DateTime? Fpublicacion { get; set; }
}
