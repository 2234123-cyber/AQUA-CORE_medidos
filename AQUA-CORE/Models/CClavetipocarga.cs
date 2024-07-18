using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CClavetipocarga
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int IdtipoCarga { get; set; }

    [Required(ErrorMessage = "El campo Clave es requerido")]
    public string Clave { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;

    [Required(ErrorMessage = "El campo Fecha de Inicio de la Vigencia es requerido")]
    public DateTime Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo fecha de Finalización de la Vigencia es requerido")]
    public  DateTime Ffvigencia { get; set; }
}
