using System;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public enum TipoDeclaraciones
    {
        Menu,
        Boton,
        SubMenu
    }

    public class Declaraciones
    {
        [Display(Name = "ID")]
        public int IdDeclaraciones { get; set; }

        [Display(Name = "Tipo")]
        public TipoDeclaraciones Tipo { get; set; }

        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        // Constructor por defecto
        public Declaraciones() { }

        // Constructor con parámetros
        public Declaraciones(int idDeclaraciones, TipoDeclaraciones tipo, string nombre)
        {
            IdDeclaraciones = idDeclaraciones;
            Tipo = tipo;
            Nombre = nombre;
        }

     
        public override string ToString()
        {
            return $"ID: {IdDeclaraciones}, Tipo: {Tipo}, Nombre: {Nombre}";
        }
    }
}
