using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models.Padron;


    public class Usuario
    {
        internal object Estado;
    internal object maracmedidor;
    internal string cambiomedidor;
    internal string numeromedidor;
    internal object idmarca;
    internal string ubmedidor;
    internal string id_Diametro;
    internal string nodemedidor;

    public int IDdescuento { get; set; }
    public int IDUsuario { get; set; }

        [Display(Name = "Cuenta")]
        public int cuenta { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Display(Name = "Nombre")]
        public string NOMBRE { get; set; }
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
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
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Display(Name = "CP")]
        public string Cp { get; set; }
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Display(Name = "Num Exterior")]

        public string Numext { get; set; }

        [Display(Name = "Num Interior")]
        public string Numint { get; set; }
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Display(Name = "Referencias del lugar")]
    public string referencias { get; set; }
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string Telefono { get; set; }

        public string Telefono2 { get; set; }

        [Display(Name = "Mail")]
        public string email { get; set; }

        [Display(Name = "Contraseña")]
        public string password { get; set; }

        [Display(Name = "Pregunta Secreta")]
        public string pregsect { get; set; }

    [Display(Name = "Respuesta Secreta")]
    public string ressect { get; set; }

        public string IDUser { get; set; }

        public int numlec { get; set; }

    [Display(Name = "Region")]
    public int IDRegion { get; set; }
    
    [Display(Name = "Region")]
    public string Region { get; set; }

    [Display(Name = "Ruta")]
    public int IDRuta { get; set; }
    
    [Display(Name = "Ruta")]
    public string Ruta { get; set; }


    [Display(Name = "Manzana")]
    public int Manzana { get; set; }

    [Display(Name = "Lote")]
    public int Lote { get; set; }
    

    [StringLength(255)]
    [Display(Name = "Ubicacion de la toma")]
    public string Ubicacion { get; set; }

    [Display(Name = "Material de la calle")]
    public int IDMatcalle { get; set; }
    [Display(Name = "Material de la Banqueta")]
    public int IDMatbanqueta { get; set; }

    [Display(Name = "Material de Toma")]
    public int IDMattoma { get; set; }

    [Display(Name = "Alto Consumidor")]
    public bool altoconsumidor { get; set; }


    [Display(Name = "Estado de la toma")]
    public int IDEstadotoma { get; set; }
    [Display(Name = "latitud")]
    public decimal latitud { get; set; }

    [Display(Name = "longitud")]
    public decimal longitud { get; set; }
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Display(Name = "Fecha")]
    public DateTime Fecha { get; set; }
    public string IDUsuMed { get; internal set; }
    public string EstadoMedidor { get; internal set; }
    public int ID_Diametro { get; set; }
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]

    [Display(Name = "Descuento para la cuenta")]
    public int IDDescuento { get; set; }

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

        
        public string calle { get; set; } // Nombre de la calle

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

    [Display(Name = "Giro")]
    public int IDGiro { get; set; }

    public string Giro { get; set; }

    [Display(Name = "Tarifa")]
    public int IDTarifa { get; set; }

    public string Tarifa { get; set; }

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
        public string ressect { get; set; } // Respuesta de seguridad

        public string IDUser { get; set; } // ID del usuario en la tabla 'user'

        public int numlec { get; set; } 

        

    [Display(Name = "Region")]
    public int IDRegion { get; set; }

    public string Region { get; set; }

    [Display(Name = "Status")]
    public string Status { get; set; }


    [Display(Name = "Ruta")]
    public int IDRuta { get; set; }

    [StringLength(20)]
    [Display(Name = "Ruta")]
    public string Ruta { get; set; }


    [Display(Name = "Manzana")]
    public int Manzana { get; set; }

    [Display(Name = "Lote")]
    public int Lote { get; set; }

    [StringLength(255)]
    [Display(Name = "Ubicacion")]
    public string Ubicacion { get; set; }

    [Display(Name = "latitud")]
    public decimal latitud { get; set; }

    [Display(Name = "longitud")]
    public decimal longitud { get; set; }


    [Display(Name = "Alto consumiddor")]
    public bool altoconsumidor { get; set; }

    public int IDMatcalle { get; set; }

    [StringLength(255)]
    public string MatCalle { get; set; }

    public int IDMatbanqueta { get; set; }

    [StringLength(255)]
    public string Banqueta { get; set; }

    public int IDMattoma { get; set; }

    [StringLength(255)]
    public string Toma { get; set; }
    [Required]
    [Display(Name = "Fecha")]
    public DateTime Fecha { get; set; }

    public int IDEstadotoma { get; set; }

    public string EstadoToma { get; set; }

    public bool Mostrar {  get; set; }


    public string Colorestado { get; set; }
    public object C_CodigoPostal { get; internal set; }
    [Display(Name = "total")]
    public decimal total { get; set; }

}





