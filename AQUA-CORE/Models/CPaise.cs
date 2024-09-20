using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
    

namespace AQUA_CORE.Models;

[Table("c_paises")]
public partial class CPaise
{
    [Required(ErrorMessage = "El campo ID País es requerido")]
    public int Idpais { get; set; }

    [Required(ErrorMessage = "El campo Código es requerido")]
    public string Codigo { get; set; } = null!;

    [Required(ErrorMessage = "El campo País es requerido")]
    public string Pais { get; set; } = null!;
}
