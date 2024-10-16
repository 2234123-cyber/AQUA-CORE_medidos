using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios.Compras
{

    public interface IRepositorioMotivoCancelaciones
    {
        Task CrearAsync(motivocancelaciones objmotivocancelaciones);
        Task<IEnumerable<motivocancelaciones>> ObtenerListado();

  

  
    }

    public class RepositorioMotivoCancelaciones : IRepositorioMotivoCancelaciones
    {
        private readonly string connectionString;

        public RepositorioMotivoCancelaciones(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<motivocancelaciones>> ObtenerListado()
        {
            List<motivocancelaciones> listado = new List<motivocancelaciones>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM motivocancelaciones"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                motivocancelaciones objAlgoritmos = new motivocancelaciones

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    idmotivo = (int)reader["idmotivo"],
                                    iddocumento = (int)reader["iddocumento"],
                                    documento = (string)reader["documento"],
                                   
                                    motivo = (string)reader["motivo"],
                                    usuario = (string)reader["usuario"],
                                    fecha = (DateTime)reader["fecha"],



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

        public async Task CrearAsync(motivocancelaciones objmotivocancelaciones)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO motivocancelaciones (iddocumento, documento, motivo,usuario,fecha) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objmotivocancelaciones.iddocumento);
                    insertCommand.Parameters.AddWithValue("@Value3", objmotivocancelaciones.documento);
                    insertCommand.Parameters.AddWithValue("@Value4", objmotivocancelaciones.motivo);
                    insertCommand.Parameters.AddWithValue("@Value5", objmotivocancelaciones.usuario);
                    insertCommand.Parameters.AddWithValue("@Value6", objmotivocancelaciones.fecha);
                  
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }



    }

}



