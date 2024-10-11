using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Role
{
    public int RolId { get; set; }

    public string RolName { get; set; } = null!;

    public string Description { get; set; } = null!;

    //public virtual ICollection<Usuariossistema> Usuariossistemas { get; set; } = new List<Usuariossistema>();

}
