using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models
{
    public class CRoles
    {
        [Key]
        public int id { get; set; }

        [Required(ErrorMessage = "El campo Nombre es requerido")]
        public string nombre { get; set; }

        [Required(ErrorMessage = "El campo Descripción es requerido")]
        public string descripcion { get; set; }
    }
}
