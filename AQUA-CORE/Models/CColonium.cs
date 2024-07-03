using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CColonium
{
    [Required(ErrorMessage = "El campo ID de la Colonia es requerido")]
    public int Idcolonia { get; set; }

    [Required(ErrorMessage = "El campo Código de la Colonia es requerido")]
    public string CColonia { get; set; } = null!;

    [Required(ErrorMessage = "El campo Código Postal es requerido")]
    public string CCodigoPostal { get; set; } = null!;

    [Required(ErrorMessage = "El campo Nombre de Asentamiento es requerido")]
    public string NomAsentamiento { get; set; } = null!;
}

