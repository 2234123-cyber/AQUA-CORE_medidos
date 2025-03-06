using AQUA_CORE.Models.rh;
using MySqlConnector;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioVacaciones
    {
        Task CrearAsync(vacaciones objPermiso);
        Task<IEnumerable<vacaciones>> ObtenerListado(int id_empleado);
        Task<vacaciones> ObtenerDetalleAsync(int id_permiso);
        Task ModificarAsync(vacaciones objPermiso);
        Task Eliminar(int id_permiso);

        Task<vacaciones> ObtenerPorIdAsync(int id_permiso);
    }

    public class RepositorioVacaciones : IRepositorioVacaciones
    {
        private readonly string connectionString;

        public RepositorioVacaciones(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        // Crear un nuevo permiso
        public async Task CrearAsync(vacaciones objPermiso)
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
                    insertCommand.Parameters.AddWithValue("@id_empleado", objPermiso.id_empleado);
                    insertCommand.Parameters.AddWithValue("@tipo", objPermiso.tipo);
                    insertCommand.Parameters.AddWithValue("@fecha_solicitada", objPermiso.fecha_solicitada);
                    insertCommand.Parameters.AddWithValue("@fecha_inicio", objPermiso.fecha_inicio);
                    insertCommand.Parameters.AddWithValue("@fecha_fin", objPermiso.fecha_fin);
                    insertCommand.Parameters.AddWithValue("@estado", objPermiso.estado);
                    insertCommand.Parameters.AddWithValue("@goce_sueldo", objPermiso.goce_sueldo);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        // Obtener los permisos de un empleado por su ID
        public async Task<IEnumerable<vacaciones>> ObtenerListado(int id_empleado)
        {
            List<vacaciones> listaPermisos = new List<vacaciones>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                SELECT 
                    id_permiso,
                    id_empleado,
                    tipo,
                    fecha_solicitada,
                    fecha_inicio,
                    fecha_fin,
                    estado,
                    goce_sueldo
                FROM permisos
                WHERE id_empleado = @id_empleado
                ORDER BY fecha_solicitada;";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_empleado", id_empleado);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            vacaciones permiso = new vacaciones
                            {
                                id_permiso = reader.GetInt32("id_permiso"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                tipo = reader.GetString("tipo"),
                                fecha_solicitada = reader.GetDateTime("fecha_solicitada"),
                                fecha_inicio = reader.GetDateTime("fecha_inicio"),
                                fecha_fin = reader.GetDateTime("fecha_fin"),
                                estado = reader.GetString("estado"),
                                goce_sueldo = reader.GetBoolean("goce_sueldo")
                            };

                            listaPermisos.Add(permiso);
                        }
                    }
                }
            }

            return listaPermisos;
        }

        // Obtener detalles de un permiso por ID
        public async Task<vacaciones> ObtenerDetalleAsync(int id_permiso)
        {
            vacaciones permiso = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                SELECT 
                    id_permiso,
                    id_empleado,
                    tipo,
                    fecha_solicitada,
                    fecha_inicio,
                    fecha_fin,
                    estado,
                    goce_sueldo
                FROM permisos
                WHERE id_permiso = @id_permiso
                LIMIT 1;";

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
                                tipo = reader.GetString("tipo"),
                                fecha_solicitada = reader.GetDateTime("fecha_solicitada"),
                                fecha_inicio = reader.GetDateTime("fecha_inicio"),
                                fecha_fin = reader.GetDateTime("fecha_fin"),
                                estado = reader.GetString("estado"),
                                goce_sueldo = reader.GetBoolean("goce_sueldo")
                            };
                        }
                    }
                }
            }

            return permiso;
        }

        // Modificar un permiso existente
        public async Task ModificarAsync(vacaciones objPermiso)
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
                    command.Parameters.AddWithValue("@id_permiso", objPermiso.id_permiso);
                    command.Parameters.AddWithValue("@id_empleado", objPermiso.id_empleado);
                    command.Parameters.AddWithValue("@tipo", objPermiso.tipo);
                    command.Parameters.AddWithValue("@fecha_solicitada", objPermiso.fecha_solicitada);
                    command.Parameters.AddWithValue("@fecha_inicio", objPermiso.fecha_inicio);
                    command.Parameters.AddWithValue("@fecha_fin", objPermiso.fecha_fin);
                    command.Parameters.AddWithValue("@estado", objPermiso.estado);
                    command.Parameters.AddWithValue("@goce_sueldo", objPermiso.goce_sueldo);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        // Eliminar un permiso
        public async Task Eliminar(int id_permiso)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = "DELETE FROM permisos WHERE id_permiso = @id_permiso;";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_permiso", id_permiso);

                    await command.ExecuteNonQueryAsync();
                }
            }

        }

        public async Task<vacaciones> ObtenerPorIdAsync(int id_permiso)
        {
            vacaciones permiso = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Consulta SQL para obtener los detalles del curso
                string query = @"
            SELECT 
                   id_permiso,
                    id_empleado,
                    tipo,
                    fecha_solicitada,
                    fecha_inicio,
                    fecha_fin,
                    estado,
                    goce_sueldo
                FROM permisos
                WHERE id_permiso = @id_permiso;
        ";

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
                                tipo = reader.GetString("tipo"),
                                fecha_solicitada = reader.GetDateTime("fecha_solicitada"),
                                fecha_inicio = reader.GetDateTime("fecha_inicio"),
                                fecha_fin = reader.GetDateTime("fecha_fin"),
                                estado = reader.GetString("estado"),
                                goce_sueldo = reader.GetBoolean("goce_sueldo")
                            };
                        }
                    }
                }
            }

            return permiso;
        }
    }
}
