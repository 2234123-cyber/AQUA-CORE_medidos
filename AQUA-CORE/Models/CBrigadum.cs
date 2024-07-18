using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CBrigadum
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El campo Nombre es obligatorio.")]
    [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "El campo Nombre solo debe contener letras y espacios.")]
    [StringLength(250, ErrorMessage = "El campo Nombre no debe exeder los 250 caracteres.")]
    public string? Nombre { get; set; }

    [Required(ErrorMessage = "El campo Teléfono es obligatorio.")]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "El campo Teléfono solo debe contener números.")]
    [StringLength(12, ErrorMessage = "El campo Teléfono debe tener como máximo 12 dígitos.")]
    public string? Telefono { get; set; }
}
