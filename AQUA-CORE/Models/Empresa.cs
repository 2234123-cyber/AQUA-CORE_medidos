using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace AQUA_CORE.Models
{
    public class Empresa
    {
        public int Cod_Empresa { get; set; }

        public string Nombre_Empresa { get; set; } = null!;

        public string Nom_Admin_Empresa { get; set; } = null!;
        public string Domicilio_Empresa { get; set; } = null!;

        public string Colonia_Empresa { get; set; } = null!;

        public string Poblacion_Empresa { get; set; } = null!;

        public string Provincia_Empresa { get; set; } = null!;

        public string Cod_Postal_Empresa { get; set; } = null!;

        public string Email_Empresa { get; set; } = null!;

        public string RFC_Empresa { get; set; } = null!;

        public string Siglas_Empresa { get; set; } = null!;

        public byte[]? Logo_Empresa { get; set; }

        public int? Folio_OrdTrabajo { get; set; } = null;

        //public byte[] fimagen { get; set; }

        [NotMapped]
        public IFormFile File { get; set; }
        
        //public virtual TActIMAGE? IdImagen { get; set; }
    }
}