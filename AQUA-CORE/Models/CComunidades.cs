using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class CComunidades
    {
        [Key]
        public int id_comunidad { get; set; }
        [Key]
        public int id_municipio { get; set; }

        [Display(Name ="Comunidad")]
        public string comunidad { get; set; }

  


    }

    public class VComunidades
    {
        [Key]
        public int id_comunidad { get; set; }

        public string Comunidad { get; set; }

        public string Municipio { get; set; }

    }

}
