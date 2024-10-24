using AQUA_CORE.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AQUA_CORE.Servicios
{
    public interface IRepositoriofuenteAbastecimiento 
    {
    
        Task CrearAsync(fuenteAbastecimiento fuenteAbastecimiento);
        Task<IEnumerable<fuenteAbastecimiento>> ObtenerListado();
        Task<IEnumerable<SelectListItem>> ObtenerCombo(int id);
        Task ModificarAsync(fuenteAbastecimiento fuenteAbastecimiento);
        Task<fuenteAbastecimiento> ObtenerDetalleAsync(string idFuenteAbastecimiento);
        Task EliminarAsync(int idFuenteAbastecimiento);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
        Task<byte[]> GenerarCatalogoExcelAsync(IEnumerable<fuenteAbastecimiento> fuentes, string nombreEmpresa);
        Task<fuenteAbastecimiento> ObtenerDetalleAsynci(int idFuenteAbastecimiento);
        
    }

    public class RepositoriofuenteAbastecimiento : IRepositoriofuenteAbastecimiento
    {
        private readonly string connectionString;

        public RepositoriofuenteAbastecimiento(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<fuenteAbastecimiento>> ObtenerListado()
        {
            var listado = new List<fuenteAbastecimiento>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM c_fuenteabastecimiento";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var fuente = new fuenteAbastecimiento
                                {
                                    id = reader.GetInt32(reader.GetOrdinal("id")), 
                                    nombre = reader["nombre"].ToString(),
                                    concesion = reader["concesion"].ToString(),
                                    fechacreacion = reader.GetDateTime(reader.GetOrdinal("fechacreacion")),
                                    volumen = reader.GetInt32(reader.GetOrdinal("volumen")),
                                    medida = reader["medida"].ToString(),
                                    Flujovolumen = reader.GetDecimal(reader.GetOrdinal("Flujovolumen")),
                                    medidaflujo = reader["medidaflujo"].ToString(),
                                    Estatus = reader["Estatus"].ToString(),
                                    
                                };

                                listado.Add(fuente);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de fuentes: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerCombo(int id)
        {
            var listado = new List<SelectListItem>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT id, nombre FROM c_fuenteabastecimiento ORDER BY nombre";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                listado.Add(new SelectListItem
                                {
                                    Value = reader["id"].ToString(),
                                    Text = reader["nombre"].ToString(),
                                    Selected = reader.GetInt32(reader.GetOrdinal("id")) == id
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener combo: {ex.Message}");
            }

            return listado;
        }

        public async Task CrearAsync(fuenteAbastecimiento fuenteAbastecimiento)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string insertQuery = "INSERT INTO c_fuenteabastecimiento (nombre, concesion, fechacreacion, volumen, medida, Flujovolumen, medidaflujo, Estatus) VALUES (@nombre, @concesion, @fechacreacion, @volumen, @medida, @Flujovolumen, @medidaflujo, @Estatus)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@nombre", fuenteAbastecimiento.nombre);
                        insertCommand.Parameters.AddWithValue("@concesion", fuenteAbastecimiento.concesion);
                        insertCommand.Parameters.AddWithValue("@fechacreacion", fuenteAbastecimiento.fechacreacion);
                        insertCommand.Parameters.AddWithValue("@volumen", fuenteAbastecimiento.volumen);
                        insertCommand.Parameters.AddWithValue("@medida", fuenteAbastecimiento.medida);
                        insertCommand.Parameters.AddWithValue("@Flujovolumen", fuenteAbastecimiento.Flujovolumen);
                        insertCommand.Parameters.AddWithValue("@medidaflujo", fuenteAbastecimiento.medidaflujo);
                        insertCommand.Parameters.AddWithValue("@Estatus", fuenteAbastecimiento.Estatus);
                        
                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear fuente: {ex.Message}");
            }
        }

        public async Task ModificarAsync(fuenteAbastecimiento fuenteAbastecimiento)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE c_fuenteabastecimiento SET nombre = @nombre, concesion = @concesion, fechacreacion = @fechacreacion, volumen = @volumen, medida = @medida, Flujovolumen = @Flujovolumen, medidaflujo = @medidaflujo, Estatus = @Estatus, c_fuenteAbastecimientocol = @c_fuenteAbastecimientocol WHERE id_fuente = @id";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@id", fuenteAbastecimiento.id);
                        updateCommand.Parameters.AddWithValue("@nombre", fuenteAbastecimiento.nombre);
                        updateCommand.Parameters.AddWithValue("@concesion", fuenteAbastecimiento.concesion);
                        updateCommand.Parameters.AddWithValue("@fechacreacion", fuenteAbastecimiento.fechacreacion);
                        updateCommand.Parameters.AddWithValue("@volumen", fuenteAbastecimiento.volumen);
                        updateCommand.Parameters.AddWithValue("@medida", fuenteAbastecimiento.medida);
                        updateCommand.Parameters.AddWithValue("@Flujovolumen", fuenteAbastecimiento.Flujovolumen);
                        updateCommand.Parameters.AddWithValue("@medidaflujo", fuenteAbastecimiento.medidaflujo);
                        updateCommand.Parameters.AddWithValue("@Estatus", fuenteAbastecimiento.Estatus);
                      

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar fuente: {ex.Message}");
            }
        }

        public async Task EliminarAsync(int idfuenteAbastecimiento)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string deleteQuery = "DELETE FROM c_fuenteabastecimiento WHERE id = @id";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@id", idfuenteAbastecimiento);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar fuente: {ex.Message}");
            }
        }

        public async Task<fuenteAbastecimiento> ObtenerDetalleAsync(string idfuenteAbastecimiento)
        {
            fuenteAbastecimiento fuenteDetalle = null;

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM c_fuenteabastecimiento WHERE id = @id";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", idfuenteAbastecimiento);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                fuenteDetalle = new fuenteAbastecimiento
                                {
                                    id = reader.GetInt32(reader.GetOrdinal("id")),
                                    nombre = reader["nombre"].ToString(),
                                    concesion = reader["concesion"].ToString(),
                                    fechacreacion = reader.GetDateTime(reader.GetOrdinal("fechacreacion")),
                                    volumen = reader.GetInt32(reader.GetOrdinal("volumen")),
                                    medida = reader["medida"].ToString(),
                                    Flujovolumen = reader.GetDecimal(reader.GetOrdinal("Flujovolumen")),
                                    medidaflujo = reader["medidaflujo"].ToString(),
                                    Estatus = reader["Estatus"].ToString(),
                                   
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de fuente: {ex.Message}");
            }

            return fuenteDetalle;
        }

        public async Task<fuenteAbastecimiento> ObtenerDetalleAsynci(int idfuenteAbastecimiento)
        {
            fuenteAbastecimiento fuenteDetalle = null;

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM c_fuenteabastecimiento WHERE id = @id";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", idfuenteAbastecimiento);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                fuenteDetalle = new fuenteAbastecimiento
                                {
                                    id = reader.GetInt32(reader.GetOrdinal("id")),
                                    nombre = reader["nombre"].ToString(),
                                    concesion = reader["concesion"].ToString(),
                                    fechacreacion = reader.GetDateTime(reader.GetOrdinal("fechacreacion")),
                                    volumen = reader.GetInt32(reader.GetOrdinal("volumen")),
                                    medida = reader["medida"].ToString(),
                                    Flujovolumen = reader.GetDecimal(reader.GetOrdinal("Flujovolumen")),
                                    medidaflujo = reader["medidaflujo"].ToString(),
                                    Estatus = reader["Estatus"].ToString(),

                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de fuente: {ex.Message}");
            }

            return fuenteDetalle;
        }

        public async Task<byte[]> ObtenerLogotipoEmpresaAsync()
        {
            byte[] logotipo = null;

            try
            {
                using (var connection = new MySqlConnection(connectionString))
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

        public async Task<string> ObtenerNombreEmpresaAsync()
        {
            string nombreEmpresa = null;

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT Nombre_Empresa FROM empresa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                nombreEmpresa = reader.GetString("Nombre_Empresa");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el nombre de la empresa: {ex.Message}");
            }

            return nombreEmpresa;
        }

        public Task<byte[]> GenerarCatalogoExcelAsync(IEnumerable<fuenteAbastecimiento> fuentes, string nombreEmpresa)
        {
            throw new NotImplementedException();
        }
    }
}
