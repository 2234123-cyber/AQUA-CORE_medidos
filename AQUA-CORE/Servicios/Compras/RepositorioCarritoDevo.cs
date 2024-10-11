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


    public interface IRepositorioCarritoDevo
    {
        Task CrearAsync(carritodevolucion carritodevolucion);
        Task<IEnumerable<carritodevolucion>> ObtenerListado();

        Task<IEnumerable<carritodevolucion>> ObtenerListado(string usuario);

        Task<IEnumerable<vcarritodevolucion>> ObtenerListadoV(string usuario);

        Task EliminarAsync(int id);

        Task<carritodevolucion> ObtenerDetalleCarritoRe(string usuario, int iddetexterna);
    }

    public class RepositorioCarritoDevo : IRepositorioCarritoDevo
    {

        private readonly string connectionString;

        public RepositorioCarritoDevo(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<carritodevolucion>> ObtenerListado()
        {
            List<carritodevolucion> listado = new List<carritodevolucion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM carritodevolucion"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                carritodevolucion objrecepcion = new carritodevolucion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDCarrito = (int)reader["IDCarrito"],
                                    IDdevo = (int)reader["IDdevo"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = (decimal)reader["Cantidad"],
                                    Costo = (decimal)reader["Costo"],
                                    Importe = (decimal)reader["Importe"],
                                    Nota = (string)reader["Nota"],
                                    Usuario = (string)reader["Usuario"],
                                    IDDetExterna = (int)reader["IDDetExterna"]


                                };

                                listado.Add(objrecepcion);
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

        public async Task CrearAsync(carritodevolucion carritodevolucion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO carritodevolucion (IDdevo, IDConcepto, Cantidad,Costo,Importe,Nota,Usuario,IDDetExterna) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso


                    insertCommand.Parameters.AddWithValue("@Value2", carritodevolucion.IDdevo);
                    insertCommand.Parameters.AddWithValue("@Value3", carritodevolucion.IDConcepto);
                    insertCommand.Parameters.AddWithValue("@Value4", carritodevolucion.Cantidad);
                    insertCommand.Parameters.AddWithValue("@Value5", carritodevolucion.Costo);
                    insertCommand.Parameters.AddWithValue("@Value6", carritodevolucion.Importe);
                    insertCommand.Parameters.AddWithValue("@Value7", carritodevolucion.Nota);
                    insertCommand.Parameters.AddWithValue("@Value8", carritodevolucion.Usuario);
                    insertCommand.Parameters.AddWithValue("@Value9", carritodevolucion.IDDetExterna);

                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }



        public async Task<IEnumerable<carritodevolucion>> ObtenerListado(string usuario)
        {
            List<carritodevolucion> listado = new List<carritodevolucion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM carritodevolucion where usuario='" + usuario + "'"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                carritodevolucion objConceptos = new carritodevolucion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDCarrito = (int)reader["IDCarrito"],
                                    IDdevo = (int)reader["IDdevo"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = (decimal)reader["Cantidad"],
                                    Costo = (decimal)reader["Costo"],
                                    Importe = (decimal)reader["Importe"],
                                    Nota = (string)reader["Nota"],
                                    Usuario = (string)reader["Usuario"],
                                    IDDetExterna = (int)reader["IDDetExterna"],

                                };

                                listado.Add(objConceptos);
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




        public async Task<IEnumerable<vcarritodevolucion>> ObtenerListadoV(string usuario)
        {
            List<vcarritodevolucion> listado = new List<vcarritodevolucion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vcarritodevolucion where usuario='" + usuario + "'"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vcarritodevolucion objConceptos = new vcarritodevolucion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    idcarrito = (int)reader["idcarrito"],
                                    iddevo = (int)reader["iddevo"],
                                    concepto = (string)reader["concepto"],
                                    usuario = (string)reader["usuario"],
                                    importe = reader.GetDecimal(reader.GetOrdinal("importe")),
                                    cantidad = reader.GetDecimal(reader.GetOrdinal("cantidad")),
                                    costo = reader.GetDecimal(reader.GetOrdinal("Costo")),
                                    nota = (string)reader["nota"]



                                };

                                listado.Add(objConceptos);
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



        public async Task EliminarAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM carritodevolucion WHERE IDCarrito = @Value1";
                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", id);
                        await deleteCommand.ExecuteNonQueryAsync(); // Ejecuta el comando de eliminación
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error al eliminar el carrito: {ex.Message}");
                throw; // Lanza la excepción para manejarla en el controlador
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
                throw;
            }
        }




        public async Task<carritodevolucion> ObtenerDetalleCarritoRe(string usuario, int iddetexterna)
        {
            carritodevolucion CarritoCDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM carritodevolucion WHERE usuario = @Value1 and iddetexterna=@Value2";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", usuario);
                        selectCommand.Parameters.AddWithValue("@Value2", iddetexterna);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                CarritoCDetalle = new carritodevolucion

                                {
                                    IDCarrito = (int)reader["IDCarrito"],
                                    Usuario = (string)reader["Usuario"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = reader.GetDecimal(reader.GetOrdinal("Cantidad")),
                                    Costo = reader.GetDecimal(reader.GetOrdinal("Costo")),
                                    Nota = (string)reader["Nota"]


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

            return CarritoCDetalle;
        }



    }
}
