using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? EmailId { get; set; }

    public string? Estado { get; set; }

    public string Oficina { get; set; } = null!;

    public ulong Status { get; set; }
}
