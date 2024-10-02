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

                string insertQuery = "INSERT INTO motivocancelaciones ( IDMovimiento, Fecha, IDConcepto, Accion,cantidad,Documento,NoDocumento,Lote,IDAlmacen,TipoOperacion,acumulado,observacion,Usuario) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9,@Value10,@Value11,@Value12,@Value13)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objmotivocancelaciones.IDMovimiento);
                    insertCommand.Parameters.AddWithValue("@Value3", objmotivocancelaciones.Fecha);
                    insertCommand.Parameters.AddWithValue("@Value4", objmotivocancelaciones.IDConcepto);
                    insertCommand.Parameters.AddWithValue("@Value5", objmotivocancelaciones.cantidad);
                    insertCommand.Parameters.AddWithValue("@Value6", objmotivocancelaciones.Documento);
                    insertCommand.Parameters.AddWithValue("@Value7", objmotivocancelaciones.NoDocumento);
                    insertCommand.Parameters.AddWithValue("@Value8", objmotivocancelaciones.Lote);
                    insertCommand.Parameters.AddWithValue("@Value9", objmotivocancelaciones.IDAlmacen);
                    insertCommand.Parameters.AddWithValue("@Value10", objmotivocancelaciones.TipoOperacion);
                    insertCommand.Parameters.AddWithValue("@Value11", objmotivocancelaciones.acumulado);
                    insertCommand.Parameters.AddWithValue("@Value12", objmotivocancelaciones.observacion);
                    insertCommand.Parameters.AddWithValue("@Value13", objmotivocancelaciones.Usuario);
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }




    }

}



