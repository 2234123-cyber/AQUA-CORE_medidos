using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CClavetipocarga
{
    public int IdtipoCarga { get; set; }

    public string Clave { get; set; } = null!;

    public string Descripcion { get; set; } = null!;


    public DateTime Fivigencia { get; set; }

 
    public  DateTime Ffvigencia { get; set; }
}
