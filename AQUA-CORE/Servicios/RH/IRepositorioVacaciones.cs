using AQUA_CORE.Models.rh;
using AQUA_CORE.ViewsModels.RH;
using MySqlConnector;
using OfficeOpenXml;
using System.Data;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioVacaciones
    {
        Task CrearAsync(vacaciones permiso);
        Task<IEnumerable<vacaciones>> ObtenerListado();
        Task<vacaciones> ObtenerDetalleAsync(int id_permiso);
        Task ModificarAsync(vacaciones permiso);
        Task Eliminar(int id_permiso);
        Task<List<vacaciones>> GetAllAsync();
        Task ModificarEstado(vacaciones permiso);
        
    }

    public class RepositorioVacaciones : IRepositorioVacaciones
    {
        private readonly string connectionString;

        public RepositorioVacaciones(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(vacaciones permiso)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string insertQuery = @"
                INSERT INTO vacaciones (
                    id_empleado,
                    tipo,
                    fecha_solicitada,
                    fecha_inicio,
                    fecha_fin,
                    estado,
                    goce_sueldo, 
                    autorizo,
                    fecha_autorizacion
                ) VALUES (
                    @id_empleado,
                    @tipo,
                    @fecha_solicitada,
                    @fecha_inicio,
                    @fecha_fin,
                    @estado,
                    @goce_sueldo,
                    @autorizo,
                   @fecha_autorizacion
                );";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@id_empleado", permiso.id_empleado);
                    insertCommand.Parameters.AddWithValue("@tipo", permiso.tipo);
                    insertCommand.Parameters.AddWithValue("@fecha_solicitada", permiso.fecha_solicitada);
                    insertCommand.Parameters.AddWithValue("@fecha_inicio", permiso.fecha_inicio);
                    insertCommand.Parameters.AddWithValue("@fecha_fin", permiso.fecha_fin);
                    insertCommand.Parameters.AddWithValue("@estado", permiso.estado);
                    insertCommand.Parameters.AddWithValue("@goce_sueldo", permiso.goce_sueldo);
                    insertCommand.Parameters.AddWithValue("@autorizo", permiso.autorizo);
                    insertCommand.Parameters.AddWithValue("@fecha_autorizacion", permiso.fecha_autorizacion);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<vacaciones> ObtenerDetalleAsync(int id_permiso)
        {
            vacaciones permiso = null;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT * FROM vacaciones WHERE id_permiso = @id_permiso";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_permiso", id_permiso);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            permiso = new vacaciones
                            {
                                id_permiso = reader.GetInt32("id_permiso"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                tipo = reader.IsDBNull("tipo") ? "" : reader.GetString("tipo"),
                                fecha_solicitada = reader.IsDBNull("fecha_solicitada") ? DateTime.MinValue : reader.GetDateTime("fecha_solicitada"),
                                fecha_inicio = reader.IsDBNull("fecha_inicio") ? DateTime.MinValue : reader.GetDateTime("fecha_inicio"),
                                fecha_fin = reader.IsDBNull("fecha_fin") ? DateTime.MinValue : reader.GetDateTime("fecha_fin"),
                                estado = reader.IsDBNull("estado") ? "" : reader.GetString("estado"),
                                goce_sueldo = !reader.IsDBNull("goce_sueldo") && reader.GetBoolean("goce_sueldo"),
                                autorizo = reader.IsDBNull("autorizo") ? "" : reader.GetString("autorizo"),
                                fecha_autorizacion = reader.IsDBNull("fecha_autorizacion") ? DateTime.MinValue : reader.GetDateTime("fecha_autorizacion")
                            };
                        }
                    }
                }
            }
            return permiso;
        }

        public async Task<IEnumerable<vacaciones>> ObtenerListado()
        {
            List<vacaciones> lista = new List<vacaciones>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT * FROM vacaciones";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new vacaciones
                            {
                                id_permiso = (int)reader["id_permiso"],
                                id_empleado = (int)reader["id_empleado"],
                                tipo = (string)reader["tipo"],
                                fecha_solicitada = (DateTime)reader["fecha_solicitada"],
                                fecha_inicio = (DateTime)reader["fecha_inicio"],
                                fecha_fin = (DateTime)reader["fecha_fin"],
                                estado = reader.IsDBNull("estado") ? "" : reader.GetString("estado"),
                                goce_sueldo = !reader.IsDBNull("goce_sueldo") && reader.GetBoolean("goce_sueldo"),
                                autorizo = reader.IsDBNull("autorizo") ? "" : reader.GetString("autorizo"),
                                fecha_autorizacion = reader.IsDBNull("fecha_autorizacion") ? DateTime.MinValue : reader.GetDateTime("fecha_autorizacion")
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task ModificarAsync(vacaciones permiso)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string updateQuery = @"
                UPDATE vacaciones SET
                    id_empleado = @id_empleado,
                    tipo = @tipo,
                    fecha_solicitada = @fecha_solicitada,
                    fecha_inicio = @fecha_inicio,
                    fecha_fin = @fecha_fin
                WHERE id_permiso = @id_permiso;";

                using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_permiso", permiso.id_permiso);
                    command.Parameters.AddWithValue("@id_empleado", permiso.id_empleado);
                    command.Parameters.AddWithValue("@tipo", permiso.tipo);
                    command.Parameters.AddWithValue("@fecha_solicitada", permiso.fecha_solicitada);
                    command.Parameters.AddWithValue("@fecha_inicio", permiso.fecha_inicio);
                    command.Parameters.AddWithValue("@fecha_fin", permiso.fecha_fin);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarEstado(vacaciones permiso)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string updateQuery = @"
                UPDATE vacaciones SET
                    estado = @estado,
                    goce_sueldo = @goce_sueldo,
                    autorizo = @autorizo,
                    fecha_autorizacion = @fecha_autorizacion                 
                WHERE id_permiso = @id_permiso;";

                using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_permiso", permiso.id_permiso);
                    command.Parameters.AddWithValue("@estado", permiso.estado);
                    command.Parameters.AddWithValue("@goce_sueldo", permiso.goce_sueldo);
                    command.Parameters.AddWithValue("@autorizo", permiso.autorizo);
                    command.Parameters.AddWithValue("@fecha_autorizacion", permiso.fecha_autorizacion);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }


        public async Task Eliminar(int id_permiso)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string deleteQuery = "DELETE FROM vacaciones WHERE id_permiso = @id_permiso;";

                using (MySqlCommand command = new MySqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_permiso", id_permiso);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }


        public async Task<List<vacaciones>> GetAllAsync()



        {
            var lista = new List<vacaciones>();

            const string sql = @"
            SELECT id_permiso,
                   id_empleado,
                   tipo,
                   fecha_solicitada,
                   fecha_inicio,
                   fecha_fin,
                   estado,
                   goce_sueldo,
                   autorizo,
                   fecha_autorizacion
              FROM vacaciones";

            await using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();

            await using var cmd = new MySqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new vacaciones
                {
                    id_permiso = reader.GetInt32("id_permiso"),
                    id_empleado = reader.GetInt32("id_empleado"),
                    tipo = reader.GetString("tipo"),
                    fecha_solicitada = reader.GetDateTime("fecha_solicitada"),
                    fecha_inicio = reader.GetDateTime("fecha_inicio"),
                    fecha_fin = reader.GetDateTime("fecha_fin"),
                    estado = reader.GetString("estado"),
                    goce_sueldo = reader.GetBoolean("goce_sueldo"),
                    autorizo = reader.GetString("autorizo"),
                    fecha_autorizacion = reader.GetDateTime("fecha_autorizacion")
                });
            }

            return lista;
        }


    }
}
