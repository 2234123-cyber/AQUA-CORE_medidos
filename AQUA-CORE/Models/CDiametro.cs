using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CDiametro
{
    [Key]
    public int Iddiam { get; set; }

    [Required(ErrorMessage = "El campo Clave del Diámetro es obligatorio.")]
    [MaxLength(5, ErrorMessage = "El campo Clave del Diámetro no puede tener más de 5 caracteres.")] // Limita la longitud máxima del campo a 5 caracteres y establece un mensaje en caso de error
    public string IdDiametro { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
    [MaxLength(50, ErrorMessage = "El campo Descripción no puede tener más de 50 caracteres.")] // Limita la longitud máxima del campo a 50 caracteres y establece un mensaje en caso de error
    public string? Descripcion { get; set; }
}
