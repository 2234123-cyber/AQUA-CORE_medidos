using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using AQUA_CORE.Models;
using System.Data;
using Microsoft.Extensions.Logging; // Para la inyección de dependencias de logging

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioComposicion
    {
        Task<List<composicioncolonia>> ObtenerTodas(string colonia);
        Task<List<composicioncuota>> ObtenerTODO(string cuota);
       
        Task Crear(composicioncolonia composicion);
       
    }

    public class RepositorioComposicion : IRepositorioComposicion
    {
        private readonly string connectionString;
        private readonly ILogger<RepositorioComposicion> _logger; // Agregar un logger para mejores prácticas

        public RepositorioComposicion(IConfiguration configuration, ILogger<RepositorioComposicion> logger)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
            _logger = logger;
        }

        public async Task<List<composicioncolonia>> ObtenerTodas(string colonia)
        {
            List<composicioncolonia> composiciones = new List<composicioncolonia>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM composicioncolonia WHERE Colonia = @Colonia";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Colonia", MySqlDbType.VarChar).Value = colonia;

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
                _logger.LogError($"Error en ObtenerTodas: {ex.Message}", ex); // Usar logging en vez de Console.WriteLine
            }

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
                    string query = "SELECT * FROM composiciontcuota WHERE CUOTA = @CUOTA";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.Add("@CUOTA", MySqlDbType.VarChar).Value = cuota;

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                composiciones.Add(new composicioncuota
                                {
                                    Descripcion = reader.GetString("Descripcion"),
                                    CUOTA = reader.GetString("CUOTA"),
                                    cuantos = reader.GetInt32("cuantos")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en ObtenerTODO: {ex.Message}", ex);
            }

            return composiciones;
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
                        command.Parameters.Add("@Colonia", MySqlDbType.VarChar).Value = composicion.Colonia;
                        command.Parameters.Add("@Cuantos", MySqlDbType.Int32).Value = composicion.Cuantos;

                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en Crear: {ex.Message}", ex);
            }
        }

       
      
    }
}
