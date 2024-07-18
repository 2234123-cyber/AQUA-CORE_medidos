using AQUA_CORE.Models;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioRubros
    {
        Task CrearAsync(CRubros objRubros);
        Task<IEnumerable<CRubros>> ObtenerListado();

        Task ModificarAsync(CRubros objAlgoritmos);
        Task<CRubros> ObtenerDetalleAsync(string idRubros);
        Task EliminarAsync(string id);

        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();

    }

    public class RepositorioRubro : IRepositorioRubros
    {
        private readonly string connectionString;

        public RepositorioRubro(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CRubros>> ObtenerListado()
        {
            List<CRubros> listado = new List<CRubros>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM db_a8c8a1_aquan6.c_rubros"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CRubros objRubros = new CRubros

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    id_Rubros = (string)reader["id_Rubros"],
                                    Descripcion = (string)reader["Descripcion"],
                                    Sistema = (bool)reader["Sistema"],
                                  

                                };

                                listado.Add(objRubros);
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

        public async Task CrearAsync(CRubros objRubros)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO db_a8c8a1_aquan6.c_rubros (id_Rubros, Descripcion, Sistema) VALUES (@Value1, @Value2, @Value3)";
                    // Agregar @values según sea el caso

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        // Reemplazar con el modelo recibido de acuerdo al caso
                        insertCommand.Parameters.AddWithValue("@Value1", objRubros.id_Rubros);
                        insertCommand.Parameters.AddWithValue("@Value2", objRubros.Descripcion);
                        insertCommand.Parameters.AddWithValue("@Value3", objRubros.Sistema);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear Rubro: {ex.Message}");
                throw;
            }
        }


        public async Task ModificarAsync(CRubros objRubros)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE db_a8c8a1_aquan6.c_rubros SET Descripcion = @Value2, Sistema = @Value3 WHERE id_Rubro = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objRubros.id_Rubros);
                        updateCommand.Parameters.AddWithValue("@Value2", objRubros.Descripcion);
                        updateCommand.Parameters.AddWithValue("@Value3", objRubros.Sistema);
                       

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<CRubros> ObtenerDetalleAsync(string idRubro)
        {
            CRubros algoritmoDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM db_a8c8a1_aquan6.c_rubros WHERE id_Rubros = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", idRubro);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                algoritmoDetalle = new CRubros

                                {

                                    id_Rubros = (string)reader["id_Rubros"],
                                    Descripcion = (string)reader["Descrip"],
                                    Sistema = reader["Sistema"] != DBNull.Value && (bool)reader["Sistema"]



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

        public async Task EliminarAsync(string id_Rubros)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM db_a8c8a1_aquan6.c_rubros WHERE id_Rubros = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", id_Rubros);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{id_Rubros}' no existe.");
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


        public async Task<byte[]> ObtenerLogotipoEmpresaAsync()
        {
            byte[] logotipo = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT Logo_Empresa FROM empresa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                logotipo = (byte[])reader["Logo_Empresa"];
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el logotipo de la empresa: {ex.Message}");
            }

            return logotipo;
        }


        // Agregar una nueva función en el servicio para obtener el nombre de la empresa
        public async Task<string> ObtenerNombreEmpresaAsync()
        {
            string nombreEmpresa = null;

            try
            {
                Console.WriteLine("Intentando obtener el nombre de la empresa...");

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    Console.WriteLine("Conexión abierta.");

                    string selectQuery = "SELECT Nombre_Empresa FROM empresa ";
                    Console.WriteLine("Query SQL: " + selectQuery);

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                nombreEmpresa = reader.GetString("Nombre_Empresa");
                                Console.WriteLine("Nombre de empresa obtenido: " + nombreEmpresa);
                            }
                            else
                            {
                                Console.WriteLine("No se encontraron filas en el resultado.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el nombre de la empresa: {ex.Message}");
            }

            return nombreEmpresa;
        }





    }

}



