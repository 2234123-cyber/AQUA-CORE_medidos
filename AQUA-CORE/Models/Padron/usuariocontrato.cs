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

    public string? estado { get; set; }

    public string? IDCodGir { get; set; }

    public int estadopredio { get; set; }

    public string? solicitadopor { get; set; }

    public int parentesco { get; set; }

    public int seiden { get; set; }

    public int Caracter { get; set; }

    public string? fechaalta { get; set; }

    public int fechainst { get; set; }

    public int ID_TIPO_USUARIO { get; set; }

    public int tarifa { get; set; }

    public int id_Forma_servicio { get; set; }

    public string? sector { get; set; }

    public int Region { get; set; }

    public int ruta { get; set; }

    public int manzana { get; set; }

    public int lote { get; set; }

    public int Ubicacion { get; set; }

    public string? capcisterna { get; set; }

    public int captinaco { get; set; }

    public int capalberca { get; set; }

    public string? Saneamiento { get; set; }

    public int Mostrar { get; set; }

    public int cargoContrato { get; set; }

    public int GestCob { get; set; }

    public int RegGis { get; set; }

    public int cto_agua { get; set; }

    public string? cto_drenaje { get; set; }

    public int fechacontratorden { get; set; }

    public int gasto_cob { get; set; }

    public int pro_anual { get; set; }

    public int idCuotaValvulista { get; set; }

    public string? noPersonasCasa { get; set; }

    public int IDUser { get; set; }
}






