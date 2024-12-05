using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using AQUA_CORE.Models;
using System.Data;
using iText.StyledXmlParser.Jsoup.Select;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioComposicion
    {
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
                                   
                                    IDColonia = reader.GetInt32("IDColonia"),  // Asegúrate de que la columna se llama "IDColonia"
                                    Colonia = reader.GetString("Colonia"),
                                    Cuantos = reader.GetInt32("Cuantos") // Verifica que "Composicion" es el nombre correcto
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

        public async Task<composicioncolonia> ObtenerPorId(int id)
        {
            composicioncolonia composicion = null;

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
                            if (await reader.ReadAsync())
                            {
                                composicion = new composicioncolonia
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
                Console.WriteLine($"Error: {ex.Message}");
            }

            return composicion;
        }

        public async Task Crear(composicioncolonia composicion)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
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
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public async Task Editar(composicioncolonia composicion)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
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
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public async Task Eliminar(int id)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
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
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
