using AQUA_CORE.Models;
using MySqlConnector;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioFuentesAbastecimiento
    {
        Task CrearAsync(FuentesAbastecimiento objFuentesAbastecimiento);
        Task<IEnumerable<FuentesAbastecimiento>> ObtenerListado();

    }

    public class RepositorioFuentesAbastecimiento : IRepositorioFuentesAbastecimiento
    {
        private readonly string connectionString;

        public RepositorioFuentesAbastecimiento(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<FuentesAbastecimiento>> ObtenerListado()
        {
            List<FuentesAbastecimiento> listado = new List<FuentesAbastecimiento>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM fuentesbastecimiento"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                FuentesAbastecimiento objFuentesAbastecimiento = new FuentesAbastecimiento
                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    id_fuente = (string)reader["id_fuente"],
                                    NombreFuenteAbastecimiento = (string)reader["NombreFuenteAbastecimiento"],
                                    MetrosCubicos = (string)reader["MetrosCubicos"],

                                };

                                listado.Add(objFuentesAbastecimiento);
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

        public async Task CrearAsync(FuentesAbastecimiento objFuentesAbastecimiento)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO FUENTESABASTECIMIENTO (id_fuente, NombreFuentesAbastecimiento, MetrosCubicos) VALUES (@Value1, @Value2, @Value3)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    insertCommand.Parameters.AddWithValue("@Value1", objFuentesAbastecimiento.id_fuente);
                    insertCommand.Parameters.AddWithValue("@Value2", objFuentesAbastecimiento.NombreFuenteAbastecimiento);
                    insertCommand.Parameters.AddWithValue("@Value3", objFuentesAbastecimiento.MetrosCubicos);
                 
                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }
    }

}




