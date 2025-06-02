
using AQUA_CORE.Models.Lecturas;


namespace AQUA_CORE.ViewModels.Facturacion
{
    public class LecturasMasivasInputViewModel
    {
        public List<lecturas> Lecturas { get; set; } = new();
        public FiltroLecturasMasivasViewModel Filtro { get; set; } = new();
    }
}
