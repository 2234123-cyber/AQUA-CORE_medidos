using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CTipocomprobante
{
    [Required(ErrorMessage = "El campo ID Tipo de Comprobante es requerido")]
    public int IdtipoComprobante { get; set; }

    [Required(ErrorMessage = "El campo Clave Tipo de Comprobante es requerido")]
    public string ClaveTipoComprobante { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;

    [Required(ErrorMessage = "El campo Valor Máximo es requerido")]
    public string? ValorMaximo { get; set; }
}
