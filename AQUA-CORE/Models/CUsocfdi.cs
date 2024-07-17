using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CUsocfdi
{
    [Required(ErrorMessage = "El campo ID de Uso CFDI es requerido")]
    public int IdusoCfdi { get; set; }

    [Required(ErrorMessage = "El campo Clave CFDI es requerido")]
    public string ClaveCfdi { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;
}
