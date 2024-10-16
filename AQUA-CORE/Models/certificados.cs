using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class certificados
    {
        public int IDCertificado { get; set; }

        public string? CertificadoCer { get; set; }
        [StringLength(250)]
        [Display(Name = "CertificadoCer")]
        public string? CertificadoKey { get; set; }
        [StringLength(250)]
        [Display(Name = "CertificadoKey")]
        public string? Password { get; set; }
        [StringLength(100)]
        [Display(Name = "Password")]
        public string? UsuarioMul { get; set; }
        [StringLength(250)]
        [Display(Name = "UsuarioMul")]
        public string? PassMul { get; set; }
       

    } 
}
