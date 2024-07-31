using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CColonias
{
    [Required(ErrorMessage = "El campo ID de la Colonia es requerido")]
    public int IDColonia { get; set; }

    [Required(ErrorMessage = "El campo Código de la Colonia es requerido")]
    public string C_Colonia { get; set; } = null!;

    [Required(ErrorMessage = "El campo Código Postal es requerido")]
    public string C_CodigoPostal { get; set; } = null!;

    [Required(ErrorMessage = "El campo Nombre de Asentamiento es requerido")]
    public string NomAsentamiento { get; set; } = null!;
}

