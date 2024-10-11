using System.ComponentModel.DataAnnotations;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.Compras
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
}
