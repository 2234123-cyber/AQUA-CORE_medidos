using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class CComunidades
    {
        [Key]
        public string id_comunidad { get; set; }
        [Key]
        public int id_municipio { get; set; }

        public string comunidad { get; set; }

        public int Num_cuentas { get; set; }

        

    }
}
