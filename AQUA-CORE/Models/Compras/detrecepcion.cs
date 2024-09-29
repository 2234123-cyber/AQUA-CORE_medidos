using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models.Compras
{
    public class detrecepcion
    {
        [Key]
        [Required(ErrorMessage = "El campo ID Detalle Recepción es requerido")]
        [Display(Name = "ID Detalle Recepción")]
        public int IDDetRecepcion { get; set; }

        [Required(ErrorMessage = "El campo ID Recepción es requerido")]
        [Display(Name = "ID Recepción")]
        public int IDRecepcion { get; set; }

        [Required(ErrorMessage = "El campo ID Externa es requerido")]
        [Display(Name = "ID Externa")]
        public int IDExterna { get; set; }

        [Required(ErrorMessage = "El campo ID Concepto es requerido")]
        [Display(Name = "ID Concepto")]
        public int IDConcepto { get; set; }

        [Required(ErrorMessage = "El campo Cantidad es requerido")]
        public decimal Cantidad { get; set; }

        [Required(ErrorMessage = "El campo Costo es requerido")]
       
        public decimal Costo { get; set; }

        [Required(ErrorMessage = "El campo Cantidad Pedida es requerido")]
        [Display(Name = "Cantidad Pedida")]
        
        public decimal CantidadPedida { get; set; }

        [Required(ErrorMessage = "El campo Descuento es requerido")]
       
        public decimal Descuento { get; set; }

        [Required(ErrorMessage = "El campo Importe es requerido")]
      
        public decimal Importe { get; set; }

        [Required(ErrorMessage = "El campo IVA es requerido")]
        public bool IVA { get; set; }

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

        [Required(ErrorMessage = "El campo Suministro es requerido")]

        public decimal Suministro { get; set; }

        [Required(ErrorMessage = "El campo Status es requerido")]
        public string Status { get; set; }

        [Required(ErrorMessage = "El campo ID Detalle Externa es requerido")]
        [Display(Name = "ID Detalle Externa")]
        public int IDDetExterna { get; set; }

        public string Lote { get; set; }
    }
}