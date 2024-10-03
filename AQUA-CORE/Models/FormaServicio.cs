using System;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class FormaServicio
    {
        public int IDFormaservicio { get; set; }

        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        public string? Descripcion { get; set; }
    }
}
