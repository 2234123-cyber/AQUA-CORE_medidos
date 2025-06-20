using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;


namespace AQUA_CORE.Models.GC
{
    public class listadocorrespondencia
    {
        public int ID { get; set; }

        public string Clasificacion { get; set; }

        public string NoOficio { get; set; }
        public int IDTipoDocto { get; set; }

        public DateTime FechaHora { get; set; }

        public string EntidadEmisora { get; set; }
        public string Asunto { get; set; }

        public string Telefono { get; set; }

        public string SellosCorrespondientes { get; set; }
        public string UsuarioFirma { get; set; }

        public string Observaciones { get; set; }

        public int IDEstado { get; set; }
        public string Area { get; set; }

        public int idDepartamento { get; set; }

        public bool RecibioApoyo { get; set; }

        public int IDBeneficio { get; set; }

        public int PorcentajeBeneficio { get; set; }

        public decimal ApoyoEconomicoMonto { get; set; }
        public string Facebook { get; set; }

        public string Twitter { get; set; }

        public string OtraRedSocial { get; set; }
        public string Status { get; set; }

        public string Ruta { get; set; }

        public string Documento { get; set; }
        public string TipoCorrespondencia { get; set; }

        public string Estado { get; set; }

        public string Beneficio { get; set; }

        public string NombreDepartamento { get; set; }

    }
}
