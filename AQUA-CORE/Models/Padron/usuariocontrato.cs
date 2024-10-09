using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class usuariocontrato
{
    public int Clave { get; set; }
   
    public int IDUsuario { get; set; }

    public string? CUENTA { get; set; }

    public string? cuentaAnterior { get; set; }  
    
    public string? ContratoAgua { get; set; }

    public string? estado { get; set; }

    public int IDEstadopredio { get; set; }

    public string? IDTipousuario { get; set; }

    public int IDFormaServicio { get; set; }

    public int solicitadopor { get; set; }

    public int parentesco { get; set; }

    public string? seiden { get; set; }

    public int Caracter { get; set; }

    public int fechaalta { get; set; }

    public int fechainst { get; set; }

    public int sector { get; set; }

    public string? capcisterna { get; set; }

    public int captinaco { get; set; }

    public int capalberca { get; set; }

    public int alcantarillado { get; set; }

    public int Saneamiento { get; set; }

    public int Mostrar { get; set; }

    public string? cargoContrato { get; set; }

    public int GestCob { get; set; }

    public int RegGis { get; set; }

    public int fechacontratorden { get; set; }

    public string? gasto_cob { get; set; }

    public int Nopersonas { get; set; }

    public int IDUser { get; set; }

    public int pro_anual { get; set; }

}






