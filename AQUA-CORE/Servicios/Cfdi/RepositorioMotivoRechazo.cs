using AQUA_CORE.Models;
using AQUA_CORE.Models.caja;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios.Cfdi
{

    public interface IRepositorioMotivosRechazo
    {
        Task CrearAsync(motivosrechazo objmotivosrechazo);
        Task<IEnumerable<motivosrechazo>> ObtenerListado();

        Task<motivosrechazo> ObtenerDetalleAsync(string idmotivosrechazo);

       

    }

    public class RepositorioMotivoRechazo : IRepositorioMotivosRechazo
    {
        private readonly string connectionString;

        public RepositorioMotivoRechazo(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }



        public async Task<IEnumerable<motivosrechazo>> ObtenerListado()
        {
            List<motivosrechazo> listado = new List<motivosrechazo>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM motivosrechazo"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                motivosrechazo objAlgoritmos = new motivosrechazo

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDMotivo = (int)reader["IDMotivo"],
                                    IDFactura = (int)reader["IDFactura"],
                                    MotivoRechazo = (string)reader["MotivoRechazo"],
                                    FechaRechazo = (DateTime)reader["FechaRechazo"]
                                };

                                listado.Add(objAlgoritmos);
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

        public async Task CrearAsync(motivosrechazo objmotivosrechazo)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO motivosrechazo ( IDFactura, MotivoRechazo, FechaRechazo) VALUES ( @Value2, @Value3, @Value4)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objmotivosrechazo.IDFactura);
                    insertCommand.Parameters.AddWithValue("@Value3", objmotivosrechazo.MotivoRechazo);
                    insertCommand.Parameters.AddWithValue("@Value4", objmotivosrechazo.FechaRechazo);
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }


        public async Task<motivosrechazo> ObtenerDetalleAsync(string idmotivosrechazo)
        {
            motivosrechazo algoritmoDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM motivosrechazo WHERE IDMotivo = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", idmotivosrechazo);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                algoritmoDetalle = new motivosrechazo

                                {
                                    IDMotivo = (int)reader["IDMotivo"],
                                    IDFactura = (int)reader["IDFactura"],
                                    MotivoRechazo = (string)reader["MotivoRechazo"],
                                    FechaRechazo = (DateTime)reader["FechaRechazo"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de ruta: {ex.Message}");
            }

            return algoritmoDetalle;
        }


    }
}
