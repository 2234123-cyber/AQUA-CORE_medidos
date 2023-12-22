using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CMese
{
    [Key]
    [Range(1, int.MaxValue, ErrorMessage = "El valor debe ser mayor o igual a 1")]
    public int Idmes { get; set; }

    [Required(ErrorMessage = "El campo Mes es obligatorio.")]
    [MaxLength(70, ErrorMessage = "El campo Mes no puede tener más de 70 caracteres.")] // Limita la longitud máxima del campo a 70 caracteres y establece un mensaje en caso de error
    public string Mes { get; set; } = null!;
}
