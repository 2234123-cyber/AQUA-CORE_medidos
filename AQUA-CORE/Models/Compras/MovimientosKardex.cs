using iText.Commons.Utils;
using Mysqlx.Cursor;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class MovimientosKardex
    {
        [Key]

        [Required(ErrorMessage = "El campo IDMovimiento es requerido")]
        public int IDMovimiento { get; set; }

      

        [Required(ErrorMessage = "El campo Fecha es requerido")]
        public DateTime Fecha { get; set; }




        [Required(ErrorMessage = "El campo IDConcepto es requerido")]
        public int IDConcepto { get; set; }



        [Display(Name = "Número de Meses")]

        [Required(ErrorMessage = "El campo Accion es requerido")]
        public string Accion { get; set; }

     

        [Required(ErrorMessage = "El campo cantidad es requerido")]
        public decimal cantidad { get; set; }



        [Required(ErrorMessage = "El campo Documento es requerido")]
        public string Documento { get; set; }



        [Display(Name = "Número de Documento")]
        [Required(ErrorMessage = "El campo NoDocumento es requerido")]
        public int NoDocumento { get; set; }



        [Required(ErrorMessage = "El campo Lote es requerido")]
        public String Lote { get; set; }



        [Display(Name = "Almacen")]
        [Required(ErrorMessage = "El campo IDAlmacen es requerido")]
        public int IDAlmacen { get; set; }



        [Display(Name = "Tipo de Operación")]
        [Required(ErrorMessage = "El campo TipoOperacion es requerido")]
        public String TipoOperacion { get; set; }




        [Required(ErrorMessage = "El campo acumulado es requerido")]
        public decimal acumulado { get; set; }



        [Required(ErrorMessage = "El campo observacion es requerido")]
        public String observacion { get; set; }




        [Required(ErrorMessage = "El campo Usuario es requerido")]
        public String Usuario { get; set; }


        // se añade nuevas atributos para almacenarlas y luego mostrarlas
        public string DescripcionConcepto { get; set; }
        public string NombreAlmacen { get; set; }

    }
}
