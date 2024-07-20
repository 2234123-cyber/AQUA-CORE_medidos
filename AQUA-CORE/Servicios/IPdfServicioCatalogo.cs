namespace AQUA_CORE.Servicios
{
    public interface IPdfServicioCatalogo
    {

        Task<byte[]> CreatePdfAsyncItext7<T>(List<T> data);


    }
}
