using AQUA_CORE.Models;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using AQUA_CORE.Models.caja;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioC_cajas
    {
        Task CrearAsync(C_cajas objCaja);
        Task<IEnumerable<C_cajas>> ObtenerListado();
        Task<C_cajas> ObtenerDetalleAsync(int id);
        Task ModificarAsync(C_cajas objCaja);
        Task EliminarAsync(int id);
    }

    public class RepositorioC_cajas : IRepositorioC_cajas
    {
        private readonly string connectionString;

        public RepositorioC_cajas(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<C_cajas>> ObtenerListado()
        {
            List<C_cajas> listado = new List<C_cajas>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_cajas";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                C_cajas objCaja = new C_cajas
                                {
                                    IDCajas = (int)reader["IDCajas"],
                                    Caja = reader["Caja"] as string,
                                    Serie = reader["Serie"] as string,
                                    Folio = (int)reader["Folio"]
                                };

                                listado.Add(objCaja);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado: {ex.Message}");
            }

            return listado;
        }

        public async Task<C_cajas> ObtenerDetalleAsync(int id)
        {
            C_cajas cajaDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_cajas WHERE IDCajas = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                cajaDetalle = new C_cajas
                                {
                                    IDCajas = (int)reader["IDCajas"],
                                    Caja = reader["Caja"] as string,
                                    Serie = reader["Serie"] as string,
                                    Folio = (int)reader["Folio"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle: {ex.Message}");
            }

            return cajaDetalle;
        }

        public async Task CrearAsync(C_cajas objCaja)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO c_cajas (Caja, Serie, Folio) VALUES (@Caja, @Serie, @Folio)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Caja", objCaja.Caja);
                        insertCommand.Parameters.AddWithValue("@Serie", objCaja.Serie);
                        insertCommand.Parameters.AddWithValue("@Folio", objCaja.Folio);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear caja: {ex.Message}");
            }
        }

        public async Task ModificarAsync(C_cajas objCaja)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE c_cajas SET Caja = @Caja, Serie = @Serie, Folio = @Folio WHERE IDCajas = @ID";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@ID", objCaja.IDCajas);
                        updateCommand.Parameters.AddWithValue("@Caja", objCaja.Caja);
                        updateCommand.Parameters.AddWithValue("@Serie", objCaja.Serie);
                        updateCommand.Parameters.AddWithValue("@Folio", objCaja.Folio);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar caja: {ex.Message}");
            }
        }

        public async Task EliminarAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM c_cajas WHERE IDCajas = @ID";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ID", id);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar la caja: {ex.Message}");
            }
        }
    }
}
