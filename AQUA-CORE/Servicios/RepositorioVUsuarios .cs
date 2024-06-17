using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AQUA_CORE.Models;
using AQUA_CORE.Models.Padron;
using Microsoft.Extensions.Configuration;

using MySqlConnector;

namespace AQUA_CORE.Servicios
{
    public class RepositorioVUsuarios : IRepositorioVUsuarios
    {
        private readonly string _connectionString;

        public RepositorioVUsuarios(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<VUsuario>> ObtenerListadoAsync()
        {
            List<VUsuario> listado = new List<VUsuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vusuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                VUsuario vUsuario = new VUsuario
                                {
                                    Cuenta = reader.GetInt32("cuenta"),
                                    Nombre = reader.GetString("nombre"),
                                    Catastral = reader.GetString("catastral"),
                                  
                                };

                                listado.Add(vUsuario);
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

        public async Task<VUsuario> ObtenerPorCuentaAsync(string cuenta)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vusuario WHERE cuenta = @Cuenta";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Cuenta", cuenta);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new VUsuario
                                {
                                    Cuenta = reader.GetInt32("cuenta"),
                                    Nombre = reader.GetString("nombre"),
                                    Catastral = reader.GetString("catastral"),
                                  
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al Obtener por Cuenta: {ex.Message}");
            }

            return null;
        }
    }
}
