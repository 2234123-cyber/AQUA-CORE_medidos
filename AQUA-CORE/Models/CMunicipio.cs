using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CMunicipio
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int Idmunicipio { get; set; }

    [Required(ErrorMessage = "El campo Clave del Municipio es requerido")]
    public string CMunicipio1 { get; set; } = null!;

    [Required(ErrorMessage = "El campo Clave del Estado es requerido")]
    public string? CEstado { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string? Descripcion { get; set; }
}
