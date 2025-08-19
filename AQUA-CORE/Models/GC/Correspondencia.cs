using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;



namespace AQUA_CORE.Models.GC
{
    public partial class Correspondencia
    {


    public int ID { get; set; }

    public string Clasificacion { get; set; }

    public string NoOficio { get; set; }

    public int IDTipoDocto { get; set; }

    public DateTime? FechaHora { get; set; }

    public string EntidadEmisora { get; set; }

    public string Asunto { get; set; }

    public string Telefono { get; set; }

     public string? SellosCorrespondientes { get; set; }

        public string? UsuarioFirma { get; set; }

        public string? Observaciones { get; set; }

        public int IDEstado { get; set; }

        public string Area { get; set; }

        public int idDepartamento { get; set; }

        public bool RecibioApoyo { get; set; }

        public int IDBeneficio { get; set; }

        public string? PorcentajeBeneficio { get; set; }

        public decimal? ApoyoEconomicoMonto { get; set; }

        public string? Facebook { get; set; }

        public string? Twitter { get; set; }

        public string? OtraRedSocial { get; set; }

        public string Status { get; set; }

        public string Ruta { get; set; }

        public string Documento { get; set; }
    }




    public class GCFiltroviewModel
    {
      
        public int? ID { get; set; }
        public int IDBeneficio { get; set; }
        public string Status { get; set; }
        public string Clasificacion { get; set; }

        public int IDEstado { get; set; }
        public int IDTipoDocto { get; set; }
        public string NoOficio { get; set; }


        public DateTime? FechaHora { get; set; }

        public string EntidadEmisora { get; set; }



        public int idDepartamento { get; set; }


        public IEnumerable<Correspondencia> Correspondencia { get; set; }
        public IEnumerable<SelectListItem> DepartamentoS { get; set; }
        public IEnumerable<SelectListItem> Estatus { get; set; }
        public IEnumerable<SelectListItem> Estado { get; set; }
        public IEnumerable<SelectListItem> TipoDoc { get; set; }
        public IEnumerable<SelectListItem> TipoBeneficio{ get; set; }
        public IEnumerable<SelectListItem> EstadoCorrespondencia { get; set; }
        public IEnumerable<SelectListItem> Departamentos { get; set; }


        public int PaginaActual { get; set; } = 1;
        public int TotalPaginas { get; set; }
        public int RegistrosPorPagina { get; set; } = 50;

    }
}
