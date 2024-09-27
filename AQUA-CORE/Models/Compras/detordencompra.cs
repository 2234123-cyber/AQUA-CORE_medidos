using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class detordencompra
    {
        [Key]

        [Required(ErrorMessage = "El campo ID Det Orden Compra es requerido")]
        public int IDDetOrdenCompra { get; set; }


        [Display(Name = "ID Orden Compra")]
        [Required(ErrorMessage = "El campo ID OrdenCompra es requerido")]
        public int IDOrdenCompra { get; set; }


        [Required(ErrorMessage = "El campo ID Concepto es requerido")]
        public int IDConcepto {  get; set; }


        [Display(Name = "Número de Meses")]
        [Required(ErrorMessage = "El campo Cantidad es requerido")]
        public decimal Cantidad { get; set; }


    
        [Required(ErrorMessage = "El campo Costo es requerido")]
        public decimal Costo { get; set; }



        [Required(ErrorMessage = "El campo Cantidad Pedida es requerido")]
        public decimal CantidadPedida { get; set; }



        [Required(ErrorMessage = "El campo Descuento es requerido")]
        public decimal Descuento { get; set; }



        [Required(ErrorMessage = "El campo Importe es requerido")]
        public decimal Importe { get; set; }




        [Required(ErrorMessage = "El campo IVA es requerido")]
        public bool IVA { get; set; }



        [Display(Name = "Importe IVA")]
        [Required(ErrorMessage = "El campo Importe Iva es requerido")]
        public decimal ImporteIva { get; set; }


        [Required(ErrorMessage = "El campo Importe Total es requerido")]
        public decimal ImporteTotal { get; set; }


        [Required(ErrorMessage = "El campo Nota es requerido")]
        public string Nota { get; set; }


        [Required(ErrorMessage = "El campo Suministro es requerido")]
        public decimal Suministro { get; set; }


        [Required(ErrorMessage = "El campo Status es requerido")]
        public string Status { get; set; }


        [Required(ErrorMessage = "El campo ID Det Externa es requerido")]
        public int IDDetExterna { get; set; }
        public int IDAlmacen { get; set; }

    }

    public class vdetordencompra
    {


        [Key]


        public int IDDetOrdencompra { get; set; }

        public int IDOrdencompra { get; set; }


        public string Concepto { get; set; }



        public decimal Cantidad { get; set; }


        public decimal Costo { get; set; }

        public decimal CantidadPedida { get; set; }


        public decimal Descuento { get; set; }


        public decimal Importe { get; set; }


        public bool IVA { get; set; }


        public decimal ImporteIVA { get; set; }


        public decimal ImporteTotal { get; set; }


        public string Nota { get; set; }


        public decimal Suministro { get; set; }


        public string Status { get; set; }

        public int IDDetExterna { get; set; }


    }

    public class elementosoc
    {
        [Key]

        
        public int id { get; set; }
        public int iddetrequisicion { get; set; }
        public int ididrequisicion { get; set; }
        public int iddetordencompra { get; set; }
        public int idordencompra { get; set; }
    }
    }
