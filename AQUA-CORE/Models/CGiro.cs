using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CGiro
{
    [Required(ErrorMessage = "El campo Clave Región es requerido")]
    public int IdcodGir { get; set; }

    [Required(ErrorMessage = "El campo Código de Giro es requerido")]
    public string Codgir { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;

    [Required(ErrorMessage = "El campo Número de Usuarios es requerido")]
    public decimal NUsuarios { get; set; }

    [Required(ErrorMessage = "El campo Promedio Anual es requerido")]
    public decimal ProAnual { get; set; }
}
