

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using AQUA_CORE.Models;
using Microsoft.Extensions.Configuration;
using System.Data;
using AQUA_CORE.Models.Padron;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioComposicion
    {
        Task<List<composicioncolonia>> ObtenerTodas(string colonia);
        Task<composicioncolonia> ObtenerPorId(int id);
       
        Task<List<composiciongiro>> ObtenerTodosGiros();
        Task<composiciongiro> ObtenerGiroPorId(int id);
        Task CrearGiro(composiciongiro composicion);
        Task EditarGiro(composiciongiro composicion);
        Task EliminarGiro(int id);
        Task<List<composicioncuota>> ObtenerTODO(string cuota);
        Task<IEnumerable<composicioncomunidad>> ObtenerListadoXcomunidad();
        Task<IEnumerable<composiciondiametro>> ListadoXDiametro();
        Task<IEnumerable<Composiciontarifa>> ObtenerListadoportarifa();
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
                    string query = "SELECT * FROM composicioncolonia ";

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

        public async Task<List<composicioncuota>> ObtenerTODO(string cuota)
        {
            List<composicioncuota> composiciones = new List<composicioncuota>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM composiciontcuota ";

                    using (var command = new MySqlCommand(query, connection))
                    {
                      

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                composiciones.Add(new composicioncuota
                                {
                                   
                                    cuantos = reader.GetInt32("Cuantos"),
                                    Descripcion = reader.GetString("Descripcion"),
                                    CUOTA = reader.GetString("CUOTA")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de cuotas: {ex.Message}");
            }

            return composiciones;
        }

        public async Task<IEnumerable<composicioncomunidad>> ObtenerListadoXcomunidad()
        {
            List<composicioncomunidad> listado = new List<composicioncomunidad>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM composicioncomunidad";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                listado.Add(new composicioncomunidad
                                {
                                    IDComunidad = reader.GetInt32("IDComunidad"),
                                    Comunidad = reader.GetString("Comunidad"),
                                    Cuantos = reader.GetInt64("Cuantos")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de comunidades: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<Composiciontarifa>> ObtenerListadoportarifa()
        {
            List<Composiciontarifa> listado = new List<Composiciontarifa>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM Composiciontarifa";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                listado.Add(new Composiciontarifa
                                {
                                    IDTarifa = reader.GetInt32("IDTarifa"),
                                    Tarifa = reader.GetString("Tarifa"),
                                    Cuantos = reader.GetInt64("Cuantos")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de tarifas: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<composiciondiametro>> ListadoXDiametro()
        {
            List<composiciondiametro> listado = new List<composiciondiametro>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM composiciondiametro";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                listado.Add(new composiciondiametro
                                {
                                    ID_Diametro = reader.GetInt32("ID_Diametro"),
                                    Diametro = reader.GetString("Diametro"),
                                    Cuantos = reader.GetInt64("Cuantos")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de diámetros: {ex.Message}");
            }

            return listado;
        }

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
                                    Cuantos = reader.GetString("Cuantos")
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
                    string query = "INSERT INTO composiciongiro (Giro, Cuantos) VALUES (@Giro, @Cuantos)";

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
                Console.WriteLine($"Error al crear el giro: {ex.Message}");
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
                Console.WriteLine($"Error al editar el giro: {ex.Message}");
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
                Console.WriteLine($"Error al eliminar el giro: {ex.Message}");
            }
        }

        public Task<composicioncolonia> ObtenerPorId(int id)
        {
            throw new NotImplementedException();
        }
    }
}
