using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CConfigautotransporte
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int IdconfAutoT { get; set; }

    [Required(ErrorMessage = "El campo Clave es requerido")]
    public string ClaveNom { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;

    [Required(ErrorMessage = "El campo Número de ejes es requerido")]
    public string NoEjes { get; set; } = null!;

    [Required(ErrorMessage = "El campo Número de LLantas es requerido")]
    public string NoLlantas { get; set; } = null!;

    [Required(ErrorMessage = "El campo Fecha de Inicio es requerido")]
    public DateTime FechaIn { get; set; }

    [Required(ErrorMessage = "El campo Fecha de Finalización es requerido")]
    public DateTime FechaFin { get; set; }
}
