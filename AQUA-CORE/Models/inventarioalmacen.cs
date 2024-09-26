using System;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public partial class InventarioAlmacen
    {
        [Display(Name = "ID")]
        public int Id { get; set; } 

        [Display(Name = "agrega un id del articulo")]
        public int IDConcepto { get; set; } 

        [Display(Name = "agrega un id del almacen")]
        public int IDAlmacen { get; set; } 

        [Display(Name = "Existencia actual")]
        public decimal Existencia { get; set; } 

        [Display(Name = "Artículos por llegar")]
        public decimal PorLlegar { get; set; } 

        [Display(Name = "Artículos apartados")]
        public decimal Apartado { get; set; } 

        [Display(Name = "Artículos por disponibles")]
        public decimal Disponible { get; set; } 

        // Constructor por defecto
        public InventarioAlmacen() { }

        // Constructor con parámetros
        public InventarioAlmacen(int id, int idArticulo, int idAlmacen, decimal existencia, decimal porLlegar, decimal apartado, decimal disponible)
        {
            Id = id;
            IDConcepto = idArticulo;
            IDAlmacen = idAlmacen;
            Existencia = existencia;
            PorLlegar = porLlegar;
            Apartado = apartado;
            Disponible = disponible;
        }

        // Método para mostrar información del inventario
        public override string ToString()
        {
            return $"Id: {Id}, Artículo: {IDConcepto}, Almacén: {IDAlmacen}, Existencia: {Existencia}, Por Llegar: {PorLlegar}, Apartado: {Apartado}, Disponible: {Disponible}";
        }
    }
}
