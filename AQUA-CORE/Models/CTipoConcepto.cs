using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models
{
    //[Table("c_tipoconcepto")]
    public class CTipoConcepto
    {
        [Key]
        public string idc_tipoconcepto { get; set; }

        [Display(Name = "Descripción")]
        public string descripicion { get; set; }

        // Navegación inversa a CConceptos
        //public ICollection<CConceptos> Conceptos { get; set; }

    }
}
