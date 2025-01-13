using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace AQUA_CORE.Models
{

      
        [Table("empresa")]
        public class Empresa
        {
            [Key]
            [Column("Cod_Empresa")]
            public int CodEmpresa { get; set; }

            [DisplayName("Nombre de la Entidad")]
            [Required(ErrorMessage = "El campo Nombre deorganismo y/o comision requerido")]
            [StringLength(100)]
            public string NombreEmpresa { get; set; }

            [DisplayName("Director General ")]
            [Required(ErrorMessage = "El campo Nombre del director del organismo y/o comision es requerido")]
            [StringLength(100)]
            public string NomAdminEmpresa { get; set; }

            [DisplayName("Domicilio ")]
            [Required(ErrorMessage = "El campo Domicilio del organismo y/o comision es requerido")]
            [StringLength(100)]
            public string DomicilioEmpresa { get; set; }

            [DisplayName("Colonia")]
            [StringLength(50)]
            public string ColoniaEmpresa { get; set; }

            [DisplayName("Poblacion ")]
            [StringLength(50)]
            public string PoblacionEmpresa { get; set; }

            [DisplayName("Estado")]
            [StringLength(50)]
            public string ProvinciaEmpresa { get; set; }

            [DisplayName("CP")]
            [StringLength(15)]
            public string CodPostalEmpresa { get; set; }

            [DisplayName("Email de la entidad")]
            [StringLength(50)]
            public string EmailEmpresa { get; set; }

            [DisplayName("RFC")]
            [Required(ErrorMessage = "El campo RFC del organismo y/o comision es requerido")]
            [StringLength(20)]
            public string RFCEmpresa { get; set; }

            [DisplayName("Siglas")]
            [StringLength(15)]
            [Required]
            public string SiglasEmpresa { get; set; }

            [DisplayName("Logo")]
            public byte[] LogoEmpresa { get; set; }


            [NotMapped] // Este atributo no se mapeará en la base de datos
            public IFormFile LogoEmpresaData { get; set; }


        [DisplayName("Folio Orden de trabajo")]
           
            public int FolioOrdTrabajo { get; set; }

            [DisplayName("Manejo de calle en Listado ")]
            public bool ManejaComboCalle { get; set; }

            [Column("Activa")]
            public bool Activa { get; set; }

            [DisplayName("Nombre de la persona que recibe el dinero en caja")]
            [StringLength(250)]
            public string NombreRecibeDinero { get; set; }

            [DisplayName("Nombre de la persona que firma el contrato")]
            [StringLength(250)]
            public string NombreFirmaContrato { get; set; }

            [DisplayName("Nombre de Director comercial")]
            [StringLength(250)]
            public string NombreDirectorComercial { get; set; }

            [DisplayName("Numero de cajas")]
            public int? NumeroDeCajas { get; set; }

            [DisplayName("Serie Factura")]
            [StringLength(4)]
            public string SerieFactura { get; set; }

            [DisplayName("Folio Factura")]
            public int FolioFactura { get; set; }

            [DisplayName("Folio de contrato")]
            public int FolioContrato { get; set; }

            [DisplayName("Maneja numero de contrato por comunidad")]
            public bool ContrComu { get; set; }
            [DisplayName("Color del Reporte")]
            public string ColorReporte { get; set; }

        [DisplayName("Latitud")]
        public decimal latitud { get; set; }

        [DisplayName("Longitud")]
        public decimal longitud { get; set; }

        public string googlemapapikey { get; set; }

    }
}




     
