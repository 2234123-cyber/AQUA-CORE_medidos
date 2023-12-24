using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CMaterialpeligroso
{
    [Key]
    public int IdmatP { get; set; }

    [MaxLength(70, ErrorMessage = "El campo Clave del Material Peligroso no puede tener más de 70 caracteres.")] // Limita la longitud máxima del campo a 70 caracteres y establece un mensaje en caso de error
    public string? ClaveMatP { get; set; }

    [MaxLength(500, ErrorMessage = "El campo Descripción no puede tener más de 500 caracteres.")] // Limita la longitud máxima del campo a 500 caracteres y establece un mensaje en caso de error
    public string? Descripcion { get; set; }

    [MaxLength(30, ErrorMessage = "El campo Clase div no puede tener más de 30 caracteres.")] // Limita la longitud máxima del campo a 30 caracteres y establece un mensaje en caso de error
    public string? Clasediv { get; set; }

    [MaxLength(30, ErrorMessage = "El campo Peligro Sec no puede tener más de 30 caracteres.")] // Limita la longitud máxima del campo a 30 caracteres y establece un mensaje en caso de error
    public string? PeligSec { get; set; }

    [MaxLength(30, ErrorMessage = "El campo Grupo Emb Env no puede tener más de 30 caracteres.")] // Limita la longitud máxima del campo a 30 caracteres y establece un mensaje en caso de error
    public string? GrupoEmbEnv { get; set; }

    [MaxLength(70, ErrorMessage = "El campo Disp Esp no puede tener más de 70 caracteres.")] // Limita la longitud máxima del campo a 70 caracteres y establece un mensaje en caso de error
    public string? DispEsp { get; set; }

    [MaxLength(70, ErrorMessage = "El campo Cant Lim no puede tener más de 70 caracteres.")] // Limita la longitud máxima del campo a 70 caracteres y establece un mensaje en caso de error
    public string? CantLim { get; set; }

    [MaxLength(70, ErrorMessage = "El campo Cant Exp no puede tener más de 70 caracteres.")] // Limita la longitud máxima del campo a 70 caracteres y establece un mensaje en caso de error
    public string? CantExp { get; set; }

    [MaxLength(100, ErrorMessage = "El campo Embalaje no puede tener más de 100 caracteres.")] // Limita la longitud máxima del campo a 100 caracteres y establece un mensaje en caso de error
    public string? Embalaje { get; set; }

    [MaxLength(50, ErrorMessage = "El campo Rig no puede tener más de 50 caracteres.")] // Limita la longitud máxima del campo a 50 caracteres y establece un mensaje en caso de error
    public string? Rig { get; set; }

    [MaxLength(70, ErrorMessage = "El campo Cisternas no puede tener más de 70 caracteres.")] // Limita la longitud máxima del campo a 70 caracteres y establece un mensaje en caso de error
    public string? Cisternas { get; set; }

    [MaxLength(70, ErrorMessage = "El campo Contenedores no puede tener más de 70 caracteres.")] // Limita la longitud máxima del campo a 70 caracteres y establece un mensaje en caso de error
    public string? Contenedores { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:YYY-MM-dd}")]
    public DateTime? FechaIn { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:YYY-MM-dd}")]
    public DateTime? FechaFin { get; set; }
}
