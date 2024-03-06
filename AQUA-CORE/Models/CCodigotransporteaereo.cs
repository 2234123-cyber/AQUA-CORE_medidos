using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CCodigotransporteaereo
{
    [Required(ErrorMessage = "El campo ID transporte aereo es requerido")]
    public int IdtransAereo { get; set; }

    [Required(ErrorMessage = "El campo clave transporte aereo es requerido")]
    public string Clave { get; set; } = null!;
    [Required(ErrorMessage = "El campo Nacionalidad aereo es requerido")]

    public string Nacionalidad { get; set; } = null!;
     [Required(ErrorMessage = "El campo Aerolinea  aereo es requerido")]

    public string Aerolinea { get; set; } = null!;
    [Required(ErrorMessage = "El campo designador aereo es requerido")]

    public string Designador { get; set; } = null!;

    [Required(ErrorMessage = "El campo clave transporte aereo es requerido")]
    public DateTime Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo Ffvigencia aereo es requerido")]
    public DateTime Ffvigencia { get; set; }
}
