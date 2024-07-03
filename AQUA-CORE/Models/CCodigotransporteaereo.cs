using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CCodigotransporteaereo
{
    [Required(ErrorMessage = "El campo ID de Transporte aereo es requerido")]
    public int IdtransAereo { get; set; }

    [Required(ErrorMessage = "El campo Clave transporte Aéreo es requerido")]
    public string Clave { get; set; } = null!;
    [Required(ErrorMessage = "El campo Nacionalidad Aéreo es requerido")]

    public string Nacionalidad { get; set; } = null!;
     [Required(ErrorMessage = "El campo Aerolinea Aéreo es requerido")]

    public string Aerolinea { get; set; } = null!;
    [Required(ErrorMessage = "El campo Designador Aéreo es requerido")]

    public string Designador { get; set; } = null!;

    [Required(ErrorMessage = "El campo Clave Transporte Aéreo es requerido")]
    public DateTime Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo Fecha de finalización de Vigencia Aéreo es requerido")]
    public DateTime Ffvigencia { get; set; }
}
