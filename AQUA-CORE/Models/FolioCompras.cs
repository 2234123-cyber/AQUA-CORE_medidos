using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class FolioCompras
    {
        [Key]

        [Required(ErrorMessage = "El campo ID es requerido")]
        public int ID { get; set; }

        [Display(Name = "Descripción")]

        [Required(ErrorMessage = "El campo Folio es requerido")]
        public string Folio { get; set; }


    }
}
