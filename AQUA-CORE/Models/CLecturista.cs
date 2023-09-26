using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CLecturista
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El campo Nombre es obligatorio.")]
    [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "El campo Nombre solo debe contener letras y espacios.")]
    public string? Nombre { get; set; }

    [Required(ErrorMessage = "El campo Teléfono es obligatorio.")]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "El campo Teléfono solo debe contener números.")]
    public string? Telefono { get; set; }
}
