using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using AQUA_CORE.Models.rh;


namespace AQUA_CORE.Servicios
{
    public interface IPdfServicioStudio
    {
        Task<byte[]> CreatePdfAsyncItext7<T>(List<T> data); // tu método actual
        Task<byte[]> CreatePdfEstudioAsync(SocioEstudioCreateVM vm);
    }
}
