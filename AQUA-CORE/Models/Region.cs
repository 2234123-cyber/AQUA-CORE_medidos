using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models
{
    public class Regiones
    {
        [Required(ErrorMessage = "El campo ID Región es requerido")]
        public int idregion { get; set; }

        [Required(ErrorMessage = "El campo clave de region es requerido")]
        [Display(Name = "Clave de Región")]
        public string clave_region { get; set; }

        [Required(ErrorMessage = "El campo Region es requerido")]
        public string Region { get; set; }
    }
}
