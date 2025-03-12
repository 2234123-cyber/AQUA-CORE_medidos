using AQUA_CORE.Models.rh;
using MySqlConnector;
using System.Data;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioEvaluaciones
    {
        Task CrearAsync(Evaluaciones evaluacion);
        Task<IEnumerable<Evaluaciones>> ObtenerListado();
        Task<Evaluaciones> ObtenerDetalleAsync(int id_evaluacion);
        Task ModificarAsync(Evaluaciones evaluacion);
        Task Eliminar(int id_evaluacion);
        
    }

    public class RepositorioEvaluaciones : IRepositorioEvaluaciones
    {
        private readonly string connectionString;

        public RepositorioEvaluaciones(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(Evaluaciones evaluacion)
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
                    insertCommand.Parameters.AddWithValue("@id_puesto", evaluacion.id_puesto);
                    insertCommand.Parameters.AddWithValue("@id_supervisor", evaluacion.id_supervisor);
                    insertCommand.Parameters.AddWithValue("@fecha_evaluacion", evaluacion.fecha_evaluacion);
                    insertCommand.Parameters.AddWithValue("@comentario", evaluacion.comentario);
                    insertCommand.Parameters.AddWithValue("@calificacion_general", evaluacion.calificacion_general);
                    insertCommand.Parameters.AddWithValue("@trabajo_equipo", evaluacion.trabajo_equipo);
                    insertCommand.Parameters.AddWithValue("@responsabilidad", evaluacion.responsabilidad);
                    insertCommand.Parameters.AddWithValue("@innovacion", evaluacion.innovacion);
                    insertCommand.Parameters.AddWithValue("@recomendaciones", evaluacion.recomendaciones);
                    insertCommand.Parameters.AddWithValue("@candidato_ascenso", evaluacion.candidato_ascenso);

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
                string query = "SELECT * FROM evaluaciones_puestos WHERE id_evaluacion = @id_evaluacion";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_evaluacion", id_evaluacion);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read()) 
                        {
                            evaluacion = new Evaluaciones
                            {
                                id_evaluacion = reader["id_evaluacion"] != DBNull.Value ? (int)reader["id_evaluacion"] : 0,
                                id_puesto = reader["id_puesto"] != DBNull.Value ? (int)reader["id_puesto"] : 0,
                                id_supervisor = reader["id_supervisor"] != DBNull.Value ? (int)reader["id_supervisor"] : 0,
                                fecha_evaluacion = reader["fecha_evaluacion"] != DBNull.Value ? (DateTime)reader["fecha_evaluacion"] : DateTime.MinValue,
                                comentario = reader["comentario"] != DBNull.Value ? reader["comentario"].ToString() : string.Empty,
                                calificacion_general = reader["calificacion_general"] != DBNull.Value ? (decimal)reader["calificacion_general"] : 0,
                                trabajo_equipo = reader["trabajo_equipo"] != DBNull.Value ? (decimal)reader["trabajo_equipo"] : 0,
                                responsabilidad = reader["responsabilidad"] != DBNull.Value ? (decimal)reader["responsabilidad"] : 0,
                                innovacion = reader["innovacion"] != DBNull.Value ? (decimal)reader["innovacion"] : 0,
                                recomendaciones = reader["recomendaciones"] != DBNull.Value ? reader["recomendaciones"].ToString() : string.Empty,
                                candidato_ascenso = reader["candidato_ascenso"] != DBNull.Value ? (bool)reader["candidato_ascenso"] : false
                            };
                        }
                        else
                        {
                            evaluacion = null; // O maneja el caso de que no haya datos
                        }

                    }
                }
            }
            return evaluacion;
        }

        public async Task<IEnumerable<Evaluaciones>> ObtenerListado()
        {
            List<Evaluaciones> lista = new List<Evaluaciones>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT * FROM evaluaciones_puestos";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new Evaluaciones
                            {
                                id_evaluacion = (int)reader["id_evaluacion"],
                                id_puesto = (int)reader["id_puesto"],
                                id_supervisor = (int)reader["id_supervisor"],
                                fecha_evaluacion = (DateTime)reader["fecha_evaluacion"],
                                comentario = reader["comentario"].ToString(),
                                calificacion_general = (decimal)reader["calificacion_general"],
                                trabajo_equipo = (decimal)reader["trabajo_equipo"],
                                responsabilidad = (decimal)reader["responsabilidad"],
                                innovacion = (decimal)reader["innovacion"],
                                recomendaciones = reader["recomendaciones"].ToString(),
                                candidato_ascenso = (bool)reader["candidato_ascenso"]
                            });
                        }
                    }
                }
            }
            return lista;
        }



        public async Task ModificarAsync(Evaluaciones evaluacion)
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
                    command.Parameters.AddWithValue("@id_evaluacion", evaluacion.id_evaluacion);
                    command.Parameters.AddWithValue("@id_puesto", evaluacion.id_puesto);
                    command.Parameters.AddWithValue("@id_supervisor", evaluacion.id_supervisor);
                    command.Parameters.AddWithValue("@fecha_evaluacion", evaluacion.fecha_evaluacion);
                    command.Parameters.AddWithValue("@comentario", evaluacion.comentario);
                    command.Parameters.AddWithValue("@calificacion_general", evaluacion.calificacion_general);
                    command.Parameters.AddWithValue("@trabajo_equipo", evaluacion.trabajo_equipo);
                    command.Parameters.AddWithValue("@responsabilidad", evaluacion.responsabilidad);
                    command.Parameters.AddWithValue("@innovacion", evaluacion.innovacion);
                    command.Parameters.AddWithValue("@recomendaciones", evaluacion.recomendaciones);
                    command.Parameters.AddWithValue("@candidato_ascenso", evaluacion.candidato_ascenso);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }


        public async Task Eliminar(int id_evaluacion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string deleteQuery = "DELETE FROM evaluaciones_puestos WHERE id_evaluacion = @id_evaluacion;";

                using (MySqlCommand command = new MySqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_evaluacion", id_evaluacion);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }


    }
}
