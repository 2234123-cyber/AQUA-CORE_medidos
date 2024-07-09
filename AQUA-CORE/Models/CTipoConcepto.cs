using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class CTipoConcepto
    {
        [Key]
        public string idc_tipoconcepto { get; set; }
       
        public string descripicion { get; set; }

        
    }
}
