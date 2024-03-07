using AQUA_CORE.Models;
using MySqlConnector;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioSectores
    {
        Task CrearAsync(Sectores objSectores);
        Task<IEnumerable<Sectores>> ObtenerListado();
    }

    public class RepositorioSectores : IRepositorioSectores
    {
        private readonly string connectionString;

        public RepositorioSectores(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Sectores>> ObtenerListado()
        {
            List<Sectores> listado = new List<Sectores>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM sectores"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Sectores objSectores = new Sectores
                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    claveSec = (string)reader["claveSec"],
                                    descripcion = (string)reader["descripcion"],
                                    
                                };

                                listado.Add(objSectores);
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

        public async Task CrearAsync(Sectores objSectores)
        {
            try
            {


                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO sectores (claveSec, descripcion) VALUES (@Value1, @Value2)";
                    // Agregar @values según sea el caso

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        //Reemplazar con el modelo recibido de acuerdo al caso
                        insertCommand.Parameters.AddWithValue("@Value1", objSectores.claveSec);
                        insertCommand.Parameters.AddWithValue("@Value2", objSectores.descripcion);
                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }

            //Agregre una excepcion para mostrar
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear: {ex.Message}");
            }
        }
    }
}
