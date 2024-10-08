using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class fuenteAbastecimiento
    {
      
        public int id { get; set; }


        public string nombre { get; set; }

      
        public string consesion { get; set; }

        public DateTime fechacreacion { get; set; }

        public int volumen { get; set; }

        public string medida { get; set; }

        public Decimal flujovolumen { get; set; }

        public string medidaflujo { get; set; }

        public string Estatus { get; set; }

        public string c_fuenteAbastecimientocol { get; set; }

    }
}

