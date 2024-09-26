using AQUA_CORE.Models;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using Document = iText.Layout.Document;



namespace AQUA_CORE.Servicios.Compras
{

    public interface IRepositorioMovimientosKardex
    {
        
        Task<IEnumerable<MovimientosKardex>> ObtenerListado();

       
    }

    public class RepositorioMovimientosKardex : IRepositorioMovimientosKardex
    {

        private readonly string connectionString;

        public RepositorioMovimientosKardex(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<MovimientosKardex>> ObtenerListado()
        {
            List<MovimientosKardex> listado = new List<MovimientosKardex>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM MovimientosKardex"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                MovimientosKardex objMovimientosKardex = new MovimientosKardex

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDMovimiento = (int)reader["IDMovimiento"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Accion = (string)reader["Accion"],
                                    cantidad = (decimal)reader["cantidad"],
                                    Documento = (string)reader["Documento"],
                                    NoDocumento = (int)reader["NoDocumento"],
                                    Lote = (string)reader["Lote"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    TipoOperacion = (string)reader["TipoOperacion"],
                                    acumulado = (decimal)reader["acumulado"],
                                    observacion = (string)reader["observacion"],
                                    Usuario = (string)reader["Usuario"]

                                };

                                listado.Add(objMovimientosKardex);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
            }

            return listado;
        }

    }
}
