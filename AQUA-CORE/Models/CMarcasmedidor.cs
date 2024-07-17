using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CMarcasmedidor
{
    [Required(ErrorMessage = "El campo ID de la Marca del Medidor es requerido")]
    public int IdMarcaMedidor { get; set; }

    [Required(ErrorMessage = "El campo ID de la Marca es requerido")]
    public string IdMarca { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El campo Digítos es requerido")]
    public int Digitos { get; set; }
}
