using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;

namespace AQUA_CORE.Servicios
{
    public interface IPdfServicioCompras
    {
        Task<byte[]> CreatePdfAsyncItext7<T>(List<T> data);
        Task<byte[]> CreatePdfRequi(List<VEncrequisicion> requisiciones, List<VDetrequisicion> detrequi);
        Task<byte[]> CreatePdfOrdenCompra(List<Vencordencompra> compras, List<vdetordencompra> detcompra);

        Task<byte[]> CreatePdfRecepcion(List<vencrecepcion> recepcion, List<vdetrecepcion> detrecep);
        Task<byte[]> CreatePdfDevolucion(List<vencdevolucion> devoluciones, List<vdetdevolucion> detdevo);

    }
}
