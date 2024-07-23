using iText.Forms.Form.Element;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models
{

    public class CRubros
    {
        [Key]
        public string id_Rubros { get; set; }

        public string Descripcion { get; set; }

        public bool Sistema { get; set; }



    }
}
