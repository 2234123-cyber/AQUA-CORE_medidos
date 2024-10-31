using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class Usuarios
{
    public int IDUsuario { get; set; }

    [Display(Name = "necesitas una cuenta")]
    public int cuenta { get; set; }

    [Display(Name = "Coloca un nombre")]
    public string? NOMBRE { get; set; }

    [Display(Name = "Calle")]
    public int IDCalle { get; set; } 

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

    [Display(Name = "Giro")]
    public int IDGiro { get; set; }

    [Display(Name = "Tarifa")]
    public int IDTarifa { get; set; }

    [Display(Name = "CP")]
    public string? Cp { get; set; }



    [Display(Name = "Num Exterior")]

    public string? Numext { get; set; }

    [Display(Name = "Num Interior")]
    public string? Numint { get; set; }

    public string? referencias { get; set; }

    public string? Telefono { get; set; }

    public string? Telefono2 { get; set; }

    [Display(Name = "Mail")]
    public string? email { get; set; }

    [Display(Name = "Contraseña")]
    public string password { get; set; } = null!;
    [Display(Name = "Pregunta Secreta")]
    public string? pregsect { get; set; }

    public string? ressect { get; set; }

   
    public int IDUser { get; set; }
   
    public int? numlec { get; set; }

    public int? IDRegion { get; set; }

    public int? IDRuta { get; set; }

    public int? Manzana { get; set; }

    public int? Lote { get; set; }

    public int? Ubicacion { get; set; }

    public int? IDMatcalle { get; set; }

    public int? IDMatbanqueta { get; set; }

    public int? Mattoma { get; set; }

    public int? altoconsumidor { get; set; }
}
