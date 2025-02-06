using AQUA_CORE.Models;
using AQUA_CORE.Models.Padron;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioCuotasMedidas
    {
        Task CrearAsync(CCuotasmedidas cuotasMedidas);
        Task<IEnumerable<CCuotasmedidas>> ObtenerListadoAsync(int idtarifa, string tipoServicio);
        Task<CCuotasmedidas> ObtenerDetalleAsync(int id);
        Task ModificarAsync(CCuotasmedidas cuotasMedidas);
        Task EliminarAsync(int id);
    }

    public class RepositorioCuotasMedidas : IRepositorioCuotasMedidas
    {
        private readonly string _connectionString;

        public RepositorioCuotasMedidas(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(CCuotasmedidas cuotasMedidas)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"INSERT INTO cuotas_medidas (tarifa_id, periodo, rango_inferior, rango_superior, monto) 
                                VALUES (@TarifaId, @Periodo, @RangoInferior, @RangoSuperior, @Monto);";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TarifaId", cuotasMedidas.TarifaId);
                    command.Parameters.AddWithValue("@Periodo", cuotasMedidas.Periodo);
                    command.Parameters.AddWithValue("@RangoInferior", cuotasMedidas.RangoInferior);
                    command.Parameters.AddWithValue("@RangoSuperior", cuotasMedidas.RangoSuperior);
                    command.Parameters.AddWithValue("@Monto", cuotasMedidas.Monto);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<CCuotasmedidas> ObtenerDetalleAsync(int id)
        {
            CCuotasmedidas cuotasMedidas = null;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT * FROM cuotas_medidas WHERE id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            cuotasMedidas = new CCuotasmedidas
                            {
                                Id = reader.GetInt32("id"),
                                TarifaId = reader.GetInt32("tarifa_id"),
                                Periodo = reader.GetInt32("periodo"),
                                RangoInferior = reader.GetDecimal("rango_inferior"),
                                RangoSuperior = reader.GetDecimal("rango_superior"),
                                Monto = reader.GetDecimal("monto"),
                                TipoServicio = reader.GetString("tipo_servicio")
                            };
                        }
                    }
                }
            }
            return cuotasMedidas;
        }

        public async Task ModificarAsync(CCuotasmedidas cuotasMedidas)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"UPDATE cuotas_medidas SET tarifa_id = @TarifaId, periodo = @Periodo, 
                                rango_inferior = @RangoInferior, rango_superior = @RangoSuperior, monto = @Monto, tipo_servicio = @TipoServicio 
                                WHERE id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", cuotasMedidas.Id);
                    command.Parameters.AddWithValue("@TarifaId", cuotasMedidas.TarifaId);
                    command.Parameters.AddWithValue("@Periodo", cuotasMedidas.Periodo);
                    command.Parameters.AddWithValue("@RangoInferior", cuotasMedidas.RangoInferior);
                    command.Parameters.AddWithValue("@RangoSuperior", cuotasMedidas.RangoSuperior);
                    command.Parameters.AddWithValue("@Monto", cuotasMedidas.Monto);
                    command.Parameters.AddWithValue("@TipoServicio", cuotasMedidas.TipoServicio);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<CCuotasmedidas>> ObtenerListadoAsync(int idtarifa, string tipoServicio)
        {
            var listado = new List<CCuotasmedidas>();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string query = "SELECT * FROM cuotas_medidas WHERE tarifa_id=@tarifa AND TipoServicio = @TipoServicio";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TipoServicio", tipoServicio);
                        command.Parameters.AddWithValue("@tarifa", idtarifa);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                listado.Add(new CCuotasmedidas
                                {
                                    Id = reader.GetInt32("id"),
                                    TarifaId = reader.GetInt32("tarifa_id"),
                                    Periodo = reader.GetInt32("periodo"),
                                    RangoInferior = reader.GetDecimal("rango_inferior"),
                                    RangoSuperior = reader.GetDecimal("rango_superior"),
                                    Monto = reader.GetDecimal("monto"),
                                    TipoServicio = reader.GetString("TipoServicio")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de cuotas medidas: {ex.Message}");
            }

            return listado;
        }

        public async Task EliminarAsync(int id)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM cuotas_medidas WHERE id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }
    }
}
