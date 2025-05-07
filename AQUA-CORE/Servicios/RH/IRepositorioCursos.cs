using AQUA_CORE.Models.rh;

using MySqlConnector;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioCursos
    {

        Task CrearAsync(Cursos objCurso);
        Task<IEnumerable<Cursos>> ObtenerListado(int id_empleado);
        Task<Cursos> ObtenerDetalleAsync(int id_curso);
        Task ModificarAsync(Cursos objCurso);
        Task Eliminar(int id_curso);

        Task<Cursos> ObtenerPorIdAsync(int id_curso);
        Task ActualizarAsync(int id_curso);
       
    }

    public class RepositorioCursos : IRepositorioCursos
    {
        private readonly string connectionString;

        public RepositorioCursos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(Cursos objCursos)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = @"
            INSERT INTO cursos (
                id_empleado,
                institucion,
                fecha,
                horas,
                tipo,
                titulo,
                descripcion,
                documento,
                ruta
            ) VALUES (
                @id_empleado,
                @institucion,
                @fecha,
                @horas,
                @tipo,
                @titulo,
                @descripcion,
                @documento,
                @ruta
            );";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    // Parámetros obligatorios
                    insertCommand.Parameters.AddWithValue("@id_empleado", objCursos.id_empleado);
                    insertCommand.Parameters.AddWithValue("@institucion", objCursos.institucion);
                    insertCommand.Parameters.AddWithValue("@fecha", objCursos.fecha);
                    insertCommand.Parameters.AddWithValue("@horas", objCursos.horas);
                    insertCommand.Parameters.AddWithValue("@tipo", objCursos.tipo);
                    insertCommand.Parameters.AddWithValue("@titulo", objCursos.titulo);
                    insertCommand.Parameters.AddWithValue("@descripcion", objCursos.descripcion);
                    insertCommand.Parameters.AddWithValue("@documento", objCursos.documento);
                    insertCommand.Parameters.AddWithValue("@ruta", objCursos.ruta);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<Cursos> ObtenerDetalleAsync(int id_curso)
        {
            Cursos curso = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
        SELECT 
            id_curso,
            id_empleado,
            institucion,
            fecha,
            horas,
            tipo,
            titulo,
            descripcion,
            documento,
            ruta
            
        FROM cursos
        WHERE  id_curso = @id_curso ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_curso", id_curso);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            curso = new Cursos
                            {
                                id_curso = reader.GetInt32("id_curso"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                institucion = reader["institucion"].ToString(),
                                fecha = reader.GetDateTime("fecha"),
                                horas = reader.GetInt32("horas"),
                                tipo = reader["tipo"].ToString(),
                                titulo = reader["titulo"].ToString(),
                                descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion"),
                                documento = reader.IsDBNull(reader.GetOrdinal("documento")) ? null : reader.GetString("documento"),
                                ruta = reader.IsDBNull(reader.GetOrdinal("ruta")) ? null : reader.GetString("ruta")
                            };
                        }
                    }
                }
            }
            return curso;
        }

        public async Task ModificarAsync(Cursos objCurso)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = @"
        UPDATE cursos SET
            id_empleado = @id_empleado,
            institucion = @institucion,
            fecha = @fecha,
            horas = @horas,
            tipo = @tipo,
            titulo = @titulo,
            descripcion = @descripcion,
            documento = @documento,
            ruta = @ruta
        WHERE id_curso = @id_curso;
        ";

                using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_empleado", objCurso.id_empleado);
                    command.Parameters.AddWithValue("@institucion", objCurso.institucion);
                    command.Parameters.AddWithValue("@fecha", objCurso.fecha);
                    command.Parameters.AddWithValue("@horas", objCurso.horas);
                    command.Parameters.AddWithValue("@tipo", objCurso.tipo);
                    command.Parameters.AddWithValue("@titulo", objCurso.titulo);
                    command.Parameters.AddWithValue("@descripcion", (object)objCurso.descripcion ?? DBNull.Value);
                    command.Parameters.AddWithValue("@documento", (object)objCurso.documento ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ruta", (object)objCurso.ruta ?? DBNull.Value);
                    command.Parameters.AddWithValue("@id_curso", objCurso.id_curso);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ActualizarAsync(Cursos objCurso)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = @"
            UPDATE cursos SET
                documento = NULL,
                ruta = NULL
            WHERE id_curso = @id_curso;
        ";

                using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_curso", objCurso.id_curso);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }
        public async Task<IEnumerable<Cursos>> ObtenerListado(int id_empleado)
        {
            List<Cursos> listaCursos = new List<Cursos>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
            SELECT 
                id_curso,
                id_empleado,
                institucion,
                fecha,
                horas,
                tipo,
                titulo,
                descripcion,
                documento,
                ruta
            FROM cursos where id_empleado=@id_empleado
            ORDER BY fecha DESC;
        ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_empleado", id_empleado);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                       

                        while (await reader.ReadAsync())
                        {
                            Cursos curso = new Cursos
                            {
                                id_curso = reader.GetInt32("id_curso"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                institucion = reader["institucion"].ToString(),
                                fecha = reader.GetDateTime("fecha"),
                                horas = reader.GetInt32("horas"),
                                tipo = reader["tipo"].ToString(),
                                titulo = reader["titulo"].ToString(),
                                descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion"),
                                documento = reader.IsDBNull(reader.GetOrdinal("documento")) ? null : reader.GetString("documento"),
                                ruta = reader.IsDBNull(reader.GetOrdinal("ruta")) ? null : reader.GetString("ruta")
                            };

                            listaCursos.Add(curso);
                        }
                    }
                }
            }
            return listaCursos;
        }
        public async Task Eliminar(int id_curso)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM cursos WHERE id_curso = @id_curso";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_curso", id_curso);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<Cursos> ObtenerPorIdAsync(int id_curso)
        {
            Cursos curso = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Consulta SQL para obtener los detalles del curso
                string query = @"
            SELECT 
                id_curso,
                id_empleado,
                institucion,
                fecha,
                horas,
                tipo,
                titulo,
                descripcion,
                documento,
                ruta
            FROM cursos
            WHERE id_curso = @id_curso;
        ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    
                    command.Parameters.AddWithValue("@id_curso", id_curso);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            curso = new Cursos
                            {
                                id_curso = reader.GetInt32("id_curso"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                institucion = reader["institucion"].ToString(),
                                fecha = reader.GetDateTime("fecha"),
                                horas = reader.GetInt32("horas"),
                                tipo = reader["tipo"].ToString(),
                                titulo = reader["titulo"].ToString(),
                                descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion"),
                                documento = reader.IsDBNull(reader.GetOrdinal("documento")) ? null : reader.GetString("documento"),
                                ruta = reader.IsDBNull(reader.GetOrdinal("ruta")) ? null : reader.GetString("ruta")
                            };
                        }
                    }
                }
            }
            return curso;
        }

        public Task ActualizarAsync(int id_curso)
        {
            throw new NotImplementedException();
        }
    }
}

