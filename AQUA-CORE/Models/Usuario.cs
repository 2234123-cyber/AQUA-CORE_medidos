using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class Usuario
{
    public int Idusuario { get; set; }

    [Display(Name = "necesitas una cuenta")]
    public int Cuenta { get; set; }

    [Display(Name = "Coloca un nombre")]
    public string? Nombre { get; set; }

    [Display(Name = "selecciona un pais")]
    public string CPais { get; set; } = null!;

    [Display(Name = "selecciona un estado")]
    public string CEstado { get; set; } = null!;

    public int Idmunicipio { get; set; }

    public int IDComunidad { get; set; }

    [Display(Name = "necesitas un codigo postal")]
    public string? Cp { get; set; }

    public int IdColonia { get; set; }

    public int Idvia { get; set; }

    public string IdCalle { get; set; } = null!;

    public string? Numext { get; set; }

    public string? Numint { get; set; }

    public string? Referencias { get; set; }

    public string? Telefono { get; set; }

    public string? Telefono2 { get; set; }

    [Display(Name = "necesitas un email")]
    public string? Email { get; set; }

    [Display(Name = "ingresa una contraseña")]
    public string Password { get; set; } = null!;

    public string? Pregsect { get; set; }

    public string? Ressect { get; set; }

    [Display(Name = "necesitas una Id de usuario")]
    public int Iduser { get; set; }

    [Display(Name = "requiere una clave de usuario")]
    public string ClaveTipoUsuario { get; set; } = null!;

    public int? Numlec { get; set; }
}
