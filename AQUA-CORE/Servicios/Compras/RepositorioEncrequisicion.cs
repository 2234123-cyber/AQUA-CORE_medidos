using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.StyledXmlParser.Jsoup.Select;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;


namespace AQUA_CORE.Servicios
{

    public interface IRepositorioEncrequisicion
    {
        Task<int> CrearAsync(Encrequisicion objEncrequisicion);

        Task<IEnumerable<Encrequisicion>> ObtenerListado();


        Task ModificarAsync(Encrequisicion objEncrequisicion);
        Task<Encrequisicion> ObtenerDetalleAsync(string id);
        Task EliminarAsync(string id);


    }

    public class RepositorioEncrequisicion : IRepositorioEncrequisicion
    {
        private readonly string connectionString;

        public RepositorioEncrequisicion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Encrequisicion>> ObtenerListado()
        {
            List<Encrequisicion> listado = new List<Encrequisicion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encrequisicion"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Encrequisicion objEncrequisicion = new Encrequisicion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDRequisicion = (int)reader["IDRequisicion"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaRequiere = (DateTime)reader["FechaRequiere"],
                                    IDProveedor = (int)reader["IDProveedor"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    Observacion = (string)reader["Observacion"],
                                    Subtotal = (decimal)reader["Subtotal"],
                                    IVA = (decimal)reader["IVA"],
                                    Total = (decimal)reader["Total"],
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    Status = (string)reader["Status"],
                                    UserID = (string)reader["UserID"],
                                    TipoCambio = (decimal)reader["TipoCambio"],
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"]

                                };

                                listado.Add(objEncrequisicion);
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

        public async Task<int> CrearAsync(Encrequisicion objEncrequisicion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = @"INSERT INTO encrequisicion 
            (Fecha, FechaRequiere, IDProveedor, IDFormaPago, IDMoneda, Observacion, Subtotal, IVA, Total, IDMetodoPago, IDCondicionesPago, Status, UserID, TipoCambio, IDUsoCFDI) 
            VALUES 
            (@Value2, @Value3, @Value4, @Value5, @Value6, @Value7, @Value8, @Value9, @Value10, @Value11, @Value12, @Value13, @Value14, @Value15, @Value16);
            SELECT LAST_INSERT_ID();"; // Obtiene el ID insertado

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objEncrequisicion.Fecha);
                    insertCommand.Parameters.AddWithValue("@Value3", objEncrequisicion.FechaRequiere);
                    insertCommand.Parameters.AddWithValue("@Value4", objEncrequisicion.IDProveedor);
                    insertCommand.Parameters.AddWithValue("@Value5", objEncrequisicion.IDFormaPago);
                    insertCommand.Parameters.AddWithValue("@Value6", objEncrequisicion.IDMoneda);
                    insertCommand.Parameters.AddWithValue("@Value7", objEncrequisicion.Observacion);
                    insertCommand.Parameters.AddWithValue("@Value8", objEncrequisicion.Subtotal);
                    insertCommand.Parameters.AddWithValue("@Value9", objEncrequisicion.IVA);
                    insertCommand.Parameters.AddWithValue("@Value10", objEncrequisicion.Total);
                    insertCommand.Parameters.AddWithValue("@Value11", objEncrequisicion.IDMetodoPago);
                    insertCommand.Parameters.AddWithValue("@Value12", objEncrequisicion.IDCondicionesPago);
                    insertCommand.Parameters.AddWithValue("@Value13", objEncrequisicion.Status);
                    insertCommand.Parameters.AddWithValue("@Value14", objEncrequisicion.UserID);
                    insertCommand.Parameters.AddWithValue("@Value15", objEncrequisicion.TipoCambio);
                    insertCommand.Parameters.AddWithValue("@Value16", objEncrequisicion.IDUsoCFDI);


                    //await insertCommand.ExecuteNonQueryAsync();

                    // Ejecutar el comando y obtener el ID de la fila insertada
                    var idRequisicion = Convert.ToInt32(await insertCommand.ExecuteScalarAsync());

                    // Devolver el ID de la requisición insertada
                    return idRequisicion;
                }


            }

        }


        public async Task ModificarAsync(Encrequisicion objEncrequisicion)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE encrequisicion SET Fecha = @Value2, FechaRequiere = @Value3, IDProveedor = @Value4, IDFormaPago = @Value5, IDMoneda = @Value6, Observacion = @Value7, Subtotal = @Value8, IVA = @Value9,Total = @Value10,IDMetodoPago = @Value11,IDCondicionesPago = @Value12,Status = @Value13,UserID = @Value14,TipoCambio = @Value15,IDUsoCFDI = @Value16 WHERE IDRequisicion = @Value1 ";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value2", objEncrequisicion.Fecha);
                        updateCommand.Parameters.AddWithValue("@Value3", objEncrequisicion.FechaRequiere);
                        updateCommand.Parameters.AddWithValue("@Value4", objEncrequisicion.IDProveedor);
                        updateCommand.Parameters.AddWithValue("@Value5", objEncrequisicion.IDFormaPago);
                        updateCommand.Parameters.AddWithValue("@Value6", objEncrequisicion.IDMoneda);
                        updateCommand.Parameters.AddWithValue("@Value7", objEncrequisicion.Observacion);
                        updateCommand.Parameters.AddWithValue("@Value8", objEncrequisicion.Subtotal);
                        updateCommand.Parameters.AddWithValue("@Value9", objEncrequisicion.IVA);
                        updateCommand.Parameters.AddWithValue("@Value10", objEncrequisicion.Total);
                        updateCommand.Parameters.AddWithValue("@Value11", objEncrequisicion.IDMetodoPago);
                        updateCommand.Parameters.AddWithValue("@Value12", objEncrequisicion.IDCondicionesPago);
                        updateCommand.Parameters.AddWithValue("@Value13", objEncrequisicion.Status);
                        updateCommand.Parameters.AddWithValue("@Value14", objEncrequisicion.UserID);
                        updateCommand.Parameters.AddWithValue("@Value15", objEncrequisicion.TipoCambio);
                        updateCommand.Parameters.AddWithValue("@Value16", objEncrequisicion.IDUsoCFDI);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<Encrequisicion> ObtenerDetalleAsync(string id)
        {
            Encrequisicion EncrequisicionDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encrequisicion WHERE clave = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                EncrequisicionDetalle = new Encrequisicion

                                {
                                    IDRequisicion = (int)reader["IDRequisicion"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaRequiere = (DateTime)reader["FechaRequiere"],
                                    IDProveedor = (int)reader["IDProveedor"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    Observacion = (string)reader["Observacion"],
                                    Subtotal = (decimal)reader["Subtotal"],
                                    IVA = (decimal)reader["IVA"],
                                    Total = (decimal)reader["Total"],
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    Status = (string)reader["Status"],
                                    UserID = (string)reader["UserID"],
                                    TipoCambio = (decimal)reader["TipoCambio"],
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"]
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

            return EncrequisicionDetalle;
        }

        public async Task EliminarAsync(string id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM encrequisicion WHERE IDRequisicion = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", id);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{id}' no existe.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error al eliminar el sector: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado al eliminar el sector: {ex.Message}");
            }
        }




    }

}
