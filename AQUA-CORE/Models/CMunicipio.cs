using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CMunicipio
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int IDMunicipio { get; set; }

    [Required(ErrorMessage = "El campo Clave del Municipio es requerido")]
    public string C_Municipio { get; set; } = null!;

    [Required(ErrorMessage = "El campo Clave del Estado es requerido")]
    public string C_Estado { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; }
}


public partial class vista_municipio
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int IDMunicipio { get; set; }

    [Required(ErrorMessage = "El campo Clave del Municipio es requerido")]
    public string C_Municipio { get; set; } = null!;

    [Required(ErrorMessage = "El campo Clave del Estado es requerido")]
    public string Estado { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; }
}