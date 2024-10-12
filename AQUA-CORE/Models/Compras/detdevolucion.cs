using System.ComponentModel.DataAnnotations;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class detdevolucion
    {
        [Key]
        [Required(ErrorMessage = "El campo ID Detalle Devolucion es requerido")]
        [Display(Name = "ID Detalle Devolucion")]
        public int IDDetDevolucion { get; set; }

        [Required(ErrorMessage = "El campo ID Devolución es requerido")]
        [Display(Name = "ID Devolución")]
        public int IDDevolucion { get; set; }

        [Required(ErrorMessage = "El campo ID Recepcion es requerido")]
        [Display(Name = "ID Recepcion")]
        public int IDRecepcion { get; set; }

        [Required(ErrorMessage = "El campo ID Det Recepcion es requerido")]
        [Display(Name = "ID Detalles Recepcion")]
        public int IDDetRecepcion { get; set; }


        [Required(ErrorMessage = "El campo ID Concepto es requerido")]
        [Display(Name = "ID Concepto")]
        public int IDConcepto { get; set; }


        [Required(ErrorMessage = "El campo Cantidad es requerido")]
        public decimal Cantidad { get; set; }


        [Required(ErrorMessage = "El campo Costo es requerido")]
        public decimal Costo { get; set; }



        [Required(ErrorMessage = "El campo Importe es requerido")]
        public decimal Importe { get; set; }



        [Required(ErrorMessage = "El campo Importe IVA es requerido")]
        [Display(Name = "Importe IVA")]
        public decimal ImporteIva { get; set; }


        [Required(ErrorMessage = "El campo Importe Total es requerido")]
        [Display(Name = "Importe Total")]
        public decimal ImporteTotal { get; set; }


        public string Nota { get; set; }


        [Required(ErrorMessage = "El campo ID Almacén es requerido")]
        [Display(Name = "ID Almacén")]
        public int IDAlmacen { get; set; }


        public string Lote { get; set; }


        [Required(ErrorMessage = "El campo Status es requerido")]
        public string Status { get; set; }


       
    }



    public class vdetdevolucion
    {


        [Key]


        public int iddetdevolucion { get; set; }

        public int iddevolucion { get; set; }




        public string Concepto { get; set; }




        public decimal cantidad { get; set; }



        public decimal costo { get; set; }

    



        public decimal importe { get; set; }






        public decimal importeiva { get; set; }





        public decimal importetotal { get; set; }




        public string nota { get; set; }




        public string almacen { get; set; }




        public string lote { get; set; }



        public string status { get; set; }

      

    }

}
