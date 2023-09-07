using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models;

public partial class Acceso
{
    public int Id { get; set; }

    public string? Username { get; set; }

    public string? Opcionmenu { get; set; }

    public ulong? Acceso1 { get; set; }
}
