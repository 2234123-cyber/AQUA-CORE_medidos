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

    [Display(Name = "Calle")]
    public int IdCalle { get; set; } 

    [Display(Name = "Colonia")]

    public int IDColonia { get; set; }

    [Display(Name = "Comunidad")]
    public int IDComunidad { get; set; }
    [Display(Name = "Municipio")]
    public int IDMunicipio { get; set; }


    [Display(Name = "Estado")]

    public int IDEstado { get; set; } 


    [Display(Name = "Pais")]
    public int IDPais { get; set; } 



    [Display(Name = "CP")]
    public string? Cp { get; set; }



    [Display(Name = "Num Exterior")]

    public string? Numext { get; set; }

    [Display(Name = "Num Interior")]
    public string? Numint { get; set; }

    public string? Referencias { get; set; }

    public string? Telefono { get; set; }

    public string? Telefono2 { get; set; }

    [Display(Name = "Mail")]
    public string? Email { get; set; }

    [Display(Name = "Contraseña")]
    public string Password { get; set; } = null!;
    [Display(Name = "Pregunta Secreta")]
    public string? Pregsect { get; set; }

    public string? Ressect { get; set; }

    
    public int Iduser { get; set; }

    
    public string ClaveTipoUsuario { get; set; } = null!;

    public int? Numlec { get; set; }
}
