using AQUA_CORE.Models;
using AQUA_CORE.Models.Padron;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioComposicion
    {
        // Métodos para composicioncolonia
        Task<List<composicioncolonia>> ObtenerTodas(string colonia);
        Task<composicioncolonia> ObtenerPorId(int id);
        Task Crear(composicioncolonia composicion);
        Task Editar(composicioncolonia composicion);
        Task Eliminar(int id);
    }

    public class RepositorioComposicion : IRepositorioComposicion
    {

        private readonly string connectionString;

        public RepositorioComposicion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<List<composicioncolonia>> ObtenerTodas(string colonia)
        {
            List<composicioncolonia> composiciones = new List<composicioncolonia>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM composicioncolonia";

                    using (var command = new MySqlCommand(query, connection))
                    {
                     
                        command.Parameters.AddWithValue("@Colonia", colonia);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                composiciones.Add(new composicioncolonia
                                {
                                    IDColonia = reader.GetInt32("IDColonia"),
                                    Colonia = reader.GetString("Colonia"),
                                    Cuantos = reader.GetInt32("Cuantos")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
             
                Console.WriteLine($"Error: {ex.Message}");
            
            }

            // Agrega más detalles en el log si es necesario
            Console.WriteLine($"Se encontraron {composiciones.Count} composiciones.");

            return composiciones;
        }
        public async Task<List<composicioncuota>> ObtenerTODO(string cuota)
        {
            List<composicioncuota> composiciones = new List<composicioncuota>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM composicioncolonia WHERE IDColonia = @Id";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                composiciones.Add(new composicioncuota
                                {
                                    IDColonia = reader.GetInt32("Id"),
                                    Colonia = reader.GetString("Colonia"),
                                    Cuantos = reader.GetInt32("Composicion")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de usuarios: {ex.Message}");
            }

            return composiciones;
        }
        public async Task<IEnumerable<composicioncomunidad>> ObtenerListadoXcomunidad()
        {
            List<composicioncomunidad> listado = new List<composicioncomunidad>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "INSERT INTO composicioncolonia (Colonia, Cuantos) VALUES (@Colonia, @Cuantos)";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Colonia", composicion.Colonia);
                        command.Parameters.AddWithValue("@Cuantos", composicion.Cuantos);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de usuarios: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<Composiciontarifa>> ObtenerListadoportarifa()
        {
            List<Composiciontarifa> listado = new List<Composiciontarifa>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "UPDATE composicioncolonia SET Colonia = @Colonia, Cuantos = @Cuantos WHERE IDColonia = @Id";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", composicion.IDColonia);
                        command.Parameters.AddWithValue("@Colonia", composicion.Colonia);
                        command.Parameters.AddWithValue("@Composicion", composicion.Cuantos);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de usuarios: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<composiciondiametro>> ListadoXDiametro()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "DELETE FROM composicioncolonia WHERE Id = @Id";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de usuarios: {ex.Message}");
            }

            return listado;
        }


    }
}