using AQUA_CORE.Models;
using MySqlConnector;
using Region = AQUA_CORE.Models.Region;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioRegion
    {
        Task CrearAsync(Region objRegion);
        Task<IEnumerable<Region>> ObtenerListado();
    }
    public class RepositorioRegion : IRepositorioRegion
    {
        private readonly string connectionString;

        public RepositorioRegion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Region>> ObtenerListado()
        {
            List<Region> listado = new List<Region>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM REGION"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Region objRegion = new Region
                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    idRegion = (string)reader["id_region"],
                                    NombreRegion = (string)reader["Region"],
                                    N_Usuarios = (double)reader["N_Usuarios"],
                                    

                                };

                                listado.Add(objRegion);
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

        public async Task CrearAsync(Region objRegion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO REGION (id_region, Region, N_Usuarios) VALUES (@Value1, @Value2, @Value3)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    insertCommand.Parameters.AddWithValue("@Value1", objRegion.idRegion);
                    insertCommand.Parameters.AddWithValue("@Value2", objRegion.NombreRegion);
                    insertCommand.Parameters.AddWithValue("@Value3", objRegion.N_Usuarios);
                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }



    }
}
