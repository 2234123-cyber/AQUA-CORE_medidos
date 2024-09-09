using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models.Compras
{
    public class CarritoC
    {

        [Key]

        [Required(ErrorMessage = "El campo ID Carrito es requerido")]
        public int IDCarrito { get; set; }


        [Required(ErrorMessage = "El campo Usuario es requerido")]
        public int Usuario { get; set; }



        [Display(Name = "ID Rubro")]
        [Required(ErrorMessage = "El campo ID Rubro es requerido")]
        public int IDConcepto { get; set; }


        [Required(ErrorMessage = "El campo Cantidad es requerido")]
        public decimal Cantidad { get; set; }


        [Required(ErrorMessage = "El campo Precio es requerido")]
        public decimal Precio { get; set; }


        [Required(ErrorMessage = "El campo Nota es requerido")]
        public string Nota { get; set; }


        [Display(Name = "ID Moneda")]
        [Required(ErrorMessage = "El campo ID Moneda es requerido")]
        public int IDMoneda { get; set; }



        [Display(Name = "ID Proveedor")]
        [Required(ErrorMessage = "El campo ID Proveedor es requerido")]
        public int IDProveedor { get; set; }
    }
    public class VCarritoC
    {

        
        public int IDCarrito { get; set; }


        public int Usuario { get; set; }



       
        public string Concepto { get; set; }


        
        public decimal Cantidad { get; set; }


        
        public decimal Precio { get; set; }


        
        public string Nota { get; set; }


        public string Rubro { get; set; }







        public int IDProveedor { get; set; }
    }
}
