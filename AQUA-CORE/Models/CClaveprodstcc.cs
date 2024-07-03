using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CClaveprodstcc
{
    [Required(ErrorMessage = "El campo ID de Clae es requerido")]
    public int IdclaveStcc { get; set; }

    [Required(ErrorMessage = "El campo Clave es requerido")]
    public string? Clave { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El campo Fecha de inicio de la Vigencia es requerido")]
    public DateTime Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo Fecha de Finalización de la Vigencia es requerido")]
    public DateTime Ffvigencia { get; set; }
}
