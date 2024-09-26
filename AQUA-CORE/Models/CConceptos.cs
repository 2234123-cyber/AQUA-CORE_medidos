using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models
{
    public class CConceptos
    {
        [Key]
        public int Id_Concepto { get; set; }
        [Required(ErrorMessage = "El campo Descripción es requerido")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El campo Monto Inicial es requerido")]

        [Display(Name = "Monto Inicial")]
        public double Monto_Inicial { get; set; }

        [Required(ErrorMessage = "El campo Rubro es requerido")]
        [Display(Name = "Rubro")]
        public int IDRubro { get; set; }

        [Required(ErrorMessage = "El campo Sistema es requerido")]
        public bool Sistema { get; set; }


        


        [Required(ErrorMessage = "El campo Aplica IVA es requerido")]
        [Display(Name = "Aplica IVA")]
        public bool AplicaIVA { get; set; }


        [Required(ErrorMessage = "El campo Cuenta Contable es requerido")]
        [Display(Name = "Cuenta Contable")]
        public string cta_cont { get; set; }

        [Required(ErrorMessage = "El campo VSM es requerido")]

        [Display(Name = "Valor de la UMA")]
        public double vsm { get; set; }

        [Required(ErrorMessage = "El campo Obsoleto es requerido")]
        public bool obsoleto { get; set; }

        [Required(ErrorMessage = "El campo Unidad SAT es requerido")]
        [Display(Name = "Unidad SAT")]
        public int IDUnidadSat { get; set; }


        [Required(ErrorMessage = "El campo Clave SAT es requerido")]
        [Display(Name = "Clave SAT")]
        public int IDProdSat { get; set; }
        public bool Compra { get; set; }
        public bool Venta { get; set; }
        public bool CtrlInventario { get; set; }


        public double porcentaje { get; set; }
    }



    public class vista_conceptos
    {
        
        public int Id_Concepto { get; set; }

        public string Descripcion_concepto { get; set; }

        public double Monto_Inicial { get; set; }

        public string Descripcion_rubro { get; set; }    

        public bool Sistema { get; set; }

        public string descripicion_TC { get; set; }
     
        public bool AplicaIVA { get; set; }

        public string cta_cont { get; set; }

        public double vsm { get; set; }

        public bool obsoleto { get; set; }

        public string unidadsat { get; set; }

        public string clavesat { get; set; }

        public double porcentaje { get; set; }
    }

}
