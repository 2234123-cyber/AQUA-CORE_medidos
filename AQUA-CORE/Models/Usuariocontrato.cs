using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Usuariocontrato
{
    public int Clave { get; set; }

    public int Idusuario { get; set; }

    public int Cuenta { get; set; }

    public string? CuentaAnterior { get; set; }

    public int Estado { get; set; }

    public int? IdcodGir { get; set; }

    public int Estadopredio { get; set; }

    public string? Solicitadopor { get; set; }

    public string? Parentesco { get; set; }

    public string? Seiden { get; set; }

    public string Caracter { get; set; } = null!;

    public DateOnly? Fechaalta { get; set; }

    public DateOnly? Fechainst { get; set; }

    public string? IdTipoUsuario { get; set; }

    public string? Tarifa { get; set; }

    public string? IdFormaServicio { get; set; }

    public string Sector { get; set; } = null!;

    public string Region { get; set; } = null!;

    public string Ruta { get; set; } = null!;

    public int Manzana { get; set; }

    public int Lote { get; set; }

    public string Ubicacion { get; set; } = null!;

    public decimal Capcisterna { get; set; }

    public decimal Captinaco { get; set; }

    public decimal Capalberca { get; set; }

    public sbyte Alcantarillado { get; set; }

    public sbyte Saneamiento { get; set; }

    public sbyte Mostrar { get; set; }

    public sbyte CargoContrato { get; set; }

    public sbyte GestCob { get; set; }

    public sbyte RegGis { get; set; }

    public int? CtoAgua { get; set; }

    public int? CtoDrenaje { get; set; }

    public DateOnly? Fechacontratorden { get; set; }

    public decimal? GastoCob { get; set; }

    public int? ProAnual { get; set; }

    public int IdCuotaValvulista { get; set; }

    public int NoPersonasCasa { get; set; }

    public int Iduser { get; set; }
}
