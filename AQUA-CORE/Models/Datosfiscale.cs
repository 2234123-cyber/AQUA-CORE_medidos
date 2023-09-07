using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Datosfiscale
{
    public int Iddatosfiscales { get; set; }

    public int Idusuario { get; set; }

    public int Cuenta { get; set; }

    public string Rfc { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public int ClaveRegimenFiscal { get; set; }

    public string ClaveFormaPago { get; set; } = null!;

    public string Cp { get; set; } = null!;

    public string Maildeenvio { get; set; } = null!;

    public string ClaveTipoUsuario { get; set; } = null!;
}
