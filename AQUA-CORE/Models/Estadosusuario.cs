using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Estadosusuario
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Description { get; set; }

    //public virtual ICollection<Usuariossistema> Usuariossistemas { get; set; } = new List<Usuariossistema>();
}
