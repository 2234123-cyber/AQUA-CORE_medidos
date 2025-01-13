  using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CEstado
{
    [Required(ErrorMessage = "El campo ID Estado es requerido")]
    public int IDEstado { get; set; }

    [Required(ErrorMessage = "El campo Estado es requerido")]
    public string c_estado { get; set; } = null!;

    [Required(ErrorMessage = "El campo ID País es requerido")]
    public string Estado { get; set; }

    [Required(ErrorMessage = "El campo Clave Estado es requerido")]
    public int IDPais { get; set; } 
}
