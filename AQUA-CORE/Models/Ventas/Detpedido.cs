using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class Detpedido
    {


        [Key]

        [Required(ErrorMessage = "El campo ID Det Pedido es requerido")]
        public int IDDetPedidos { get; set; }



        [Display(Name = "Pedido")]
        [Required(ErrorMessage = "El campo ID Pedido es requerido")]
        public int IDPedidos { get; set; }



        
        public int IDConcepto{ get; set; }



        [Display(Name = "Cantidad ")]
        [Required(ErrorMessage = "El campo Cantidad es requerido")]
        public decimal Cantidad { get; set; }



        [Display(Name = "Costo")]
        [Required(ErrorMessage = "El campo Costo es requerido")]
        public decimal Costo { get; set; }


        [Display(Name = "Descuento ")]
        [Required(ErrorMessage = "El campo Descuento es requerido")]
        public decimal Descuento { get; set; }



        [Required(ErrorMessage = "El campo Importe es requerido")]
        public decimal Importe { get; set; }



        [Required(ErrorMessage = "El campo IVA es requerido")]
        public bool IVA { get; set; }



        [Display(Name = "Importe IVA")]
        [Required(ErrorMessage = "El campo Importe IVA es requerido")]
        public decimal ImporteIVA { get; set; }




        [Display(Name = "Importe Total")]
        [Required(ErrorMessage = "El campo ImporteTotal es requerido")]
        public decimal ImporteTotal { get; set; }



        [Display(Name = "Nota")]
        [Required(ErrorMessage = "El campo Nota es requerido")]
        public string Nota { get; set; }



        [Display(Name = "ID Almacen ")]
      
        public int IDAlmacen { get; set; }



        [Required(ErrorMessage = "El campo Suministro es requerido")]
        public decimal Suministro { get; set; }



        [Required(ErrorMessage = "El campo Status es requerido")]
        public string Status { get; set; }



     
       

       
    }

    public class VDetpedido
    {


        [Key]

       
        public int IDDetPedidos { get; set; }

        public int IDPedidos { get; set; }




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



        
        public string Almacen { get; set; }



      
        public decimal Suministro { get; set; }



       
        public string Status { get; set; }

        

    }
}
