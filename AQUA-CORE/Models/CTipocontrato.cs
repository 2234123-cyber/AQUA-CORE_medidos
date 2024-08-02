using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CTipocontrato
{
    [Required(ErrorMessage = "El campo ID Tipo de Contrato es requerido")]
    public int IDTipoContrato { get; set; }

    [Required(ErrorMessage = "El campo Clave Tipo de Contrato es requerido")]
    public string ClaveTipoContrato { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;
}
