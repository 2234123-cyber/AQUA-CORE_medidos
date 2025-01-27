using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class certificados
    {
        [Key]
        public int IDCertificado { get; set; }

        [StringLength(500, ErrorMessage = "El nombre archivo del certificado no puede exceder los 150 caracteres.")]
        public string? CertificadoCer { get; set; }

        [StringLength(500, ErrorMessage = "La clave del certificado no puede exceder los 150 caracteres.")]
        public string? CertificadoKey { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "La contraseña debe tener entre 8 y 100 caracteres.")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "El usuario Multifacturas es obligatorio.")]
        [DisplayName("Usuario de Multifatruras")]
        [StringLength(100, ErrorMessage = "El usuario Multifacturas no puede exceder los 100 caracteres.")]
        public string? UsuarioMul { get; set; }

        [Required(ErrorMessage = "La contraseña Multifacturas es obligatoria.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña Multifacturas debe tener entre 8 y 100 caracteres.")]
        [DisplayName("Password de Multifatruras")]
        public string? PassMul { get; set; }
    }
}
