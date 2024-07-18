using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CTipocadenapago
{
    [Required(ErrorMessage = "El campo ID Tipo de Cadena Pago es requerido")]
    public int IdtipoCadenaPago { get; set; }

    [Required(ErrorMessage = "El campo Clave es requerido")]
    public string Clave { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;
}
