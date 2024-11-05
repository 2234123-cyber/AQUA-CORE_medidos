using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models.Padron;


    public class Usuario
    {
        public int IDUsuario { get; set; }

        [Display(Name = "necesitas una cuenta")]
        public int cuenta { get; set; }

        [Display(Name = "Coloca un nombre")]
        public string NOMBRE { get; set; }

        [Display(Name = "Calle")]
        public int IDCalle { get; set; }

        [Display(Name = "Colonia")]
        public int IDColonia { get; set; }

        [Display(Name = "Comunidad")]
        public int IDComunidad { get; set; }
        [Display(Name = "Municipio")]
        public int IDMunicipio { get; set; }


        [Display(Name = "Estado")]

        public int IDEstado { get; set; }


        [Display(Name = "Pais")]
        public int IDPais { get; set; }

        [Display(Name = "Giro")]
        public int IDGiro { get; set; }

        [Display(Name = "Tarifa")]
        public int IDTarifa { get; set; }

        [Display(Name = "CP")]
        public string Cp { get; set; }

        [Display(Name = "Num Exterior")]

        public string Numext { get; set; }

        [Display(Name = "Num Interior")]
        public string Numint { get; set; }

        public string referencias { get; set; }

        public string Telefono { get; set; }

        public string Telefono2 { get; set; }

        [Display(Name = "Mail")]
        public string email { get; set; }

        [Display(Name = "Contraseña")]
        public string password { get; set; }
        [Display(Name = "Pregunta Secreta")]
        public string pregsect { get; set; }

        public string ressect { get; set; }


        public string IDUser { get; set; }

        public int numlec { get; set; }

        public int? IDRegion { get; set; }

        public int? IDRuta { get; set; }

        public int Manzana { get; set; }

        public int Lote { get; set; }

        public string Ubicacion { get; set; }

        public int IDMatcalle { get; set; }

        public int IDMatbanqueta { get; set; }

        public int IDMattoma { get; set; }

        public int altoconsumidor { get; set; }

    [Display(Name = "Status")]
    public string Status { get; set; }
}
    public class VUsuario
    {
        [Key]
        public int IDUsuario { get; set; }

        [Required]
        public int cuenta { get; set; }

        [Required]
        [StringLength(255)]
        public string NOMBRE { get; set; }

        public int IDCalle { get; set; }

        [StringLength(255)]
        public string Nombres { get; set; } // Nombre de la calle

        public int IDColonia { get; set; }

        [StringLength(255)]
        public string NombreAsentamiento { get; set; } // Nombre de la colonia

        public int IDComunidad { get; set; }

        [StringLength(255)]
        public string Comunidad { get; set; }

        public int IDMunicipio { get; set; }

        [StringLength(255)]
        public string Descripcion { get; set; } // Descripción del municipio

        public int IDEstado { get; set; }

        [StringLength(255)]
        public string Estado { get; set; } // Estado

        public int IDPais { get; set; }

        [StringLength(255)]
        public string Pais { get; set; } // País

        [StringLength(5)]
        public string Cp { get; set; } // Código Postal

        [StringLength(10)]
        public string numext { get; set; } // Número exterior

        [StringLength(10)]
        public string numint { get; set; } // Número interior

        [StringLength(500)]
        public string referencias { get; set; } // Referencias del usuario

        [StringLength(20)]
        public string telefono { get; set; }

        [StringLength(20)]
        public string TELEFONO2 { get; set; }

        [StringLength(255)]
        public string email { get; set; }

        [StringLength(255)]
        public string password { get; set; }

        [StringLength(255)]
        public string pregsect { get; set; } // Pregunta de seguridad

        [StringLength(255)]
        public string ASressect { get; set; } // Respuesta de seguridad

        public string IDUser { get; set; } // ID del usuario en la tabla 'user'

        public int numlec { get; set; }

        public int Numlec { get; set; } // Número de lecturas

    [Display(Name = "Status")]
    public string Status { get; set; }
}





