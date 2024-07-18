using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CContenedor
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int Idcontenedor { get; set; }

    [Required(ErrorMessage = "El campo Colonia es requerido")]
    public string CColonia { get; set; } = null!;

    [Required(ErrorMessage = "El campo Código Postal es requerido")]
    public int CCodigoPostal { get; set; }

    [Required(ErrorMessage = "El campo Nombre de Asentamiento es requerido")]
    public string? NomAsentamiento { get; set; }

    [Required(ErrorMessage = "El campo Fecha Inicial de Vigencia es requerido")]
    public DateTime? Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo Fecha Final de Vigencia es requerido")]
    public DateTime? Ffvigencia { get; set; }
}
