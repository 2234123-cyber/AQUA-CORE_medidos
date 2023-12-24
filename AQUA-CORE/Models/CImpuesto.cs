using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CImpuesto
{
    [Key]
    public int Idimpuesto { get; set; }

    [Required(ErrorMessage = "El campo Clave del Impuesto es obligatorio.")]
    [MaxLength(3, ErrorMessage = "El campo Clave del Impuesto no puede tener más de 3 caracteres.")] // Limita la longitud máxima del campo a 3 caracteres y establece un mensaje en caso de error
    public string ClaveImpuesto { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
    [MaxLength(5, ErrorMessage = "El campo Descripción no puede tener más de 5 caracteres.")] // Limita la longitud máxima del campo a 5 caracteres y establece un mensaje en caso de error
    public string Descripcion { get; set; } = null!;

    public bool Retencion { get; set; }

    public bool Traslado { get; set; }

    [MaxLength(10, ErrorMessage = "El campo Tipo no puede tener más de 10 caracteres.")] // Limita la longitud máxima del campo a 10 caracteres y establece un mensaje en caso de error
    public string? Tipo { get; set; }
}
