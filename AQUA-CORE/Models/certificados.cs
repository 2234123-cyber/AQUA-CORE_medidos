using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class certificados
    {
        public int IDCertificado { get; set; }

        public string? CertificadoCer { get; set; }
   
        public string? CertificadoKey { get; set; }
       
        public string? Password { get; set; }
       
        public string? UsuarioMul { get; set; }
        
        public string? PassMul { get; set; }
       

    } 
}
