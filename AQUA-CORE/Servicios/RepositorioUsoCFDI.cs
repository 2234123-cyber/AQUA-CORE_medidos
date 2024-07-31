//REPOSITORIO COMUNIDAD
using AQUA_CORE.Models;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioUsoCFDI
    {
        Task CrearAsync(CUsocfdi objUsocfdi);
        Task<IEnumerable<CUsocfdi>> ObtenerListado();
        
        Task ModificarAsync(CUsocfdi objUsocfdi);
        Task<CUsocfdi> ObtenerDetalleAsync(int idUsocfdi);
        Task EliminarAsync(int idUsocfdi);

        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();

    }

    public class RepositorioUsoCFDI : IRepositorioUsoCFDI
    {
        private readonly string connectionString;

        public RepositorioUsoCFDI(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CUsocfdi>> ObtenerListado()
        {
            List<CUsocfdi> listado = new List<CUsocfdi>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_usocfdi"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CUsocfdi objUsocfdi = new CUsocfdi

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    ClaveCFDI = (string)reader["ClaveCFDI"],
                                    Descripcion = (string)reader["Descripcion"],

                                };

                                listado.Add(objUsocfdi);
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


        public async Task CrearAsync(CUsocfdi objUsocfdi)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO  c_usocfdi (ClaveCFDI, Descripcion) VALUES (@Value2, @Value3)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    insertCommand.Parameters.AddWithValue("@Value2", objUsocfdi.ClaveCFDI);
                    insertCommand.Parameters.AddWithValue("@Value3", objUsocfdi.Descripcion);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }


        public async Task ModificarAsync(CUsocfdi objUsocfdi)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE c_usocfdi SET ClaveCFDI = @Value2, Descripcion = @Value3 WHERE IDUsoCFDI = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objUsocfdi.IDUsoCFDI);
                        updateCommand.Parameters.AddWithValue("@Value2", objUsocfdi.ClaveCFDI);
                        updateCommand.Parameters.AddWithValue("@Value3", objUsocfdi.Descripcion);



                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<CUsocfdi> ObtenerDetalleAsync(int idUsocfdi)
        {
            CUsocfdi usocfdiDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_usocfdi WHERE IDUsoCFDI = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", idUsocfdi);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usocfdiDetalle = new CUsocfdi

                                {

                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    ClaveCFDI = (string)reader["ClaveCFDI"],
                                    Descripcion = (string)reader["Descripcion"]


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

            return usocfdiDetalle;
        }


        public async Task EliminarAsync(int idUsocfdi)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM c_usocfdi WHERE IDUsoCFDI = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", idUsocfdi);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{idUsocfdi}' no existe.");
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
