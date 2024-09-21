using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CMonedum
{
    [Key]
    public int Idmoneda { get; set; }

    [Required(ErrorMessage = "El campo Clave de Moneda es obligatorio.")]
    [MaxLength(3, ErrorMessage = "El campo Clave de Moneda no puede tener más de 3 caracteres.")] // Limita la longitud máxima del campo a 3 caracteres y establece un mensaje en caso de error
    public string ClaveMoneda { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
    [MaxLength(100, ErrorMessage = "El campo Descripción no puede tener más de 100 caracteres.")] // Limita la longitud máxima del campo a 100 caracteres y establece un mensaje en caso de error
    public string Descripcion { get; set; } = null!;

    [Required(ErrorMessage = "El campo Numero de Decimales es obligatorio.")]
    [Range(0, int.MaxValue, ErrorMessage = "El valor debe ser mayor o igual a cero")]
    public int NoDecimales { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El valor debe ser mayor o igual a cero")]
    public int? Variacion { get; set; }
}
