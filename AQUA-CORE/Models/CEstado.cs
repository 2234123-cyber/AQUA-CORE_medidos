  using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models;

public partial class CEstado
{
    [Required(ErrorMessage = "El campo ID Estado es requerido")]
    public int IDEstado { get; set; }

    [Required(ErrorMessage = "El campo Estado es requerido")]
    public string c_estado { get; set; } = null!;

    [Required(ErrorMessage = "El campo ID País es requerido")]
    public string Estado { get; set; }

    [Required(ErrorMessage = "El campo Clave Estado es requerido")]
    public int IDPais { get; set; }
}


    [Table("VEstado")]
    public class VEstado
    {
        [Key]
        public int IDEstado { get; set; } // Llave primaria

        [Required]
        [StringLength(10)] // Ajusta la longitud según el tamaño del campo en la base de datos
        public string c_estado { get; set; }

        [Required]
        [StringLength(255)] // Ajusta la longitud según el tamaño del campo en la base de datos
        public string Estado { get; set; }

        [Required]
        [StringLength(10)] // Ajusta la longitud según el tamaño del campo en la base de datos
        public string Codigo { get; set; }

        [Required]
        [StringLength(255)] // Ajusta la longitud según el tamaño del campo en la base de datos
        public string Pais { get; set; }
    }


