using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CTiponomina
{
    [Required(ErrorMessage = "El campo Clave Tipo de Nomina es requerido")]
    public string CTipoNomina1 { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El campo ID es requerido")]
    public int Id { get; set; }
}
