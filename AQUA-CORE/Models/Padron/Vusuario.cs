using System;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models.Padron
{

  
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

            public int IDUser { get; set; } // ID del usuario en la tabla 'user'

            public int numlec { get; set; }



        public int Numlec { get; set; } // Número de lecturas
        }
    }

