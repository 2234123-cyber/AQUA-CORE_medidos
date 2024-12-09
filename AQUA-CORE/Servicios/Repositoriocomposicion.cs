<<<<<<< HEAD
﻿using AQUA_CORE.Models;
using AQUA_CORE.Models.Padron;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
=======
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using AQUA_CORE.Models;
using Microsoft.Extensions.Configuration;
using System.Data;
using AQUA_CORE.Models.Padron;
>>>>>>> 32b693dcd2805fb6b2ec54477cf5d9064f742a43

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioComposicion
    {
        Task<List<composicioncolonia>> ObtenerTodas(string colonia);
        Task<composicioncolonia> ObtenerPorId(int id);
<<<<<<< HEAD
        Task Crear(composicioncolonia composicion);
        Task Editar(composicioncolonia composicion);
        Task Eliminar(int id);
=======
        Task<List<composiciongiro>> ObtenerTodosGiros();
        Task<composiciongiro> ObtenerGiroPorId(int id);
        Task CrearGiro(composiciongiro composicion);
        Task EditarGiro(composiciongiro composicion);
        Task EliminarGiro(int id);
        Task<List<composicioncuota>> ObtenerTODO(string cuota);
        Task<IEnumerable<composicioncomunidad>> ObtenerListadoXcomunidad();
        Task<IEnumerable<composiciondiametro>> ListadoXDiametro();
        Task<IEnumerable<Composiciontarifa>> ObtenerListadoportarifa();
>>>>>>> 32b693dcd2805fb6b2ec54477cf5d9064f742a43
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
<<<<<<< HEAD
                     
                        command.Parameters.AddWithValue("@Colonia", colonia);

=======
                        command.Parameters.AddWithValue("@Colonia", colonia);
>>>>>>> 32b693dcd2805fb6b2ec54477cf5d9064f742a43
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
             
=======
>>>>>>> 32b693dcd2805fb6b2ec54477cf5d9064f742a43
                Console.WriteLine($"Error: {ex.Message}");
            
            }

<<<<<<< HEAD
            // Agrega más detalles en el log si es necesario
            Console.WriteLine($"Se encontraron {composiciones.Count} composiciones.");

=======
>>>>>>> 32b693dcd2805fb6b2ec54477cf5d9064f742a43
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
                    string query = "SELECT * FROM composiciontcuota ";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.Add("@CUOTA", MySqlDbType.VarChar).Value = cuota;
>>>>>>> 32b693dcd2805fb6b2ec54477cf5d9064f742a43
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                composiciones.Add(new composicioncuota
                                {
<<<<<<< HEAD
                                    IDColonia = reader.GetInt32("Id"),
                                    Colonia = reader.GetString("Colonia"),
                                    Cuantos = reader.GetInt32("Composicion")
                                };
=======
                                    Descripcion = reader.GetString("Descripcion"),
                                    CUOTA = reader.GetString("CUOTA"),
                                    cuantos = reader.GetInt32("cuantos")
                                });
>>>>>>> 32b693dcd2805fb6b2ec54477cf5d9064f742a43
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
<<<<<<< HEAD
                    string query = "INSERT INTO composicioncolonia (Colonia, Cuantos) VALUES (@Colonia, @Cuantos)";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Colonia", composicion.Colonia);
                        command.Parameters.AddWithValue("@Cuantos", composicion.Cuantos);
                        await command.ExecuteNonQueryAsync();
=======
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
>>>>>>> 32b693dcd2805fb6b2ec54477cf5d9064f742a43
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
<<<<<<< HEAD
<<<<<<< HEAD
                    string query = "UPDATE composicioncolonia SET Colonia = @Colonia, Cuantos = @Cuantos WHERE IDColonia = @Id";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", composicion.IDColonia);
                        command.Parameters.AddWithValue("@Colonia", composicion.Colonia);
                        command.Parameters.AddWithValue("@Composicion", composicion.Cuantos);
                        await command.ExecuteNonQueryAsync();
=======
                    string query = "SELECT * FROM Composiciontarifa";
=======
                    string query = "SELECT * FROM composiciontarifa";
>>>>>>> 9c729b216c22ca57853b72e85844ceba5ff0c6b8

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
>>>>>>> 32b693dcd2805fb6b2ec54477cf5d9064f742a43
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
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
<<<<<<< HEAD
                    string query = "DELETE FROM composicioncolonia WHERE Id = @Id";
=======
                    string query = "SELECT * FROM composiciondiametro";

>>>>>>> 32b693dcd2805fb6b2ec54477cf5d9064f742a43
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
<<<<<<< HEAD
                Console.WriteLine($"Error al obtener el listado de usuarios: {ex.Message}");
=======
                Console.WriteLine($"Error al obtener el listado de diametros: {ex.Message}");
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
                    string query = "SELECT * FROM composiciongiro ";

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
>>>>>>> 32b693dcd2805fb6b2ec54477cf5d9064f742a43
            }
        }

        Task<composicioncolonia> IRepositorioComposicion.ObtenerPorId(int id)
        {
            throw new NotImplementedException();
        }
    }
}
