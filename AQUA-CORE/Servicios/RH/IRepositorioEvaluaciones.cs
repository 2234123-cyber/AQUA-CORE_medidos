using AQUA_CORE.Models.rh;
using MySqlConnector;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioEvaluaciones
    {
        Task CrearAsync(Evaluaciones objEvaluacion);
        Task<IEnumerable<Evaluaciones>> ObtenerListado(int id_empleado);
        Task<Evaluaciones> ObtenerDetalleAsync(int id_evaluacion);
        Task ModificarAsync(Evaluaciones objEvaluacion);
        Task Eliminar(int id_evaluacion);
        Task<Evaluaciones> ObtenerPorIdAsync(int id_evaluacion);
    }

    public class RepositorioEvaluaciones : IRepositorioEvaluaciones
    {
        private readonly string connectionString;

        public RepositorioEvaluaciones(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(Evaluaciones objEvaluacion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = @"
                    INSERT INTO evaluaciones_puestos (
                        id_puesto,
                        id_supervisor,
                        fecha_evaluacion,
                        comentario,
                        calificacion_general,
                        trabajo_equipo,
                        responsabilidad,
                        innovacion,
                        recomendaciones,
                        candidato_ascenso
                    ) VALUES (
                        @id_puesto,
                        @id_supervisor,
                        @fecha_evaluacion,
                        @comentario,
                        @calificacion_general,
                        @trabajo_equipo,
                        @responsabilidad,
                        @innovacion,
                        @recomendaciones,
                        @candidato_ascenso
                    );";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@id_puesto", objEvaluacion.id_puesto);
                    insertCommand.Parameters.AddWithValue("@id_supervisor", objEvaluacion.id_supervisor);
                    insertCommand.Parameters.AddWithValue("@fecha_evaluacion", objEvaluacion.fecha_evaluacion);
                    insertCommand.Parameters.AddWithValue("@comentario", objEvaluacion.comentario);
                    insertCommand.Parameters.AddWithValue("@calificacion_general", objEvaluacion.calificacion_general);
                    insertCommand.Parameters.AddWithValue("@trabajo_equipo", objEvaluacion.trabajo_equipo);
                    insertCommand.Parameters.AddWithValue("@responsabilidad", objEvaluacion.responsabilidad);
                    insertCommand.Parameters.AddWithValue("@innovacion", objEvaluacion.innovacion);
                    insertCommand.Parameters.AddWithValue("@recomendaciones", objEvaluacion.recomendaciones);
                    insertCommand.Parameters.AddWithValue("@candidato_ascenso", objEvaluacion.candidato_ascenso);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<Evaluaciones> ObtenerDetalleAsync(int id_evaluacion)
        {
            Evaluaciones evaluacion = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT 
                        id_evaluacion,
                        id_puesto,
                        id_supervisor,
                        fecha_evaluacion,
                        comentario,
                        calificacion_general,
                        trabajo_equipo,
                        responsabilidad,
                        innovacion,
                        recomendaciones,
                        candidato_ascenso
                    FROM evaluaciones_puestos
                    WHERE id_evaluacion = @id_evaluacion;";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_evaluacion", id_evaluacion);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            evaluacion = new Evaluaciones
                            {
                                id_evaluacion = reader.GetInt32("id_evaluacion"),
                                id_puesto = reader.GetInt32("id_puesto"),
                                id_supervisor = reader.GetInt32("id_supervisor"),
                                fecha_evaluacion = reader.GetDateTime("fecha_evaluacion"),
                                comentario = reader["comentario"].ToString(),
                                calificacion_general = reader.GetDecimal("calificacion_general"),
                                trabajo_equipo = reader.GetDecimal("trabajo_equipo"),
                                responsabilidad = reader.GetDecimal("responsabilidad"),
                                innovacion = reader.GetDecimal("innovacion"),
                                recomendaciones = reader["recomendaciones"].ToString(),
                                candidato_ascenso = reader.GetBoolean("candidato_ascenso")
                            };
                        }
                    }
                }
            }

            return evaluacion;
        }

        public async Task ModificarAsync(Evaluaciones objEvaluacion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = @"
                    UPDATE evaluaciones_puestos SET
                        id_puesto = @id_puesto,
                        id_supervisor = @id_supervisor,
                        fecha_evaluacion = @fecha_evaluacion,
                        comentario = @comentario,
                        calificacion_general = @calificacion_general,
                        trabajo_equipo = @trabajo_equipo,
                        responsabilidad = @responsabilidad,
                        innovacion = @innovacion,
                        recomendaciones = @recomendaciones,
                        candidato_ascenso = @candidato_ascenso
                    WHERE id_evaluacion = @id_evaluacion;";

                using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_puesto", objEvaluacion.id_puesto);
                    command.Parameters.AddWithValue("@id_supervisor", objEvaluacion.id_supervisor);
                    command.Parameters.AddWithValue("@fecha_evaluacion", objEvaluacion.fecha_evaluacion);
                    command.Parameters.AddWithValue("@comentario", objEvaluacion.comentario);
                    command.Parameters.AddWithValue("@calificacion_general", objEvaluacion.calificacion_general);
                    command.Parameters.AddWithValue("@trabajo_equipo", objEvaluacion.trabajo_equipo);
                    command.Parameters.AddWithValue("@responsabilidad", objEvaluacion.responsabilidad);
                    command.Parameters.AddWithValue("@innovacion", objEvaluacion.innovacion);
                    command.Parameters.AddWithValue("@recomendaciones", objEvaluacion.recomendaciones);
                    command.Parameters.AddWithValue("@candidato_ascenso", objEvaluacion.candidato_ascenso);
                    command.Parameters.AddWithValue("@id_evaluacion", objEvaluacion.id_evaluacion);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<Evaluaciones>> ObtenerListado(int id_empleado)
        {
            List<Evaluaciones> listaEvaluaciones = new List<Evaluaciones>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT 
                        id_evaluacion,
                        id_puesto,
                        id_supervisor,
                        fecha_evaluacion,
                        comentario,
                        calificacion_general,
                        trabajo_equipo,
                        responsabilidad,
                        innovacion,
                        recomendaciones,
                        candidato_ascenso
                    FROM evaluaciones_puestos
                    WHERE id_supervisor = @id_supervisor
                    ORDER BY fecha_evaluacion DESC;";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_supervisor", id_empleado);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Evaluaciones evaluacion = new Evaluaciones
                            {
                                id_evaluacion = reader.GetInt32("id_evaluacion"),
                                id_puesto = reader.GetInt32("id_puesto"),
                                id_supervisor = reader.GetInt32("id_supervisor"),
                                fecha_evaluacion = reader.GetDateTime("fecha_evaluacion"),
                                comentario = reader["comentario"].ToString(),
                                calificacion_general = reader.GetDecimal("calificacion_general"),
                                trabajo_equipo = reader.GetDecimal("trabajo_equipo"),
                                responsabilidad = reader.GetDecimal("responsabilidad"),
                                innovacion = reader.GetDecimal("innovacion"),
                                recomendaciones = reader["recomendaciones"].ToString(),
                                candidato_ascenso = reader.GetBoolean("candidato_ascenso")
                            };

                            listaEvaluaciones.Add(evaluacion);
                        }
                    }
                }
            }

            return listaEvaluaciones;
        }

        public async Task Eliminar(int id_evaluacion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM evaluaciones_puestos WHERE id_evaluacion = @id_evaluacion";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_evaluacion", id_evaluacion);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<Evaluaciones> ObtenerPorIdAsync(int id_evaluacion)
        {
            Evaluaciones evaluacion = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT 
                        id_evaluacion,
                        id_puesto,
                        id_supervisor,
                        fecha_evaluacion,
                        comentario,
                        calificacion_general,
                        trabajo_equipo,
                        responsabilidad,
                        innovacion,
                        recomendaciones,
                        candidato_ascenso
                    FROM evaluaciones_puestos
                    WHERE id_evaluacion = @id_evaluacion;";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_evaluacion", id_evaluacion);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            evaluacion = new Evaluaciones
                            {
                                id_evaluacion = reader.GetInt32("id_evaluacion"),
                                id_puesto = reader.GetInt32("id_puesto"),
                                id_supervisor = reader.GetInt32("id_supervisor"),
                                fecha_evaluacion = reader.GetDateTime("fecha_evaluacion"),
                                comentario = reader["comentario"].ToString(),
                                calificacion_general = reader.GetDecimal("calificacion_general"),
                                trabajo_equipo = reader.GetDecimal("trabajo_equipo"),
                                responsabilidad = reader.GetDecimal("responsabilidad"),
                                innovacion = reader.GetDecimal("innovacion"),
                                recomendaciones = reader["recomendaciones"].ToString(),
                                candidato_ascenso = reader.GetBoolean("candidato_ascenso")
                            };
                        }
                    }
                }
            }

            return evaluacion;
        }
    }
}
