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
                  observaciones,
                  ruta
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
                   @observaciones,
                   @ruta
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
                    insertCommand.Parameters.AddWithValue("@ruta", objEstudio.ruta);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<Estudios> ObtenerDetalleAsync(int id_estudio)
        {
            Estudios objEstudio = null;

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
                observaciones,
                ruta
            FROM estudios
            WHERE id_estudio = @id_estudio;";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_estudio", id_estudio);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            objEstudio = new Estudios
                            {
                                id_estudio = (int)reader["id_estudio"],
                                id_empleado = (int)reader["id_empleado"],
                                institucion = reader["institucion"] != DBNull.Value ? (string)reader["institucion"] : null,
                                tipo_estudio = reader["tipo_estudio"] != DBNull.Value ? (string)reader["tipo_estudio"] : null,
                                carrera = reader["carrera"] != DBNull.Value ? (string)reader["carrera"] : null,
                                grado_obtenido = reader["grado_obtenido"] != DBNull.Value ? (string)reader["grado_obtenido"] : null,
                                fecha_inicio = (DateTime)reader["fecha_inicio"],
                                fecha_fin = (DateTime)reader["fecha_fin"],
                                titulado = (bool)reader["titulado"],
                                num_cedula = reader["num_cedula"] != DBNull.Value ? (string)reader["num_cedula"] : null,
                                promedio = reader["promedio"] != DBNull.Value ? (decimal)reader["promedio"] : 0,
                                documento = reader["documento"] != DBNull.Value ? (string)reader["documento"] : null,
                                observaciones = reader["observaciones"] != DBNull.Value ? (string)reader["observaciones"] : null,
                                ruta = reader["ruta"] == DBNull.Value ? "" : (string)reader["ruta"]
                            };
                        }
                    }
                }
            }

            return objEstudio;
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
                    observaciones = @observaciones,
                    ruta = @ruta
                WHERE id_estudio = @id_estudio;";

                using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_estudio", objEstudio.id_estudio);
                    command.Parameters.AddWithValue("@id_empleado", objEstudio.id_empleado);
                    command.Parameters.AddWithValue("@institucion", objEstudio.institucion ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@tipo_estudio", objEstudio.tipo_estudio ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@carrera", objEstudio.carrera ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@grado_obtenido", objEstudio.grado_obtenido ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@fecha_inicio", objEstudio.fecha_inicio);
                    command.Parameters.AddWithValue("@fecha_fin", objEstudio.fecha_fin);
                    command.Parameters.AddWithValue("@titulado", objEstudio.titulado);
                    command.Parameters.AddWithValue("@num_cedula", objEstudio.num_cedula ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@promedio", objEstudio.promedio);
                    command.Parameters.AddWithValue("@documento", objEstudio.documento ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@observaciones", objEstudio.observaciones ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@ruta", objEstudio.ruta ?? (object)DBNull.Value);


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
                    observaciones,
                    ruta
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
                                id_estudio = (int)reader["id_estudio"],
                                id_empleado = (int)reader["id_empleado"],
                                institucion = reader["institucion"] != DBNull.Value ? (string)reader["institucion"] : null,
                                tipo_estudio = reader["tipo_estudio"] != DBNull.Value ? (string)reader["tipo_estudio"] : null,
                                carrera = reader["carrera"] != DBNull.Value ? (string)reader["carrera"] : null,
                                grado_obtenido = reader["grado_obtenido"] != DBNull.Value ? (string)reader["grado_obtenido"] : null,
                                fecha_inicio = (DateTime)reader["fecha_inicio"],
                                fecha_fin = (DateTime)reader["fecha_fin"],
                                titulado = (bool)reader["titulado"],
                                num_cedula = reader["num_cedula"] != DBNull.Value ? (string)reader["num_cedula"] : null,
                                promedio = reader["promedio"] != DBNull.Value ? (decimal)reader["promedio"] : 0,
                                documento = reader["documento"] != DBNull.Value ? (string)reader["documento"] : null,
                                observaciones = reader["observaciones"] != DBNull.Value ? (string)reader["observaciones"] : null,
                                ruta = reader["ruta"] == DBNull.Value ? "" : (string)reader["ruta"]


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
                    observaciones,
                   ruta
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
                                id_estudio = reader["id_estudio"] == DBNull.Value ? 0 : (int)reader["id_estudio"],
                                id_empleado = reader["id_empleado"] == DBNull.Value ? 0 : (int)reader["id_empleado"],
                                institucion = reader["institucion"] == DBNull.Value ? "" : (string)reader["institucion"],
                                tipo_estudio = reader["tipo_estudio"] == DBNull.Value ? "" : (string)reader["tipo_estudio"],
                                carrera = reader["carrera"] == DBNull.Value ? "" : (string)reader["carrera"],
                                grado_obtenido = reader["grado_obtenido"] == DBNull.Value ? "" : (string)reader["grado_obtenido"],
                                fecha_inicio = reader["fecha_inicio"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["fecha_inicio"],
                                fecha_fin = reader["fecha_fin"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["fecha_fin"],
                                titulado = reader["titulado"] == DBNull.Value ? false : (bool)reader["titulado"],
                                num_cedula = reader["num_cedula"] == DBNull.Value ? "" : (string)reader["num_cedula"],
                                promedio = reader["promedio"] == DBNull.Value ? 0 : (decimal)reader["promedio"],
                                documento = reader["documento"] == DBNull.Value ? "" : (string)reader["documento"],
                                observaciones = reader["observaciones"] == DBNull.Value ? "" : (string)reader["observaciones"],
                                ruta = reader["ruta"] == DBNull.Value ? "" : (string)reader["ruta"]



                            };
                        }
                    }
                }
            }

            return estudio;
        }




    }
}
