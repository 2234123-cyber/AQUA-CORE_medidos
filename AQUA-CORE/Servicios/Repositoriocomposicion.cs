using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using AQUA_CORE.Models;
using System.Data;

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

        // Métodos para composiciongiro
        Task<List<composiciongiro>> ObtenerTodosGiros();
        Task<composiciongiro> ObtenerGiroPorId(int id);
        Task CrearGiro(composiciongiro composicion);
        Task EditarGiro(composiciongiro composicion);
        Task EliminarGiro(int id);
    }

    public class RepositorioComposicion : IRepositorioComposicion
    {
        private readonly string connectionString;

        public RepositorioComposicion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        // Métodos para composicioncolonia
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
                                    IDColonia = reader.GetInt32("IDColonia"),
                                    Colonia = reader.GetString("Colonia"),
                                    Cuantos = reader.GetInt32("Cuantos")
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

        public async Task Eliminar(int id)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "DELETE FROM composicioncolonia WHERE IDColonia = @Id";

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

        // Métodos para composiciongiro
        public async Task<List<composiciongiro>> ObtenerTodosGiros()
        {
            List<composiciongiro> composiciones = new List<composiciongiro>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM composiciongiro";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                composiciones.Add(new composiciongiro
                                {
                                    IDGiro = reader.GetInt32("IDGiro"),
                                    Giro = reader.GetString("Giro"),
                                    Cuantos = reader.GetString("Cuantos"),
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

            return composiciones;
        }

        public async Task<composiciongiro> ObtenerGiroPorId(int id)
        {
            composiciongiro composicion = null;

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM composiciongiro WHERE IDGiro = @Id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                composicion = new composiciongiro
                                {
                                    IDGiro = reader.GetInt32("IDGiro"),
                                    Giro = reader.GetString("Giro"),
                                    Cuantos = reader.GetString("Cuantos")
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

        public async Task CrearGiro(composiciongiro composicion)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "INSERT INTO Composicion (Giro, Cuantos) VALUES (@Giro, @Cuantos)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Giro", composicion.Giro);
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

        public async Task EditarGiro(composiciongiro composicion)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "UPDATE composiciongiro SET Giro = @Giro, Cuantos = @Cuantos WHERE IDGiro = @Id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", composicion.IDGiro);
                        command.Parameters.AddWithValue("@Giro", composicion.Giro);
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

        public async Task EliminarGiro(int id)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "DELETE FROM composiciongiro WHERE IDGiro = @Id";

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
