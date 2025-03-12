using AQUA_CORE.Models.rh;
using MySqlConnector;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioEstudios
    {
        Task CrearAsync(Estudios objEstudio);
        Task<IEnumerable<Estudios>> ObtenerListado(int id_empleado);
        Task<Estudios> ObtenerDetalleAsync(int id_estudio);
        Task ModificarAsync(Estudios objEstudio);
        Task Eliminar(int id_estudio);
        Task<Estudios> ObtenerPorIdAsync(int id_estudio);
    }

    public class RepositorioEstudios : IRepositorioEstudios
    {
        private readonly string connectionString;

        public RepositorioEstudios(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(Estudios objEstudio)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = @"
                INSERT INTO estudios (
                  id_estudio,
                  id_empleado,
                  institucion,
                  tipo_estudio,
                  carrera,
                  grado_obtenido,
                  fecha_inicio,
                  fecha_fin,
                  titulado,
                  num_cedula,
                  promedio,
                  documento,
                  observaciones
                ) VALUES (
                   @id_estudio,
                   @id_empleado,
                   @institucion,
                   @tipo_estudio,
                   @carrera,
                   @grado_obtenido,
                   @fecha_inicio,
                   @fecha_fin,
                   @titulado,
                   @num_cedula,
                   @promedio,
                   @documento,
                   @observaciones
                );";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@id_estudio", objEstudio.id_estudio);
                    insertCommand.Parameters.AddWithValue("@id_empleado", objEstudio.id_empleado);
                    insertCommand.Parameters.AddWithValue("@institucion", objEstudio.institucion);
                    insertCommand.Parameters.AddWithValue("@tipo_estudio", objEstudio.tipo_estudio);
                    insertCommand.Parameters.AddWithValue("@carrera", objEstudio.carrera);
                    insertCommand.Parameters.AddWithValue("@grado_obtenido", objEstudio.grado_obtenido);
                    insertCommand.Parameters.AddWithValue("@fecha_inicio", objEstudio.fecha_inicio);
                    insertCommand.Parameters.AddWithValue("@fecha_fin", objEstudio.fecha_fin);
                    insertCommand.Parameters.AddWithValue("@titulado", objEstudio.titulado);
                    insertCommand.Parameters.AddWithValue("@num_cedula", objEstudio.num_cedula);
                    insertCommand.Parameters.AddWithValue("@promedio", objEstudio.promedio);
                    insertCommand.Parameters.AddWithValue("@documento", objEstudio.documento);
                    insertCommand.Parameters.AddWithValue("@observaciones", objEstudio.observaciones);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<Estudios> ObtenerDetalleAsync(int id_estudio)
        {
            Estudios estudio = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                SELECT 
id_estudio,
                    id_empleado,
                    institucion,
                    tipo_estudio,
                    carrera,
                    grado_obtenido,
                    fecha_inicio,
                    fecha_fin,
                    titulado,
                    num_cedula,
                    promedio,
                    documento,
                    observaciones
                FROM estudios
                WHERE id_estudio = @id_estudio ;";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_estudio", id_estudio);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            estudio = new Estudios
                            {
                                id_estudio = reader.GetInt32("id_estudio"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                institucion = reader["institucion"].ToString(),
                                tipo_estudio = reader["tipo_estudio"].ToString(),
                                carrera = reader["carrera"].ToString(),
                                grado_obtenido = reader["grado_obtenido"].ToString(),
                                fecha_inicio = reader.GetDateTime("fecha_inicio"),
                                fecha_fin = reader.GetDateTime("fecha_fin"),
                                titulado = reader.GetBoolean("titulado"),
                                num_cedula = reader["num_cedula"].ToString(),
                                promedio = reader.GetDecimal("promedio"),
                                documento = reader.IsDBNull(reader.GetOrdinal("documento")) ? null : reader.GetString("documento"),
                                observaciones = reader.GetString("observaciones")
                            };
                        }
                    }
                }
            }

            return estudio;
        }

        public async Task ModificarAsync(Estudios objEstudio)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = @"
                UPDATE estudios SET
                    id_empleado = @id_empleado,
                    institucion = @institucion,
                    tipo_estudio = @tipo_estudio,
                    carrera = @carrera,
                    grado_obtenido = @grado_obtenido,
                    fecha_inicio = @fecha_inicio,
                    fecha_fin = @fecha_fin,
                    titulado = @titulado,
                    num_cedula = @num_cedula,
                    promedio = @promedio,
                    documento = @documento,
                    observaciones = @observaciones
                WHERE id_estudio = @id_estudio;";

                using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_estudio", objEstudio.id_estudio);
                    command.Parameters.AddWithValue("@id_empleado", objEstudio.id_empleado);
                    command.Parameters.AddWithValue("@institucion", objEstudio.institucion);
                    command.Parameters.AddWithValue("@tipo_estudio", objEstudio.tipo_estudio);
                    command.Parameters.AddWithValue("@carrera", objEstudio.carrera);
                    command.Parameters.AddWithValue("@grado_obtenido", objEstudio.grado_obtenido);
                    command.Parameters.AddWithValue("@fecha_inicio", objEstudio.fecha_inicio);
                    command.Parameters.AddWithValue("@fecha_fin", objEstudio.fecha_fin);
                    command.Parameters.AddWithValue("@titulado", objEstudio.titulado);
                    command.Parameters.AddWithValue("@num_cedula", objEstudio.num_cedula);
                    command.Parameters.AddWithValue("@promedio", objEstudio.promedio);
                    command.Parameters.AddWithValue("@documento", objEstudio.documento);
                    command.Parameters.AddWithValue("@observaciones", objEstudio.observaciones);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<Estudios>> ObtenerListado(int id_empleado)
        {
            List<Estudios> listaEstudios = new List<Estudios>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                SELECT 
                    id_estudio,
                    id_empleado,
                    institucion,
                    tipo_estudio,
                    carrera,
                    grado_obtenido,
                    fecha_inicio,
                    fecha_fin,
                    titulado,
                    num_cedula,
                    promedio,
                    documento,
                    observaciones
                FROM estudios where id_empleado=@id_empleado ; ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_empleado", id_empleado);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Estudios estudio = new Estudios
                            {
                                id_estudio = reader.GetInt32("id_estudio"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                institucion = reader["institucion"].ToString(),
                                tipo_estudio = reader["tipo_estudio"].ToString(),
                                carrera = reader["carrera"].ToString(),
                                grado_obtenido = reader["grado_obtenido"].ToString(),
                                fecha_inicio = reader.GetDateTime("fecha_inicio"),
                                fecha_fin = reader.GetDateTime("fecha_fin"),
                                titulado = reader.GetBoolean("titulado"),
                                num_cedula = reader["num_cedula"].ToString(),
                                promedio = reader.GetDecimal("promedio"),
                                documento = reader.IsDBNull(reader.GetOrdinal("documento")) ? null : reader.GetString("documento"),
                                observaciones = reader.GetString("observaciones")
                            
                        };

                            listaEstudios.Add(estudio);
                        }
                    }
                }
            }

            return listaEstudios;
        }

        public async Task Eliminar(int id_estudio)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = "DELETE FROM estudios WHERE id_estudio = @id_estudio;";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_estudio", id_estudio);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<Estudios> ObtenerPorIdAsync(int id_estudio)
        {
            Estudios estudio = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Consulta SQL para obtener los detalles del curso
                string query = @"
            SELECT 
               id_estudio,
                    id_empleado,
                    institucion,
                    tipo_estudio,
                    carrera,
                    grado_obtenido,
                    fecha_inicio,
                    fecha_fin,
                    titulado,
                    num_cedula,
                    promedio,
                    documento,
                    observaciones
            FROM estudios
            WHERE id_estudio = @id_estudio;
        ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@id_estudio", id_estudio);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            estudio = new Estudios
                            {
                                id_estudio = reader.GetInt32("id_estudio"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                institucion = reader["institucion"].ToString(),
                                tipo_estudio = reader["tipo_estudio"].ToString(),
                                carrera = reader["carrera"].ToString(),
                                grado_obtenido = reader["grado_obtenido"].ToString(),
                                fecha_inicio = reader.GetDateTime("fecha_inicio"),
                                fecha_fin = reader.GetDateTime("fecha_fin"),
                                titulado = reader.GetBoolean("titulado"),
                                num_cedula = reader["num_cedula"].ToString(),
                                promedio = reader.GetDecimal("promedio"),
                                documento = reader.IsDBNull(reader.GetOrdinal("documento")) ? null : reader.GetString("documento"),
                                observaciones = reader.GetString("observaciones")
                            

                        };
                        }
                    }
                }
            }

            return estudio;
        }




    }
}
