using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Userrole
{
    public int UserRolesId { get; set; }

    public int RoleId { get; set; }

    public int UserId { get; set; }
}
