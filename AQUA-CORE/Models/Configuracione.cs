using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Configuracione
{
    public int Id { get; set; }

    public string? NombreOrganismo { get; set; }

    public string? Calle { get; set; }

    public string? Colonia { get; set; }

    public string? Municipio { get; set; }

    public string? Estado { get; set; }

    public string? Director { get; set; }

    public string? RecibeElCorte { get; set; }

    public string? FirmaElContrato { get; set; }

    public int? RegimenFiscal { get; set; }

    public string? Cp { get; set; }

    public string? Rfc { get; set; }

    public string? UsuarioMulti { get; set; }

    public string? PassMulti { get; set; }

    public ulong? CatalogoDeCalles { get; set; }
}
