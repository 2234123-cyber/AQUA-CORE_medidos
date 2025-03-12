using AQUA_CORE.Models.rh;
using MySqlConnector;
using System.Data;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioVacaciones
    {
        Task CrearAsync(vacaciones permiso);
        Task<IEnumerable<vacaciones>> ObtenerListado();
        Task<vacaciones> ObtenerDetalleAsync(int id_permiso);
        Task ModificarAsync(vacaciones permiso);
        Task Eliminar(int id_permiso);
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
                INSERT INTO permisos (
                    id_empleado,
                    tipo,
                    fecha_solicitada,
                    fecha_inicio,
                    fecha_fin,
                    estado,
                    goce_sueldo
                ) VALUES (
                    @id_empleado,
                    @tipo,
                    @fecha_solicitada,
                    @fecha_inicio,
                    @fecha_fin,
                    @estado,
                    @goce_sueldo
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
                string query = "SELECT * FROM permisos WHERE id_permiso = @id_permiso";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_permiso", id_permiso);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            permiso = new vacaciones
                            {
                                id_permiso = (int)reader["id_permiso"],
                                id_empleado = (int)reader["id_empleado"],
                                tipo = (string)reader["tipo"],
                                fecha_solicitada = (DateTime)reader["fecha_solicitada"],
                                fecha_inicio = (DateTime)reader["fecha_inicio"],
                                fecha_fin = (DateTime)reader["fecha_fin"],
                                estado = (string)reader["estado"],
                                goce_sueldo = (bool)reader["goce_sueldo"]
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
                string query = "SELECT * FROM permisos";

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
                                estado = (string)reader["estado"],
                                goce_sueldo = (bool)reader["goce_sueldo"]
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
                UPDATE permisos SET
                    id_empleado = @id_empleado,
                    tipo = @tipo,
                    fecha_solicitada = @fecha_solicitada,
                    fecha_inicio = @fecha_inicio,
                    fecha_fin = @fecha_fin,
                    estado = @estado,
                    goce_sueldo = @goce_sueldo
                WHERE id_permiso = @id_permiso;";

                using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_permiso", permiso.id_permiso);
                    command.Parameters.AddWithValue("@id_empleado", permiso.id_empleado);
                    command.Parameters.AddWithValue("@tipo", permiso.tipo);
                    command.Parameters.AddWithValue("@fecha_solicitada", permiso.fecha_solicitada);
                    command.Parameters.AddWithValue("@fecha_inicio", permiso.fecha_inicio);
                    command.Parameters.AddWithValue("@fecha_fin", permiso.fecha_fin);
                    command.Parameters.AddWithValue("@estado", permiso.estado);
                    command.Parameters.AddWithValue("@goce_sueldo", permiso.goce_sueldo);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task Eliminar(int id_permiso)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string deleteQuery = "DELETE FROM permisos WHERE id_permiso = @id_permiso;";

                using (MySqlCommand command = new MySqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_permiso", id_permiso);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }
    }
}
