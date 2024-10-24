using Microsoft.AspNetCore.Identity;

namespace AQUA_CORE.Models.Administracion
{
    public class bitacora
    {

     
            public int idBitacora { get; set; }

            public int cuenta { get; set; }

            public string? Evento { get; set; }

            public DateTime Fecha { get; set; }

            public string? Hora { get; set; }

            public string? usuario { get; set; }

           public string? Motivo { get; set; }

           public string? Concepto { get; set; }
    }
    }



