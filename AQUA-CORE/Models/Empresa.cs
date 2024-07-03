using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models
{
    public class Empresa
    {
        [Required(ErrorMessage = "El campo Código de la Empresa es requerido")]
        public int Cod_Empresa { get; set; }

        [Required(ErrorMessage = "El campo Nombre de la Empresa es requerido")]
        public string Nombre_Empresa { get; set; } = null!;

        [Required(ErrorMessage = "El campo Nombre del Administrador de la Empresa es requerido")]
        public string Nom_Admin_Empresa { get; set; } = null!;

        [Required(ErrorMessage = "El campo Domicilio de la Empresa es requerido")]
        public string Domicilio_Empresa { get; set; } = null!;

        [Required(ErrorMessage = "El campo Colonia de la Empresa es requerido")]
        public string Colonia_Empresa { get; set; } = null!;

        [Required(ErrorMessage = "El campo Población de la Empresa es requerido")]
        public string Poblacion_Empresa { get; set; } = null!;

        [Required(ErrorMessage = "El campo Provincia de la Empresa es requerido")]
        public string Provincia_Empresa { get; set; } = null!;

        [Required(ErrorMessage = "El campo Código Postal de la Empresa es requerido")]
        public string Cod_Postal_Empresa { get; set; } = null!;

        [Required(ErrorMessage = "El campo Email de la Empresa es requerido")]
        public string Email_Empresa { get; set; } = null!;

        [Required(ErrorMessage = "El campo RFC de la Empresa es requerido")]
        public string RFC_Empresa { get; set; } = null!;

        [Required(ErrorMessage = "El campo Siglas de la Empresa es requerido")]
        public string Siglas_Empresa { get; set; } = null!;

        [Required(ErrorMessage = "El campo Logo de la Empresa es requerido")]
        public byte[]? Logo_Empresa { get; set; }

        [Required(ErrorMessage = "El campo Folio de Orden de Trabajo es requerido")]
        public int? Folio_OrdTrabajo { get; set; } = null;

        //public byte[] fimagen { get; set; }

        [NotMapped]
        public IFormFile File { get; set; }
        
        //public virtual TActIMAGE? IdImagen { get; set; }
    }
}