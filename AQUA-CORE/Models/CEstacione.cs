using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CEstacione
{
    [Key]
    public int Idestacion { get; set; }

    [MaxLength(10, ErrorMessage = "El campo Clave de Estación no puede tener más de 10 caracteres.")] // Limita la longitud máxima del campo a 10 caracteres y establece un mensaje en caso de error
    public string? Clave { get; set; }

    [MaxLength(20, ErrorMessage = "El campo Clave Id de Estación no puede tener más de 20 caracteres.")] // Limita la longitud máxima del campo a 20 caracteres y establece un mensaje en caso de error
    public string? ClaveId { get; set; }

    [MaxLength(200, ErrorMessage = "El campo Descripción de Estación no puede tener más de 200 caracteres.")] // Limita la longitud máxima del campo a 200 caracteres y establece un mensaje en caso de error
    public string? Descripcion { get; set; }

    [MaxLength(50, ErrorMessage = "El campo Nacionalidad de Estación no puede tener más de 50 caracteres.")] // Limita la longitud máxima del campo a 50 caracteres y establece un mensaje en caso de error
    public string? Nacionalidad { get; set; }

    [MaxLength(20, ErrorMessage = "El campo Designador de Estación no puede tener más de 20 caracteres.")] // Limita la longitud máxima del campo a 20 caracteres y establece un mensaje en caso de error
    public string? Designador { get; set; }

    [MaxLength(50, ErrorMessage = "El campo Línea de Estación no puede tener más de 50 caracteres.")] // Limita la longitud máxima del campo a 50 caracteres y establece un mensaje en caso de error
    public string? Linea { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:YYY-MM-dd}")]
    public DateTime? Fivigencia { get; set; }
    //public DateOnly? Fivigencia { get; set; }

    //[DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:YYY-MM-dd}")]
    public DateTime? Ffvigencia { get; set; }
    //public DateOnly? Ffvigencia { get; set; }
}
