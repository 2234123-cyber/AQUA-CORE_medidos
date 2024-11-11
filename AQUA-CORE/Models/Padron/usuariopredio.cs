using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class usuariopredio
{
    public int IDUsuMed { get; set; }

    public int IDUsuario { get; set; }

    public string clave_predial { get; set; }

    public string Cedula_Catastral { get; set; }

    public string escritura { get; set; }

    public int escrituraNo { get; set; }

    public string PredioaNombreDe { get; set; }

    public int id_EstadoPredio { get; set; }

    public string IDUser { get; set; }
}

public class vusuariopredio
{
    public int IDUsuMed { get; set; }

    public int IDUsuario { get; set; }

    public string clave_predial { get; set; }

    public string Cedula_Catastral { get; set; }

    public string escritura { get; set; }

    public int escrituraNo { get; set; }

    public string PredioaNombreDe { get; set; }

    public int id_EstadoPredio { get; set; }
    
    public string Descripcion { get; set; }

    public string IDUser { get; set; }





}






