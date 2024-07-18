using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CRegimenfiscal
{
    [Required(ErrorMessage = "El campo Clave Región es requerido")]
    public int IdregimenFiscal { get; set; }

    [Required(ErrorMessage = "El campo Clave de Regimen Fiscal es requerido")]
    public int ClaveRegimenFiscal { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;

    [Required(ErrorMessage = "El campo Aplicación Fisical es requerido")]
    public string AplicaFisica { get; set; } = null!;

    [Required(ErrorMessage = "El campo Aplicación Moral es requerido")]
    public string AplicaMoral { get; set; } = null!;
}
