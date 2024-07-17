using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CCalle
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El campo ID de la calle es requerido")]
    public string IdCalle { get; set; } = null!;

    [Required(ErrorMessage = "El campo Nombre es requerido")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "El campo Número de Usuarios es requerido")]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "El campo Números de Usuarios solo debe contener números.")]
    public int NUsuarios { get; set; }
}
