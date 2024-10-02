using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models.Compras
{
    public class motivocancelaciones
    {
        [Key]

        [Required(ErrorMessage = "El campo IDMovimiento es requerido")]
        public int IDMovimiento { get; set; }

       

        [Required(ErrorMessage = "El campo Fecha es requerido")]
        public DateTime Fecha { get; set; }



        [Display(Name = "ID Concepto")]
        [Required(ErrorMessage = "El campo ID Concepto es requerido")]
        public int IDConcepto { get; set; }



        [Required(ErrorMessage = "El campo Accion es requerido")]
        public string Accion { get; set; }



        [Display(Name = "Cantidad")]
        [Required(ErrorMessage = "El campo cantidad es requerido")]
        public decimal cantidad { get; set; }



        [Required(ErrorMessage = "El campo Documento es requerido")]
        public string Documento { get; set; }




        [Required(ErrorMessage = "El campo NoDocumento es requerido")]
        public int NoDocumento { get; set; }



        [Required(ErrorMessage = "El campo Lote es requerido")]
        public string Lote { get; set; }



        [Required(ErrorMessage = "El campo ID Almacen es requerido")]
        public int IDAlmacen { get; set; }


        [Display(Name = "Tipo Operacion")]
        [Required(ErrorMessage = "El campo TipoOperacion es requerido")]
        public string TipoOperacion { get; set; }



        [Display(Name = "Acumulado")]
        [Required(ErrorMessage = "El campo acumulado es requerido")]
        public decimal acumulado { get; set; }



        [Display(Name = "Observacion")]
        [Required(ErrorMessage = "El campo observacion es requerido")]
        public string observacion { get; set; }



        [Required(ErrorMessage = "El campo Usuario es requerido")]
        public string Usuario { get; set; }
    }
}
