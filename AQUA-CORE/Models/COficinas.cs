using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class COficinas
    {
        [Key]

        [Required(ErrorMessage = "El campo id_oficina es requerido")]
        public int id_oficina { get; set; }

        [Display(Name = "Descripción")]

        [Required(ErrorMessage = "El campo Oficina es requerido")]
        public string Oficina { get; set; }

        

    }
}
