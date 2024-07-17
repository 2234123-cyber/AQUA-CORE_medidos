using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CPeriocidadpago
{
    [Required(ErrorMessage = "El campo ID de Periocidad de Pago es requerido")]
    public int IdperiocidadPago { get; set; }

    [Required(ErrorMessage = "El campo Clave de Periocidad es requerido")]
    public string ClavePeriocidad { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;
}
