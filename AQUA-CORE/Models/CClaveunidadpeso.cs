using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CClaveunidadpeso
{
    [Required(ErrorMessage = "El campo ID peso es requerido")]
    public int Idpeso { get; set; }

    [Required(ErrorMessage = "El campo Clave de Unidad es requerido")]
    public string ClaveUnidad { get; set; } = null!;

    [Required(ErrorMessage = "El campo Nombre es requerido")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El campo Nota es requerido")]
    public string? Nota { get; set; }

    [Required(ErrorMessage = "El campo Fecha de Inicio de la Vigencia es requerido")]
    public DateTime Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo Fecha de Finalización de la Vigencia es requerido")]
    public DateTime Ffvigencia { get; set; }

    [Required(ErrorMessage = "El campo Símbolo es requerido")]
    public string? Simbolo { get; set; }

    [Required(ErrorMessage = "El campo Bandera es requerido")]
    public string Bandera { get; set; } = null!;
}
