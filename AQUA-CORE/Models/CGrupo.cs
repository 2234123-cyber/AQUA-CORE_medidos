using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CGrupo
{
    [Key]
    public int Idgrupo { get; set; }

    [MaxLength(200, ErrorMessage = "El campo Descripcion del Grupo no puede tener más de 200 caracteres.")] // Limita la longitud máxima del campo a 200 caracteres y establece un mensaje en caso de error
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El campo Clave del Grupo es obligatorio.")]
    [MaxLength(2, ErrorMessage = "El campo Clave del Grupo no puede tener más de 2 caracteres.")] // Limita la longitud máxima del campo a 2 caracteres y establece un mensaje en caso de error
    public string ClaveGrupo { get; set; } = null!;
}
