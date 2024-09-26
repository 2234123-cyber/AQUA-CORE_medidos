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
        public string Usuario { get; set; }



        [Display(Name = "Concepto")]
        [Required(ErrorMessage = "El campo ID Concepto es requerido")]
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

        
        public int idcarrito { get; set; }

       
        public string concepto { get; set; }

        public string usuario { get; set; }
        public string unidad { get; set; }
        
        public decimal cantidad { get; set; }

        public decimal importe { get; set; }

        public decimal precio { get; set; }


        
        public string nota { get; set; }



        public int idproveedor { get; set; }
    }


    public class CarritoRequi
    {

        [Key]

        
        public int IDCarrito { get; set; }

        public int IDRequisicion { get; set; }


        public string UserID { get; set; }



        
        public int IDConcepto { get; set; }


        
        public decimal Cantidad { get; set; }

        public decimal Costo { get; set; }


       
        public string Nota { get; set; }


        [Display(Name = "ID Moneda")]
        [Required(ErrorMessage = "El campo ID Moneda es requerido")]
        public int IDMoneda { get; set; }



        [Display(Name = "ID Proveedor")]
        [Required(ErrorMessage = "El campo ID Proveedor es requerido")]
        public int IDProveedor { get; set; }
    }

    public class VCarritoRequi
    {


        public int idcarrito { get; set; }


        public string concepto { get; set; }

        public string usuario { get; set; }
        public string rubro { get; set; }

        public decimal cantidad { get; set; }

        public decimal importe { get; set; }

        public decimal precio { get; set; }



        public string nota { get; set; }



        public int idproveedor { get; set; }
    }
}
