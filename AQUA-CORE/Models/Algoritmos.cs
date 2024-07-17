using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class Algoritmos
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo Clave es requerido")]
        public int clave { get; set; }

        [Required(ErrorMessage = "El campo Descripción es requerido")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El campo Acción es requerido")]
        public string Accion {  get; set; }

        [Required(ErrorMessage = "El campo Número de Meses es requerido")]
        public int NodeMeses { get; set; }

        [Required(ErrorMessage = "El campo Cambiar Estado es requerido")]
        public int CambiarEstado { get; set; }

    }
}
