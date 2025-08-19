
using AQUA_CORE.Models;
using AQUA_CORE.Models.Lecturas;


namespace AQUA_CORE.ViewModels.Facturacion
{
    public class LecturasMasivasInputViewModel
    {
        public List<lecturas> Lecturas { get; set; } = new();
        public FiltroLecturasMasivasViewModel Filtro { get; set; } = new();


        public List<CSituacion> SituacionesPadron { get; set; }
        public List<CSituacion> SituacionesHidrometro { get; set; }
        public List<CSituacion> SituacionesMedicion { get; set; }

        
    /// <summary>Total de todas las lecturas antes de paginar.</summary>
    public int TotalItems { get; set; }

    /// <summary>Cantidad máxima de lecturas a mostrar en cada página (fijo a 50).</summary>
    public int PageSize { get; set; } = 50;

    /// <summary>Página actual (valor mínimo = 1).</summary>
    public int Page { get; set; } = 1;

    /// <summary>Número total de páginas redondeado hacia arriba.</summary>
    public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
    }
}
