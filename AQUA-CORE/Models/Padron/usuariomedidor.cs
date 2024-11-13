using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class usuariomedidor
{
    public int IDUsuMed { get; set; }

    public int IDUsuario { get; set; }

   
    public string nodemedidor { get; set; }

    public int idmarca { get; set; }

 

    public int id_Diametro { get; set; }

    public string EstadoMedidor { get; set; }

   
    public int ubmedidor { get; set; }


    public string IDUser { get; set; }

}




