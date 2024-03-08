using AQUA_CORE.Models;
using MySqlConnector;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioSituacion
    {
        Task CrearAsync(Situacion situacion);
        Task<IEnumerable<Situacion>> ObtenerListado();
        Task ModificarAsync(Situacion situacion);
        Task<Situacion> ObtenerDetalleAsync(string clave);
        Task EliminarAsync(string clave);
    }

    public class RepositorioSituacion : IRepositorioSituacion
    {
        private readonly string _connectionString;

        public RepositorioSituacion(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Situacion>> ObtenerListado()
        {
            List<Situacion> listado = new List<Situacion>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM situacion";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Situacion situacion = new Situacion
                                {
                                    Clave = (string)reader["Clave"],
                                    Descripcion = (string)reader["Situacion"],
                                    Algoritmo = Convert.ToInt32(reader["Algoritmo"]),
                                    Tipo = (TipoEnum)Enum.Parse(typeof(TipoEnum), (string)reader["Tipo"])
                                };

                                listado.Add(situacion);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de situaciones: {ex.Message}");
            }

            return listado;
        }

        public async Task CrearAsync(Situacion situacion)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO situacion (Clave, Situacion, Algoritmo, Tipo) " +
                                         "VALUES (@Clave, @Descripcion, @Algoritmo, @Tipo)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Clave", situacion.Clave);
                        insertCommand.Parameters.AddWithValue("@Descripcion", situacion.Descripcion);
                        insertCommand.Parameters.AddWithValue("@Algoritmo", situacion.Algoritmo);
                        insertCommand.Parameters.AddWithValue("@Tipo", situacion.Tipo.ToString());

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear la situación: {ex.Message}");
            }
        }

        public async Task ModificarAsync(Situacion situacion)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE situacion SET Situacion = @Descripcion, Algoritmo = @Algoritmo, " +
                                         "Tipo = @Tipo WHERE Clave = @Clave";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Descripcion", situacion.Descripcion);
                        updateCommand.Parameters.AddWithValue("@Algoritmo", situacion.Algoritmo);
                        updateCommand.Parameters.AddWithValue("@Tipo", situacion.Tipo.ToString());
                        updateCommand.Parameters.AddWithValue("@Clave", situacion.Clave);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar la situación: {ex.Message}");
            }
        }

        public async Task<Situacion> ObtenerDetalleAsync(string clave)
        {
            Situacion situacionDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM situacion WHERE Clave = @Clave";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Clave", clave);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                situacionDetalle = new Situacion
                                {
                                    Clave = (string)reader["Clave"],
                                    Descripcion = (string)reader["Situacion"],
                                    Algoritmo = Convert.ToInt32(reader["Algoritmo"]),
                                    Tipo = (TipoEnum)Enum.Parse(typeof(TipoEnum), (string)reader["Tipo"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de la situación: {ex.Message}");
            }

            return situacionDetalle;
        }

        public async Task EliminarAsync(string clave)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM situacion WHERE Clave = @Clave";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Clave", clave);

                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar situación: {ex.Message}");
            }
        }
    }
}


