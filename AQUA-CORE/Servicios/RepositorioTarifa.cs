
using AQUA_CORE.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

using MySqlConnector;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioTarifa
    {
        Task CrearAsync(CTarifa objTarifa);
        Task<IEnumerable<CTarifa>> ObtenerListadoAsync();
        Task<IEnumerable<VTarifa>> ObtenerListadoVAsync();
        Task<IEnumerable<VTarifa>> ObtenerListadoSolofijasVAsync();

        Task<CTarifa> ObtenerDetalleAsync(int id);
        Task<VTarifa> ObtenerDetalleVAsync(int tarifaId);
        Task ModificarAsync(CTarifa objTarifa);
        Task EliminarAsync(int id);
        Task<IEnumerable<SelectListItem>> ObtenerComboPorUsuarioAsync(int idUsuario);
    }

    public class RepositorioTarifa : IRepositorioTarifa
    {
        private readonly string _connectionString;

        public RepositorioTarifa(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(CTarifa objTarifa)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"INSERT INTO c_tarifas (descripcion, tipo_tarifa_id, tipo_usuario_id, alcantarillado, 
                        modo_cobro_alcantarillado_id, saneamiento, modo_cobro_saneamiento_id, recargo, alertadecaptura, ivaaconsumo, 
                        ivaalcantarillado, ivaasaneamiento,ConMemoria) 
                        VALUES (@Descripcion, @TipoTarifa, @TipoUsuarioId, @Alcantarillado, 
                        @ModoCobroAlcantarillado, @Saneamiento, @ModoCobroSaneamiento, @Recargo, @AlertaDeCaptura, @IVAConsumo, 
                        @IVAAlcantarillado, @IVASaneamiento, @ConMemoria);";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Descripcion", objTarifa.Descripcion);
                        command.Parameters.AddWithValue("@TipoTarifa", objTarifa.TipoTarifaId);
                        command.Parameters.AddWithValue("@TipoUsuarioId", objTarifa.TipoUsuarioId);
                        command.Parameters.AddWithValue("@Alcantarillado", objTarifa.Alcantarillado);
                        command.Parameters.AddWithValue("@ModoCobroAlcantarillado", objTarifa.ModoCobroAlcantarilladoId);
                        command.Parameters.AddWithValue("@Saneamiento", objTarifa.Saneamiento);
                        command.Parameters.AddWithValue("@ModoCobroSaneamiento", objTarifa.ModoCobroSaneamientoId);
                        command.Parameters.AddWithValue("@Recargo", objTarifa.Recargo);
                        command.Parameters.AddWithValue("@AlertaDeCaptura", objTarifa.AlertaDeCaptura);
                        command.Parameters.AddWithValue("@IVAConsumo", objTarifa.IvaAlConsumo);
                        command.Parameters.AddWithValue("@IVAAlcantarillado", objTarifa.IvaAlcantarillado);
                        command.Parameters.AddWithValue("@IVASaneamiento", objTarifa.IvaSaneamiento);
                        command.Parameters.AddWithValue("@ConMemoria", objTarifa.ConMemoria);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear la tarifa: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<CTarifa>> ObtenerListadoAsync()
        {
            var listado = new List<CTarifa>();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM c_tarifas ORDER by descripcion";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                listado.Add(new CTarifa
                                {
                                    Id = reader.GetInt32("id"),
                                    Descripcion = reader.GetString("descripcion"),
                                    TipoTarifaId = reader.GetInt32("Tipo_Tarifa_Id"),
                                    TipoUsuarioId = reader.GetInt32("tipo_usuario_id"),
                                    Alcantarillado = reader.GetBoolean("alcantarillado"),
                                   
                                    Saneamiento = reader.GetBoolean("saneamiento"),
                                   
                                    Recargo = reader.GetBoolean("recargo"),
                                    AlertaDeCaptura = reader.GetInt32("alertadecaptura"),
                                    IvaAlConsumo = reader.GetBoolean("ivaaconsumo"),
                                    IvaAlcantarillado = reader.GetBoolean("ivaalcantarillado"),
                                    IvaSaneamiento = reader.GetBoolean("ivaasaneamiento"),
                                    ConMemoria = reader.GetInt32("ConMemoria")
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


        public async Task<IEnumerable<VTarifa>> ObtenerListadoVAsync()
        {
            var listado = new List<VTarifa>();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM vtarifas";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                listado.Add(new VTarifa
                                {
                                    TarifaId = reader.GetInt32("TarifaId"),
                                    DescripcionTarifa = reader.GetString("DescripcionTarifa"),
                                    TipoTarifa = reader.GetString("TipoTarifa"),
                                    TipoUsuario = reader.GetString("TipoUsuario"),
                                    CobroAlcantarillado = reader.GetBoolean("CobroAlcantarillado"),
                                    ModoCobroAlcantarillado = reader["ModoCobroAlcantarillado"] as string,
                                    CobroSaneamiento = reader.GetBoolean("CobroSaneamiento"),
                                    ModoCobroSaneamiento = reader["ModoCobroSaneamiento"] as string,
                                    CobroRecargo = reader.GetBoolean("CobroRecargo"),
                                    AlertaDeCaptura = reader.GetInt32("AlertaDeCaptura"),
                                    IVAAlConsumo = reader.GetBoolean("IVAAlConsumo"),
                                    IVAAlcantarillado = reader.GetBoolean("IVAAlcantarillado"),
                                    IVAASaneamiento = reader.GetBoolean("IVAASaneamiento"),
                                    ConMemoria = reader.GetInt32("ConMemoria")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de la vista vtarifas: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<VTarifa>> ObtenerListadoSolofijasVAsync()
        {
            var listado = new List<VTarifa>();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM vtarifas where TipoTarifa='Fijo' and Tarifa_id>0";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                listado.Add(new VTarifa
                                {
                                    TarifaId = reader.GetInt32("TarifaId"),
                                    DescripcionTarifa = reader.GetString("DescripcionTarifa"),
                                    TipoTarifa = reader.GetString("TipoTarifa"),
                                    TipoUsuario = reader.GetString("TipoUsuario"),
                                    CobroAlcantarillado = reader.GetBoolean("CobroAlcantarillado"),
                                    ModoCobroAlcantarillado = reader["ModoCobroAlcantarillado"] as string,
                                    CobroSaneamiento = reader.GetBoolean("CobroSaneamiento"),
                                    ModoCobroSaneamiento = reader["ModoCobroSaneamiento"] as string,
                                    CobroRecargo = reader.GetBoolean("CobroRecargo"),
                                    AlertaDeCaptura = reader.GetInt32("AlertaDeCaptura"),
                                    IVAAlConsumo = reader.GetBoolean("IVAAlConsumo"),
                                    IVAAlcantarillado = reader.GetBoolean("IVAAlcantarillado"),
                                    IVAASaneamiento = reader.GetBoolean("IVAASaneamiento"),
                                    ConMemoria = reader.GetInt32("ConMemoria")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de la vista vtarifas: {ex.Message}");
            }

            return listado;
        }

        public async Task<CTarifa> ObtenerDetalleAsync(int id)
        {
            CTarifa tarifa = null;

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM c_tarifas WHERE id = @Id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                tarifa = new CTarifa
                                {
                                    Id = reader.GetInt32("id"),
                                    Descripcion = reader.GetString("descripcion"),
                                    TipoTarifaId = reader.GetInt32("Tipo_Tarifa_Id"),
                                    TipoUsuarioId = reader.GetInt32("tipo_usuario_id"),
                                    Alcantarillado = reader.GetBoolean("alcantarillado"),
                                    ModoCobroAlcantarilladoId = reader.GetInt32("modo_cobro_alcantarillado_id"),
                                    Saneamiento = reader.GetBoolean("saneamiento"),
                                    ModoCobroSaneamientoId = reader.GetInt32("modo_cobro_saneamiento_id"),
                                    Recargo = reader.GetBoolean("recargo"),
                                    AlertaDeCaptura = reader.GetInt32("alertadecaptura"),
                                    IvaAlConsumo = reader.GetBoolean("ivaaconsumo"),
                                    IvaAlcantarillado = reader.GetBoolean("ivaalcantarillado"),
                                    IvaSaneamiento = reader.GetBoolean("ivaasaneamiento"),
                                    ConMemoria = reader.GetInt32("ConMemoria")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle de la tarifa: {ex.Message}");
            }

            return tarifa;
        }


        public async Task<VTarifa> ObtenerDetalleVAsync(int tarifaId)
        {
            VTarifa tarifa = null;

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM vtarifas WHERE TarifaId = @TarifaId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TarifaId", tarifaId);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                tarifa = new VTarifa
                                {
                                    TarifaId = reader.GetInt32("TarifaId"),
                                    DescripcionTarifa = reader.GetString("DescripcionTarifa"),
                                    TipoTarifa = reader.GetString("TipoTarifa"),
                                    TipoUsuario = reader.GetString("TipoUsuario"),
                                    CobroAlcantarillado = reader.GetBoolean("CobroAlcantarillado"),
                                    ModoCobroAlcantarillado = reader["ModoCobroAlcantarillado"] as string,
                                    CobroSaneamiento = reader.GetBoolean("CobroSaneamiento"),
                                    ModoCobroSaneamiento = reader["ModoCobroSaneamiento"] as string,
                                    CobroRecargo = reader.GetBoolean("CobroRecargo"),
                                    AlertaDeCaptura = reader.GetInt32("AlertaDeCaptura"),
                                    IVAAlConsumo = reader.GetBoolean("IVAAlConsumo"),
                                    IVAAlcantarillado = reader.GetBoolean("IVAAlcantarillado"),
                                    IVAASaneamiento = reader.GetBoolean("IVAASaneamiento"),
                                    ConMemoria = reader.GetInt32("ConMemoria")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle de la tarifa desde vtarifas: {ex.Message}");
            }

            return tarifa;
        }

        public async Task ModificarAsync(CTarifa objTarifa)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"UPDATE c_tarifas SET descripcion = @Descripcion, tipo_tarifa_id = @TipoTarifa, 
                        tipo_usuario_id = @TipoUsuarioId, alcantarillado = @Alcantarillado, 
                        modo_cobro_alcantarillado_id = @ModoCobroAlcantarillado, saneamiento = @Saneamiento, 
                        modo_cobro_saneamiento_id = @ModoCobroSaneamiento, recargo = @Recargo, 
                        alertadecaptura = @AlertaDeCaptura, ivaaconsumo = @IVAConsumo, 
                        ivaalcantarillado = @IVAAlcantarillado, ivaasaneamiento = @IVASaneamiento , 
                                    ConMemoria = @ConMemoria
                        WHERE id = @Id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", objTarifa.Id);
                        command.Parameters.AddWithValue("@Descripcion", objTarifa.Descripcion);
                        command.Parameters.AddWithValue("@TipoTarifa", objTarifa.TipoTarifaId);
                        command.Parameters.AddWithValue("@TipoUsuarioId", objTarifa.TipoUsuarioId);
                        command.Parameters.AddWithValue("@Alcantarillado", objTarifa.Alcantarillado);
                        command.Parameters.AddWithValue("@ModoCobroAlcantarillado", objTarifa.ModoCobroAlcantarilladoId);
                        command.Parameters.AddWithValue("@Saneamiento", objTarifa.Saneamiento);
                        command.Parameters.AddWithValue("@ModoCobroSaneamiento", objTarifa.ModoCobroSaneamientoId);
                        command.Parameters.AddWithValue("@Recargo", objTarifa.Recargo);
                        command.Parameters.AddWithValue("@AlertaDeCaptura", objTarifa.AlertaDeCaptura);
                        command.Parameters.AddWithValue("@IVAConsumo", objTarifa.IvaAlConsumo);
                        command.Parameters.AddWithValue("@IVAAlcantarillado", objTarifa.IvaAlcantarillado);
                        command.Parameters.AddWithValue("@IVASaneamiento", objTarifa.IvaSaneamiento);
                        command.Parameters.AddWithValue("@ConMemoria", objTarifa.ConMemoria);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar la tarifa: {ex.Message}");
            }
        }

        public async Task EliminarAsync(int id)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = "DELETE FROM c_tarifas WHERE id = @Id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar la tarifa: {ex.Message}");
            }
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerComboPorUsuarioAsync(int idUsuario)
        {
            var listado = new List<SelectListItem>();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT id, descripcion FROM c_tarifas WHERE tipo_usuario_id = @IdUsuario";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IdUsuario", idUsuario);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                listado.Add(new SelectListItem
                                {
                                    Value = reader.GetInt32("id").ToString(),
                                    Text = reader.GetString("descripcion")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el combo por usuario: {ex.Message}");
            }

            return listado;
        }
    }

    // Clase modelo CTarifa

}
