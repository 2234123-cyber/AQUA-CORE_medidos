using AQUA_CORE.Models;
using MySql.Data.MySqlClient;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioEstados
    {
        Task CrearAsync(CEstado objEstado);
        Task<IEnumerable<CEstado>> ObtenerListado();
        Task<CEstado> ObtenerDetalleAsync(string id);

        Task ModificarAsync(CEstado objEstado);

        Task EliminarAsync(string id);

        //Task<byte[]> ObtenerLogotipoEmpresaAsync();
        //Task<string> ObtenerNombreEmpresaAsync();

    }

    public class RepositorioEstados : IRepositorioEstados
    {
        private readonly string connectionString;

        public RepositorioEstados(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CEstado>> ObtenerListado()
        {
            List<CEstado> listado = new List<CEstado>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_estados"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CEstado objEstado = new CEstado

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDEstado = (int)reader["IDEstado"],
                                    c_estado = (string)reader["c_estado"],
                                    Estado = (string)reader["Estado"],
                                    IDPais = (int)reader["IDPais"]
                                  


                                };

                                listado.Add(objEstado);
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

        public async Task CrearAsync(CEstado objEstado)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO c_estados (c_estado, Estado, IDPais) VALUES (@Value2, @Value3, @Value4)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    insertCommand.Parameters.AddWithValue("@Value2", objEstado.c_estado);
                    insertCommand.Parameters.AddWithValue("@Value3", objEstado.Estado);
                    insertCommand.Parameters.AddWithValue("@Value4", objEstado.IDPais);
                    

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarAsync(CEstado objEstado)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE c_estados SET c_estado = @Value2, Estado = @Value3, IDPais = @Value4 WHERE IDEstado = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Value1", objEstado.IDEstado);
                        updateCommand.Parameters.AddWithValue("@Value2", objEstado.c_estado);
                        updateCommand.Parameters.AddWithValue("@Value3", objEstado.Estado);
                        updateCommand.Parameters.AddWithValue("@Value4", objEstado.IDPais);
                        


                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }




        public async Task<CEstado> ObtenerDetalleAsync(string id)
        {
            CEstado Estadodetalle = new CEstado();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  c_estados WHERE IDEstado = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                Estadodetalle = new CEstado

                                {
                                    IDEstado = (int)reader["IDEstado"],
                                    c_estado = (string)reader["c_estado"],
                                    Estado = (string)reader["Estado"],
                                    IDPais = (int)reader["IDPais"]
                                   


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

            return Estadodetalle;
        }

        public async Task EliminarAsync(string id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM c_estados WHERE IDEstado = @Value1";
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