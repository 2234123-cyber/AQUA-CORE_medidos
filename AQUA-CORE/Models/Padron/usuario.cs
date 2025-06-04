using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models.Padron;


public class Usuario
{
    [Key]
    public int IDUsuario { get; set; }

    [Display(Name = "Cuenta")]
    public int Cuenta { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; }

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

    [Display(Name = "País")]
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
    public string Referencias { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public string Telefono { get; set; }

    public string Telefono2 { get; set; }

    [Display(Name = "Correo Electrónico")]
    public string Email { get; set; }

    [Display(Name = "Contraseña")]
    public string Password { get; set; }

    [Display(Name = "Pregunta Secreta")]
    public string Pregsect { get; set; }

    [Display(Name = "Respuesta Secreta")]
    public string Ressect { get; set; }

    public string IDUser { get; set; }

    public int Numlec { get; set; }

    [Display(Name = "Región")]
    public int IDRegion { get; set; }

    [Display(Name = "Región")]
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
    [Display(Name = "Ubicación de la toma")]
    public string Ubicacion { get; set; }

    [Display(Name = "Material de la calle")]
    public int IDMatcalle { get; set; }

    [Display(Name = "Material de la Banqueta")]
    public int IDMatbanqueta { get; set; }

    [Display(Name = "Material de Toma")]
    public int IDMattoma { get; set; }

    [Display(Name = "Alto Consumidor")]
    public bool AltoConsumidor { get; set; }

    [Display(Name = "Estado de la toma")]
    public int IDEstadotoma { get; set; }

    [Display(Name = "Latitud")]
    public decimal Latitud { get; set; }

    [Display(Name = "Longitud")]
    public decimal Longitud { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Display(Name = "Fecha")]
    public DateTime Fecha { get; set; }

    [Display(Name = "ID Usuario Medidor")]
    public string IDUsuMed { get; set; }

    [Display(Name = "Estado del Medidor")]
    public string EstadoMedidor { get; set; }

    public string Nomedidor { get; set; }

    public string ubmedidor { get; set; }


    [Display(Name = "Diámetro")]
    public int ID_Diametro { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Display(Name = "Descuento para la cuenta")]
    public int IDDescuento { get; set; }






    public int IDTipoUsuario { get; set; }

    [Display(Name = "Total a Pagar")]
    public decimal Total { get; set; }
    public DateTime FechaAlta { get; internal set; }
    public int IDTipoContrato { get; internal set; }
    public int IDEstadoPredio { get; internal set; }
    public int IDFormaServicio { get; internal set; }
    public int NoPeriodo { get; internal set; }
    public int Consumo { get; internal set; }
    public decimal Rezago { get; internal set; }
    public decimal Alcantarillado { get; internal set; }
    public decimal RezagoAlcantarillado { get; internal set; }
    public decimal Saneamiento { get; internal set; }
    public decimal RezagoSaneamiento { get; internal set; }
    public decimal Otros { get; internal set; }
    public decimal IVA { get; internal set; }
    public string? Periodo { get; internal set; }
    public bool Alcanaraillado2 { get; set; }
    public bool Saneamiento2 { get; set; }
}

    public class VUsuario
    {
        [Key]
        public int IDUsuario { get; set; }

        [Required]
        public int Cuenta { get; set; }

        [Required]
        [StringLength(255)]
        public string Nombre { get; set; }

        // Dirección compuesta (CONCAT(calle, ' ', NumExt))
        [StringLength(500)]
        public string Direccion { get; set; }

        // Comunidad
        public int IDComunidad { get; set; }
        [StringLength(255)]
        public string Comunidad { get; set; }

        // Estado del predio
        public int IDEstadoPredio { get; set; }
        [StringLength(255)]
        public string EstadoPredio { get; set; }

        // Tipo de usuario
        public int IDTipoUsuario { get; set; }
        [StringLength(255)]
        public string TipoUsuario { get; set; }

        // Tipo de contrato
        public int IDTipoContrato { get; set; }
        [StringLength(255)]
        public string TipoContrato { get; set; }

        // Referencias y fecha de registro
        [StringLength(500)]
        public string Referencias { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        // “Descripción” genérica (viene de cmu.Descripcion sin alias específico)
        [StringLength(255)]
        public string Descripcion { get; set; }

        // Calle y número
        public int IDCalle { get; set; }
        [StringLength(255)]
        public string Calle { get; set; }

        [StringLength(10)]
        public string NumExt { get; set; }

        [StringLength(10)]
        public string NumInt { get; set; }

        // Colonia
        public int IDColonia { get; set; }
        [StringLength(255)]
        public string NombreAsentamiento { get; set; }

        // Municipio
        public int IDMunicipio { get; set; }
        [StringLength(255)]
        public string Municipio { get; set; }

        // Código Postal
        [StringLength(5)]
        public string Cp { get; set; }

        // Estado y país
        public int IDEstado { get; set; }
        [StringLength(255)]
        public string Estado { get; set; }

        public int IDPais { get; set; }
        [StringLength(255)]
        public string Pais { get; set; }

        // Teléfonos
        [StringLength(20)]
        public string Telefono { get; set; }

        [StringLength(20)]
        public string Telefono2 { get; set; }

        // Email / Password / Seguridad
        [StringLength(255)]
        public string Email { get; set; }

        [StringLength(255)]
        public string Password { get; set; }

        [StringLength(255)]
        public string Pregsect { get; set; }

        [StringLength(255)]
        public string Ressect { get; set; }

        // ID del usuario en la tabla ‘user’
        public string IDUser { get; set; }

        public int Numlec { get; set; }

        // Giro
        [Display(Name = "Giro")]
        public int IDGiro { get; set; }
        [StringLength(255)]
        public string Giro { get; set; }

        // Tarifa y tipo
        [Display(Name = "Tarifa")]
        public int IDTarifa { get; set; }
        [StringLength(255)]
        public string Tarifa { get; set; }

        [StringLength(50)]
        public string TipoTarifa { get; set; }

        // Región y ruta
        [Display(Name = "Región")]
        public int IDRegion { get; set; }
        [StringLength(255)]
        public string Region { get; set; }

        [Display(Name = "Ruta")]
        public int IDRuta { get; set; }
        [StringLength(255)]
        public string Ruta { get; set; }

        // Manzana y lote
        [Display(Name = "Manzana")]
        public int Manzana { get; set; }

        [Display(Name = "Lote")]
        public int Lote { get; set; }

        // Ubicación adicional
        [StringLength(255)]
        [Display(Name = "Ubicación")]
        public string Ubicacion { get; set; }

        // Coordenadas
        [Display(Name = "Latitud")]
        public decimal Latitud { get; set; }

        [Display(Name = "Longitud")]
        public decimal Longitud { get; set; }

        // Materiales (calle, banqueta, toma)
        public int IDMatcalle { get; set; }
        [StringLength(255)]
        public string MatCalle { get; set; }

        public int IDMatbanqueta { get; set; }
        [StringLength(255)]
        public string Banqueta { get; set; }

        public int IDMattoma { get; set; }
        [StringLength(255)]
        public string Toma { get; set; }

        // Estado de toma
        public int IDEstadotoma { get; set; }
        [StringLength(255)]
        public string EstadoToma { get; set; }

        [Display(Name = "Incluir en reporte")]
        public bool Mostrar { get; set; }

        [StringLength(50)]
        public string Colorestado { get; set; }

        // Fecha de alta
        public DateTime FechaAlta { get; set; }

        // Total y última lectura
        [Display(Name = "Total")]
        public decimal Total { get; set; }

        [Display(Name = "Última Lectura")]
        public decimal UltimaLectura { get; set; }
    }


