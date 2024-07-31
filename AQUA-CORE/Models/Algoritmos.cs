using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class Algoritmos
    {
        [Key]

        [Required(ErrorMessage = "El campo Clave es requerido")]
        public int clave { get; set; }

        [Display(Name = "Descripción")]

        [Required(ErrorMessage = "El campo Descripción es requerido")]
        public string Descrip { get; set; }

        [Required(ErrorMessage = "El campo Acción es requerido")]
        public string Accion {  get; set; }
        [Display(Name = "Número de Meses")]

        [Required(ErrorMessage = "El campo Número de Meses es requerido")]
        public int nodemeses { get; set; }
        [Display(Name = "Cambiar Estado")]

        [Required(ErrorMessage = "El campo Cambiar Estado es requerido")]
        public int cambiarestadoa { get; set; }

    }
}
