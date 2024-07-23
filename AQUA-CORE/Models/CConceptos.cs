using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models
{
    public class CConceptos
    {
        [Key]
        public int Id_Concepto { get; set; }
        
        public string Descripcion { get; set; }

        public double Monto_Inicial { get; set; }


        public string Rubro { get; set; }
        //public CRubros Rubro { get; set; } //Navegacion


        public byte Sistema { get; set; }



        // Clave foránea a CTipoConcepto
        public string Tipo_Concepto { get; set; }
        //public CTipoConcepto Tipo_Concepto { get; set; } //Navegacion


        public byte AplicaIVA { get; set; }

        public string cta_cont { get; set; }

        public double vsm { get; set; }

        public byte obsoleto { get; set; }
        
        public string unidadsat { get; set; }
        
        public string clavesat { get; set; }

        public double porcentaje { get; set; }


    }


    public class vista_conceptos
    {
        
        public int Id_Concepto { get; set; }

        public string Descripcion_concepto { get; set; }

        public double Monto_Inicial { get; set; }


        public string Descripcion_rubro { get; set; }
     

        public byte Sistema { get; set; }



        public string descripicion_TC { get; set; }
     


        public byte AplicaIVA { get; set; }

        public string cta_cont { get; set; }

        public double vsm { get; set; }

        public byte obsoleto { get; set; }

        public string unidadsat { get; set; }

        public string clavesat { get; set; }

        public double porcentaje { get; set; }

      

    }
}
