using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CContenedormaritimo
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int Idcmaritimo { get; set; }

    [Required(ErrorMessage = "El campo Clave del Contenedor es requerido")]
    public string ClaveContenedor { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;

    [Required(ErrorMessage = "El campo Fecha Inicial de Vigencia es requerido")]
    public DateTime? Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo Fecha Final de Vigencia es requerido")]
    public DateTime? Ffvigencia { get; set; }
}
