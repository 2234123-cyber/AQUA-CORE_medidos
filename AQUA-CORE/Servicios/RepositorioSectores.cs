using AQUA_CORE.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioSectores
    {
        Task CrearAsync(Sectores objSectores);
        Task<IEnumerable<Sectores>> ObtenerListado();
        Task EliminarAsync(string claveSec);
        Task<Sectores> ObtenerPorClaveAsync(string claveSec);
        Task ActualizarAsync(Sectores objSectores);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();

    }

    public class RepositorioSectores : IRepositorioSectores
    {
        private readonly string _connectionString;

        public RepositorioSectores(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Sectores>> ObtenerListado()
        {
            List<Sectores> listado = new List<Sectores>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM sectores";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Sectores objSectores = new Sectores
                                {
                                    claveSec = reader.GetString("claveSec"),
                                    descripcion = reader.GetString("descripcion")
                                };

                                listado.Add(objSectores);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
            }

            return listado;
        }

        public async Task CrearAsync(Sectores objSectores)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO sectores (claveSec, descripcion) VALUES (@Value1, @Value2)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Value1", objSectores.claveSec);
                        insertCommand.Parameters.AddWithValue("@Value2", objSectores.descripcion);
                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear: {ex.Message}");
            }
        }

        public async Task EliminarAsync(string claveSec)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM sectores WHERE claveSec = @claveSec";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ClaveSec", claveSec);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{claveSec}' no existe.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error al eliminar el sector: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado al eliminar el sector: {ex.Message}");
            }
        }


        public async Task<Sectores> ObtenerPorClaveAsync(string claveSec)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM sectores WHERE claveSec = @ClaveSec";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ClaveSec", claveSec);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new Sectores
                                {
                                    claveSec = reader.GetString("claveSec"),
                                    descripcion = reader.GetString("descripcion")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al Obtener por Clave: {ex.Message}");
            }

            return null;
        }

        public async Task ActualizarAsync(Sectores objSectores)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE sectores SET claveSec = @ClaveSec, descripcion = @Descripcion WHERE claveSec = @ClaveSec";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@ClaveSec", objSectores.claveSec);
                        updateCommand.Parameters.AddWithValue("@Descripcion", objSectores.descripcion);
                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar el sector: {ex.Message}");
            }
        }


        public async Task<byte[]> ObtenerLogotipoEmpresaAsync()
        {
            byte[] logotipo = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT Logo_Empresa FROM empresa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                logotipo = (byte[])reader["Logo_Empresa"];
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el logotipo de la empresa: {ex.Message}");
            }

            return logotipo;
        }


    }
}