using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;

namespace AQUA_CORE.Servicios
{
    public interface IPdfServicioOrdenesTrabajo
    {
        Task<byte[]> CreatePdfAsyncItext7<T>(List<T> data, string filtro, string valorFiltro, DateTime fechaInicio, DateTime fechaFinal);

        Task<byte[]> CreatePdfOrdenCompra<T>(List<T> data);

        Task<byte[]> GenerarEstadisticasPdfAsync<T>(List<T> data, string filtro);

        //Task<byte[]> GenerarEstadisticasRangoPdfAsync<T>(List<T> data);
        Task<byte[]> GenerarEstadisticasRangoPdfAsync<T>(List<T> data, string filtro);
    }
}
