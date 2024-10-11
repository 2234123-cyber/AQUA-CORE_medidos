using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class usuarioaudiencia
{
    public int IDUsuaudenicia { get; set; }

    public int IDUsuario { get; set; }

    public string? IDCalle { get; set; }

    public int IDMunicipio { get; set; }

    public string? numext { get; set; }

    public string? numint { get; set; }

    public string? IDColonia { get; set; }

    public int IDEstado { get; set; }

    public int IDPais { get; set; } 

   public string? CP { get; set; }

   public string? Telefono { get; set; }

   public int IDRegion { get; set; }

   public int IDRuta { get; set; }

   public int Mza { get; set; }

   public string? lote { get; set; }







}