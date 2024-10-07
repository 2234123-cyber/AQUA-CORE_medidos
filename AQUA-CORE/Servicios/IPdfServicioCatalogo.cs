using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;

namespace AQUA_CORE.Servicios
{
    public interface IPdfServicioCatalogo
    {

        Task<byte[]> CreatePdfAsyncItext7<T>(List<T> data);
        Task<byte[]> CreatePdfRequi(List<VEncrequisicion> requisiciones, List<VDetrequisicion> detrequi);
        Task<byte[]> CreatePdfOrdenCompra(List<Vencordencompra> compras, List<vdetordencompra> detcompra);

    }
}
