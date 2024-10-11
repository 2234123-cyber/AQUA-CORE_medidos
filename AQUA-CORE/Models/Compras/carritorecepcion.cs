using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models.Compras
{
    public class carritorecepcion
    {
        [Key]

        [Required(ErrorMessage = "El campo ID Carrito es requerido")]
        public int IDCarrito { get; set; }


        [Display(Name = "ID Orden Compra")]
        [Required(ErrorMessage = "El campo ID Orden Compra es requerido")]
        public int IDOrdenC { get; set; }


        [Display(Name = "ID Concepto")]
        [Required(ErrorMessage = "El campo ID Concepto es requerido")]
        public int IDConcepto { get; set; }



        [Required(ErrorMessage = "El campo Cantidad es requerido")]
        public decimal Cantidad { get; set; }



        [Required(ErrorMessage = "El campo Costo es requerido")]
        public decimal Costo { get; set; }



        [Required(ErrorMessage = "El campo Importe es requerido")]
        public decimal Importe { get; set; }



        [Required(ErrorMessage = "El campo Nota es requerido")]
        public string Nota { get; set; }



        [Required(ErrorMessage = "El campo Usuario es requerido")]
        public string Usuario { get; set; }



        [Required(ErrorMessage = "El campo IDDetExterna es requerido")]
        public int IDDetExterna { get; set; }
    }


    public class vcarritorecepcion
    {
        [Key]

        [Required(ErrorMessage = "El campo ID Carrito es requerido")]
        public int idcarrito { get; set; }


        [Display(Name = "ID Orden Compra")]
        [Required(ErrorMessage = "El campo ID Orden Compra es requerido")]
        public int idordenc { get; set; }


        [Display(Name = "ID Concepto")]
        [Required(ErrorMessage = "El campo ID Concepto es requerido")]
        public string concepto { get; set; }



        [Required(ErrorMessage = "El campo Cantidad es requerido")]
        public decimal cantidad { get; set; }



        [Required(ErrorMessage = "El campo Costo es requerido")]
        public decimal costo { get; set; }



        [Required(ErrorMessage = "El campo Importe es requerido")]
        public decimal importe { get; set; }



        [Required(ErrorMessage = "El campo Nota es requerido")]
        public string nota { get; set; }



        [Required(ErrorMessage = "El campo Usuario es requerido")]
        public string usuario { get; set; }


    }
}
