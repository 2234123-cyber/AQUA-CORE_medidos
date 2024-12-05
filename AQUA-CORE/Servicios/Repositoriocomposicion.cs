<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using AQUA_CORE.Models;
using System.Data;
=======
﻿using AQUA_CORE.Models;
using AQUA_CORE.Models.Padron;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
>>>>>>> 7d2cd26b61b7d9ee8aa7613be9c4745ca27f1eac

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioComposicion
    {
        // Métodos para composicioncolonia
        Task<List<composicioncolonia>> ObtenerTodas(string colonia);
<<<<<<< HEAD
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
=======
        Task<List<composicioncuota>> ObtenerTODO(string cuota);
        Task<IEnumerable<composicioncomunidad>> ObtenerListadoXcomunidad();

        Task<IEnumerable<composiciondiametro>> ListadoXDiametro();

        Task<IEnumerable<Composiciontarifa>> ObtenerListadoportarifa();

>>>>>>> 7d2cd26b61b7d9ee8aa7613be9c4745ca27f1eac
    }

    public class RepositorioComposicion : IRepositorioComposicion
    {

        private readonly string connectionString;

        public RepositorioComposicion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }
<<<<<<< HEAD

        // Métodos para composicioncolonia
=======
>>>>>>> 7d2cd26b61b7d9ee8aa7613be9c4745ca27f1eac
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
<<<<<<< HEAD
                        command.Parameters.AddWithValue("@Colonia", colonia);
=======
                        command.Parameters.Add("@Colonia", MySqlDbType.VarChar).Value = colonia;
>>>>>>> 7d2cd26b61b7d9ee8aa7613be9c4745ca27f1eac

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
<<<<<<< HEAD
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine($"Se encontraron {composiciones.Count} composiciones.");
=======
                Console.WriteLine($"Error al obtener el listado de usuarios: {ex.Message}");
            }

>>>>>>> 7d2cd26b61b7d9ee8aa7613be9c4745ca27f1eac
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
<<<<<<< HEAD
                    string query = "SELECT * FROM composicioncolonia WHERE IDColonia = @Id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
=======
                    string query = "SELECT * FROM composiciontcuota";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.Add("@CUOTA", MySqlDbType.VarChar).Value = cuota;
>>>>>>> 7d2cd26b61b7d9ee8aa7613be9c4745ca27f1eac

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                composiciones.Add(new composicioncuota
                                {
<<<<<<< HEAD
                                    IDColonia = reader.GetInt32("IDColonia"),
                                    Colonia = reader.GetString("Colonia"),
                                    Cuantos = reader.GetInt32("Cuantos")
                                };
=======
                                    Descripcion = reader.GetString("Descripcion"),
                                    CUOTA = reader.GetString("CUOTA"),
                                    cuantos = reader.GetInt32("cuantos")
                                });
>>>>>>> 7d2cd26b61b7d9ee8aa7613be9c4745ca27f1eac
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
<<<<<<< HEAD
                    string query = "INSERT INTO composicioncolonia (Colonia, Cuantos) VALUES (@Colonia, @Cuantos)";

                    using (var command = new MySqlCommand(query, connection))
=======
                    string selectQuery = "SELECT * FROM composicioncomunidad";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
>>>>>>> 7d2cd26b61b7d9ee8aa7613be9c4745ca27f1eac
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var objUsuario = new composicioncomunidad
                                {
                                    IDComunidad = (int)reader["IDComunidad"],
                                    Comunidad = (string)reader["Comunidad"],

                                    Cuantos = (long)reader["Cuantos"]

                                };
                                listado.Add(objUsuario);
                            }
                        }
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
<<<<<<< HEAD
                    string query = "UPDATE composicioncolonia SET Colonia = @Colonia, Cuantos = @Cuantos WHERE IDColonia = @Id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", composicion.IDColonia);
                        command.Parameters.AddWithValue("@Colonia", composicion.Colonia);
                        command.Parameters.AddWithValue("@Cuantos", composicion.Cuantos);
                        await command.ExecuteNonQueryAsync();
=======
                    string selectQuery = "SELECT * FROM Composiciontarifa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var objUsuario = new Composiciontarifa
                                {
                                    IDTarifa = (int)reader["IDTarifa"],
                                    Tarifa = (string)reader["Tarifa"],

                                    Cuantos = (long)reader["Cuantos"]

                                };
                                listado.Add(objUsuario);
                            }
                        }
>>>>>>> 7d2cd26b61b7d9ee8aa7613be9c4745ca27f1eac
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
            List<composiciondiametro> listado = new List<composiciondiametro>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
<<<<<<< HEAD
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
=======
                    string selectQuery = "SELECT * FROM composiciondiametro";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
>>>>>>> 7d2cd26b61b7d9ee8aa7613be9c4745ca27f1eac
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var objUsuario = new composiciondiametro
                                {
                                    ID_Diametro = (int)reader["ID_Diametro"],
                                    Diametro = (string)reader["Diametro"],

                                    Cuantos = (long)reader["Cuantos"]

                                };
                                listado.Add(objUsuario);
                            }
                        }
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