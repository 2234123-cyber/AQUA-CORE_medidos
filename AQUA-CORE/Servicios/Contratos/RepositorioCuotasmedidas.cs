using AQUA_CORE.Models;
using AQUA_CORE.Models.Padron;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioCuotasMedidas
    {
        Task CrearAsync(CCuotasmedidas cuotasMedidas);
        Task<IEnumerable<CCuotasmedidas>> ObtenerListadoAsync(int idtarifa);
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
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"INSERT INTO cuotas_medidas (tarifa_id, periodo, rango_inferior, rango_superior, monto) 
                                    VALUES (@TarifaId, @Periodo, @RangoInferior, @RangoSuperior, @Monto);";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TarifaId", cuotasMedidas.tarifa_id);
                        command.Parameters.AddWithValue("@Periodo", cuotasMedidas.periodo);
                        command.Parameters.AddWithValue("@RangoInferior", cuotasMedidas.rango_inferior);
                        command.Parameters.AddWithValue("@RangoSuperior", cuotasMedidas.rango_superior);
                        command.Parameters.AddWithValue("@Monto", cuotasMedidas.monto);

                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al crear la cuota medida: {ex.Message}");
                throw; // Se vuelve a lanzar la excepción para que sea capturada por el controlador
            }
        }

        public async Task<CCuotasmedidas> ObtenerDetalleAsync(int id)
        {
            CCuotasmedidas cuotasMedidas = null;
            try
            {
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
                                    id = reader.GetInt32("id"),
                                    tarifa_id = reader.GetInt32("tarifa_id"),
                                    periodo = reader.GetInt32("periodo"),
                                    rango_inferior = reader.GetDecimal("rango_inferior"),
                                    rango_superior = reader.GetDecimal("rango_superior"),
                                    monto = reader.GetDecimal("monto")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de cuota medida: {ex.Message}");
            }
            return cuotasMedidas;
        }

        public async Task ModificarAsync(CCuotasmedidas cuotasMedidas)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"UPDATE cuotas_medidas SET tarifa_id = @TarifaId, periodo = @Periodo, 
                                    rango_inferior = @RangoInferior, rango_superior = @RangoSuperior, monto = @Monto
                                    WHERE id = @Id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", cuotasMedidas.id);
                        command.Parameters.AddWithValue("@TarifaId", cuotasMedidas.tarifa_id);
                        command.Parameters.AddWithValue("@Periodo", cuotasMedidas.periodo);
                        command.Parameters.AddWithValue("@RangoInferior", cuotasMedidas.rango_inferior);
                        command.Parameters.AddWithValue("@RangoSuperior", cuotasMedidas.rango_superior);
                        command.Parameters.AddWithValue("@Monto", cuotasMedidas.monto);

                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar cuota medida: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<CCuotasmedidas>> ObtenerListadoAsync(int idtarifa)
        {
            var listado = new List<CCuotasmedidas>();
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM cuotas_medidas WHERE tarifa_id=@tarifa ORDER BY periodo DESC , rango_inferior DESC, rango_superior DESC"; 

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@tarifa", idtarifa);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                listado.Add(new CCuotasmedidas
                                {
                                    id = reader.GetInt32("id"),
                                    tarifa_id = reader.GetInt32("tarifa_id"),
                                    periodo = reader.GetInt32("periodo"),
                                    rango_inferior = reader.GetDecimal("rango_inferior"),
                                    rango_superior = reader.GetDecimal("rango_superior"),
                                    monto = reader.GetDecimal("monto")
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
            try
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
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar cuota medida: {ex.Message}");
                throw;
            }
        }
    }
}
