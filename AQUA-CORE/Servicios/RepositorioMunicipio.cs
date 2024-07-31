using AQUA_CORE.Models;
using MySql.Data.MySqlClient;
using System.Data;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioMunicipio
    {
        Task CrearAsync(CMunicipio objMunicipio);
        Task<IEnumerable<CMunicipio>> ObtenerListado();
        Task<IEnumerable<vista_municipio>> ObtenerListadoV();

        Task<CMunicipio> ObtenerDetalleAsync(int id);
        Task ModificarAsync(CMunicipio objMunicipio);
        Task EliminarAsync(int IDMunicipio);

        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
    }

    public class RepositorioMunicipio : IRepositorioMunicipio
    {
        private readonly string connectionString;

        public RepositorioMunicipio(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CMunicipio>> ObtenerListado()
        {
            List<CMunicipio> listado = new List<CMunicipio>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_municipio"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CMunicipio objAlgoritmos = new CMunicipio

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    C_Municipio = (string)reader["C_Municipio"],
                                    C_Estado = (string)reader["C_Estado"],
                                    Descripcion = (string)reader["Descripcion"]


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


        public async Task<IEnumerable<vista_municipio>> ObtenerListadoV()
        {
            List<vista_municipio> listado = new List<vista_municipio>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vista_municipio"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vista_municipio objmunicipio = new vista_municipio

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    C_Municipio = (string)reader["C_Municipio"],
                                    Estado = (string)reader["Estado"],
                                    Descripcion = (string)reader["Descripcion"]

                                };

                                listado.Add(objmunicipio);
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


        public async Task CrearAsync(CMunicipio objMunicipio)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO c_municipio (IDMunicipio, C_Municipio,C_Estado,Descripcion) VALUES (@Value1,@Value2, @Value3,@Value4)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    insertCommand.Parameters.AddWithValue("@Value1", objMunicipio.IDMunicipio);
                    insertCommand.Parameters.AddWithValue("@Value2", objMunicipio.C_Municipio);
                    insertCommand.Parameters.AddWithValue("@Value3", objMunicipio.C_Estado);
                    insertCommand.Parameters.AddWithValue("@Value4", objMunicipio.Descripcion);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarAsync(CMunicipio objMunicipio)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE c_municipio SET C_Municipio = @Value2, C_Estado = @Value3,Descripcion = @Value4 WHERE IDMunicipio = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objMunicipio.IDMunicipio);
                        updateCommand.Parameters.AddWithValue("@Value2", objMunicipio.C_Municipio);
                        updateCommand.Parameters.AddWithValue("@Value3", objMunicipio.C_Estado);
                        updateCommand.Parameters.AddWithValue("@Value4", objMunicipio.Descripcion);


                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }



        public async Task<CMunicipio> ObtenerDetalleAsync(int id)
        {
            CMunicipio TipoConceptoDetalle = new CMunicipio();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  c_municipio WHERE IDMunicipio = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                TipoConceptoDetalle = new CMunicipio

                                {

                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    C_Municipio = (string)reader["C_Municipio"],
                                    C_Estado = (string)reader["C_Estado"],
                                    Descripcion = (string)reader["Descripcion"]

                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalles de Tipo Concepto: {ex.Message}");
                throw;
            }

            return TipoConceptoDetalle;
        }

        public async Task EliminarAsync(int IDMunicipio)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM  c_municipio WHERE IDMunicipio = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", IDMunicipio);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{IDMunicipio}' no existe.");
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


