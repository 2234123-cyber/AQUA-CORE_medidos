using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using AQUA_CORE.Models.solicitudes;
using AQUA_CORE.ViewsModels;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.StyledXmlParser.Jsoup.Select;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios.Compras
{

    public interface IRepositorioOrdenCompraRequisicion
    {
        Task<int> CrearAsync(ordencomprarequisicion objordencompra);
        Task<IEnumerable<ordencomprarequisicion>> ObtenerListado();

    }



    public class RepositorioOrdenCompraRequisicion : IRepositorioOrdenCompraRequisicion
    {
        private readonly string connectionString;

        public RepositorioOrdenCompraRequisicion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }




        public async Task<IEnumerable<ordencomprarequisicion>> ObtenerListado()
        {
            List<ordencomprarequisicion> listado = new List<ordencomprarequisicion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM ordencomprarequisicion"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                ordencomprarequisicion objencordencompra = new ordencomprarequisicion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDOrdenCompra = (int)reader["IDOrdenCompra"],
                                    IDRequisicion = (int)reader["IDRequisicion"]
                                   
                                };

                                listado.Add(objencordencompra);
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

        public async Task<int> CrearAsync(ordencomprarequisicion objordencompra)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = @"INSERT INTO ordencomprarequisicion ( IDOrdenCompra, IDRequisicion) 
                VALUES ( @Value2, @Value3);
                SELECT LAST_INSERT_ID(); ";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objordencompra.IDOrdenCompra);
                    insertCommand.Parameters.AddWithValue("@Value3", objordencompra.IDRequisicion);
                                   


                    //await insertCommand.ExecuteNonQueryAsync();

                    // Ejecutar el comando y obtener el ID de la fila insertada
                    var IDOrdenCompra = Convert.ToInt32(await insertCommand.ExecuteScalarAsync());

                    // Devolver el ID de la requisición insertada
                    return IDOrdenCompra;
                }


            }

        }



       
    }
}
