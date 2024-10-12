using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models.Compras
{
    public class motivocancelaciones
    {
        [Key]

        [Required(ErrorMessage = "El campo IDMovimiento es requerido")]
        public int idmotivo { get; set; }

       

       
        [Display(Name = "ID Concepto")]
        [Required(ErrorMessage = "El campo ID Concepto es requerido")]
        public int iddocumento { get; set; }



        [Required(ErrorMessage = "El campo Accion es requerido")]
        public string documento { get; set; }





        [Required(ErrorMessage = "El campo Documento es requerido")]
        public string motivo { get; set; }
 


        [Display(Name = "Usuario")]
        [Required(ErrorMessage = "El campo usuario es requerido")]
        public string usuario { get; set; }


        [Display(Name = "Fecha")]
        [Required(ErrorMessage = "El campo Fecha es requerido")]
        public DateTime fecha { get; set; }

    }
}
