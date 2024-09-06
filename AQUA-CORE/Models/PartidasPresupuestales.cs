using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class PartidasPresupuestales
    {
        [Key]

        [Required(ErrorMessage = "El campo id es requerido")]
        public int id { get; set; }


        [Display(Name = "Clave Partida")]

        [Required(ErrorMessage = "El campo ClavePartida es requerido")]
        public string ClavePartida { get; set; }


        [Required(ErrorMessage = "El campo Descripcion es requerido")]
        public string Descripcion { get; set; }


        [Required(ErrorMessage = "El campo Monto es requerido")]
        public decimal Monto { get; set; }


        [Required(ErrorMessage = "El campo Periodo es requerido")]
        public int Periodo { get; set; }

    }
}
