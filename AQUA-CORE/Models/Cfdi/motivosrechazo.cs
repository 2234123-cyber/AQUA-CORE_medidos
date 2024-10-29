using AQUA_CORE.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AQUA_CORE.Models.caja
{
    public class motivosrechazo
    {
        [Key]
        public int IDMotivo { get; set; }
        public int IDFactura { get; set; }
        public string MotivoRechazo { get; set; }
        public DateTime FechaRechazo { get; set; }
    }
   
}
