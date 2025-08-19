using AQUA_CORE.Models;
using AQUA_CORE.Models.ordenes;
using AQUA_CORE.Models.Padron;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MySqlConnector;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioCuotasFijas
    {
        Task CrearAsync(CCuotaFija cuotaFija);
        Task<IEnumerable<CCuotaFija>> ObtenerListadoAsync(int idtarifa, string tipoServicio );
        Task<CCuotaFija> ObtenerDetalleAsync(int id);
        Task ModificarAsync(CCuotaFija cuotaFija);
        Task EliminarAsync(int id);
       
    }


    public class RepositorioCuotasFijas : IRepositorioCuotasFijas
{
        private readonly string _connectionString;

        public RepositorioCuotasFijas(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(CCuotaFija cuotaFija)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"INSERT INTO cuotas_fijas (tarifa_id, periodo, cuota, tipo_servicio, tipo_cobro) 
                                VALUES (@TarifaId, @Periodo, @Cuota, @Tipo_Servicio,@Tipocobro);";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TarifaId", cuotaFija.tarifaId);
                    command.Parameters.AddWithValue("@Periodo", cuotaFija.periodo);
                    command.Parameters.AddWithValue("@Cuota", cuotaFija.cuota);
                    command.Parameters.AddWithValue("@Tipo_Servicio", cuotaFija.tipo_servicio);
                    if (cuotaFija.tipo_cobro == null || cuotaFija.tipo_cobro == string.Empty)
                    { cuotaFija.tipo_cobro = "Fijo"; }
                    
                    command.Parameters.AddWithValue("@Tipocobro", cuotaFija.tipo_cobro);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<CCuotaFija> ObtenerDetalleAsync(int id)
        {
            
            CCuotaFija cuotaFija = new CCuotaFija();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM cuotas_fijas WHERE id = @Id";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Id", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                cuotaFija = new CCuotaFija
                                {   Id= (int)reader["Id"],
                                    periodo = (int)reader["Periodo"],
                                    cuota = (Decimal)reader["Cuota"],
                                    tarifaId = (int)reader["tarifa_Id"],
                                    tipo_servicio = (string)reader["Tipo_Servicio"],
                                    tipo_cobro = (string)reader["tipo_cobro"]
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

            return cuotaFija ;
        }
        public async Task ModificarAsync(CCuotaFija cuotaFija)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"UPDATE cuotas_fijas SET tarifa_id = @TarifaId, periodo = @Periodo, 
                                cuota = @Cuota, tipo_servicio = @Tipo_Servicio, tipo_cobro= @Tipocobro WHERE id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", cuotaFija.Id);
                    command.Parameters.AddWithValue("@TarifaId", cuotaFija.tarifaId);
                    command.Parameters.AddWithValue("@Periodo", cuotaFija.periodo);
                    command.Parameters.AddWithValue("@Cuota", cuotaFija.cuota);
                    command.Parameters.AddWithValue("@Tipo_Servicio", cuotaFija.tipo_servicio);
                    if (cuotaFija.tipo_cobro == null || cuotaFija.tipo_cobro == string.Empty)
                    { cuotaFija.tipo_cobro = "Fijo"; }

                    command.Parameters.AddWithValue("@Tipocobro", cuotaFija.tipo_cobro);


                    await command.ExecuteNonQueryAsync();
                }
            }
        }


        public async Task<IEnumerable<CCuotaFija>> ObtenerListadoAsync(int idtarifa,string tipoServicio )
        {
            var listado = new List<CCuotaFija>();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string query = "SELECT * FROM cuotas_fijas where tarifa_id=@tarifa and Tipo_Servicio = @Tipo_Servicio order by periodo desc";

                   
                

                    using (var command = new MySqlCommand(query, connection))
                    {
                      
                            command.Parameters.AddWithValue("@Tipo_Servicio", tipoServicio);
                      
                        command.Parameters.AddWithValue("@tarifa", idtarifa);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                listado.Add(new CCuotaFija
                                {
                                    Id = reader.GetInt32("id"),
                                    tarifaId = reader.GetInt32("tarifa_id"),
                                    periodo = reader.GetInt32("periodo"),
                                    cuota = reader.GetDecimal("cuota"),
                                    tipo_servicio = reader.GetString("Tipo_Servicio"),
                                    tipo_cobro = reader.GetString("tipo_cobro")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de cuotas fijas: {ex.Message}");
            }

            return listado;
        }

        public async Task EliminarAsync(int id)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM cuotas_fijas WHERE id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

   
}
}



