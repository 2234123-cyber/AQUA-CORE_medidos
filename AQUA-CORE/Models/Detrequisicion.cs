using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class Detrequisicion
    {


        [Key]

        [Required(ErrorMessage = "El campo ID Det Requisicion es requerido")]
        public int IDDetRequisicion { get; set; }



        [Display(Name = "ID Requisicion")]
        [Required(ErrorMessage = "El campo ID Requisicion es requerido")]
        public int IDRequisicion { get; set; }



        [Display(Name = "ID Articulo")]
        [Required(ErrorMessage = "El campo ID Articulo es requerido")]
        public int IDArticulo { get; set; }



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
        public byte IVA { get; set; }



        [Display(Name = "Importe IVA")]
        [Required(ErrorMessage = "El campo Importe IVA es requerido")]
        public decimal ImporteIVA { get; set; }




        [Display(Name = "Importe Total")]
        [Required(ErrorMessage = "El campo ImporteTotal es requerido")]
        public decimal ImporteTotal { get; set; }



        [Display(Name = "Nota")]
        [Required(ErrorMessage = "El campo Nota es requerido")]
        public string Nota { get; set; }



        [Display(Name = "ID Rubro ")]
        [Required(ErrorMessage = "El campo ID Rubro es requerido")]
        public int IDRubro { get; set; }



        [Required(ErrorMessage = "El campo Suministro es requerido")]
        public decimal Suministro { get; set; }



        [Required(ErrorMessage = "El campo Status es requerido")]
        public string Status { get; set; }



     
        [Required(ErrorMessage = "El campo Rubro es requerido")]
        public string Rubro { get; set; }



       
    }
}
