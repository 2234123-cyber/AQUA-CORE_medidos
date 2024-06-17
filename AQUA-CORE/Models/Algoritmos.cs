using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class Algoritmos
    {
        [Key]
        public int clave { get; set; }

        public string Descripcion { get; set; }
        
        public string Accion {  get; set; }

        public int NodeMeses { get; set; }

        public int CambiarEstado { get; set; }

    }
}
