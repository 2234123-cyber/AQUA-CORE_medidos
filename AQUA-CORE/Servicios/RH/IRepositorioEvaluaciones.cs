using AQUA_CORE.Models.rh;
using MySqlConnector;
using System.Data;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioEvaluaciones
    {
        Task CrearAsync(Evaluaciones evaluacion);
        Task<IEnumerable<Evaluaciones>> ObtenerListado();
        Task<Evaluaciones> ObtenerDetalleAsync(int id_evaluacion);
        Task ModificarAsync(Evaluaciones evaluacion);
        Task Eliminar(int id_evaluacion);
        Task<IEnumerable<Evaluacionesresumen>> ObtenerResumen();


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
                    id_empleado,
                    id_evaluador,
                    fecha_evaluacion,
                    ser_actitud,
                    ser_compromiso,
                    ser_responsabilidad,
                    ser_trabajo_equipo,
                    hacer_calidad,
                    hacer_desempeno,
                    hacer_productividad,
                    saber_adaptabilidad,
                    saber_innovacion,
                    saber_tecnica,
                    calificacion_general,
                    comentario,
                    recomendaciones,
                    candidato_ascenso,
                    documento,
                    ruta
                ) VALUES (
                    @id_empleado,
                    @id_evaluador,
                    @fecha_evaluacion,
                    @ser_actitud,
                    @ser_compromiso,
                    @ser_responsabilidad,
                    @ser_trabajo_equipo,
                    @hacer_calidad,
                    @hacer_desempeno,
                    @hacer_productividad,
                    @saber_adaptabilidad,
                    @saber_innovacion,
                    @saber_tecnica,
                    @calificacion_general,
                    @comentario,
                    @recomendaciones,
                    @candidato_ascenso,
                    @documento,
                    @ruta
                );";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@id_empleado", evaluacion.id_empleado);
                    insertCommand.Parameters.AddWithValue("@id_evaluador", evaluacion.id_evaluador);
                    insertCommand.Parameters.AddWithValue("@fecha_evaluacion", evaluacion.fecha_evaluacion);
                    insertCommand.Parameters.AddWithValue("@ser_actitud", evaluacion.ser_actitud);
                    insertCommand.Parameters.AddWithValue("@ser_compromiso", evaluacion.ser_compromiso);
                    insertCommand.Parameters.AddWithValue("@ser_responsabilidad", evaluacion.ser_responsabilidad);
                    insertCommand.Parameters.AddWithValue("@ser_trabajo_equipo", evaluacion.ser_trabajo_equipo);
                    insertCommand.Parameters.AddWithValue("@hacer_calidad", evaluacion.hacer_calidad);
                    insertCommand.Parameters.AddWithValue("@hacer_desempeno", evaluacion.hacer_desempeno);
                    insertCommand.Parameters.AddWithValue("@hacer_productividad", evaluacion.hacer_productividad);
                    insertCommand.Parameters.AddWithValue("@saber_adaptabilidad", evaluacion.saber_adaptabilidad);
                    insertCommand.Parameters.AddWithValue("@saber_innovacion", evaluacion.saber_innovacion);
                    insertCommand.Parameters.AddWithValue("@saber_tecnica", evaluacion.saber_tecnica);
                    insertCommand.Parameters.AddWithValue("@calificacion_general", evaluacion.calificacion_general);
                    insertCommand.Parameters.AddWithValue("@comentario", evaluacion.comentario);
                    insertCommand.Parameters.AddWithValue("@recomendaciones", evaluacion.recomendaciones);
                    insertCommand.Parameters.AddWithValue("@candidato_ascenso", evaluacion.candidato_ascenso);
                    insertCommand.Parameters.AddWithValue("@documento", evaluacion.documento);
                    insertCommand.Parameters.AddWithValue("@ruta", evaluacion.ruta);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<Evaluaciones> ObtenerDetalleAsync(int idEvaluacion)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            const string sql = @"
        SELECT *
        FROM evaluaciones_puestos
        WHERE id_evaluacion = @idEvaluacion;
    ";

            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.Add("@idEvaluacion", MySqlDbType.Int32).Value = idEvaluacion;

            using var reader = await cmd.ExecuteReaderAsync();
            if (!reader.Read()) return null;

            return MapEvaluacion(reader);
        }

        private Evaluaciones MapEvaluacion(MySqlDataReader r)
        {
            // Obtén ordinales para no buscar el nombre cada vez
            int ordIdEval = r.GetOrdinal("id_evaluacion");
            int ordIdEmp = r.GetOrdinal("id_empleado");
            int ordIdEvalr = r.GetOrdinal("id_evaluador");
            int ordFecha = r.GetOrdinal("fecha_evaluacion");
            int ordSerAct = r.GetOrdinal("ser_actitud");
            int ordSerComp = r.GetOrdinal("ser_compromiso");
            int ordSerResp = r.GetOrdinal("ser_responsabilidad");
            int ordSerTeam = r.GetOrdinal("ser_trabajo_equipo");
            int ordHacQual = r.GetOrdinal("hacer_calidad");
            int ordHacDesem = r.GetOrdinal("hacer_desempeno");
            int ordHacProd = r.GetOrdinal("hacer_productividad");
            int ordSabAdapt = r.GetOrdinal("saber_adaptabilidad");
            int ordSabInnov = r.GetOrdinal("saber_innovacion");
            int ordSabTec = r.GetOrdinal("saber_tecnica");
            int ordCalGen = r.GetOrdinal("calificacion_general");
            int ordComent = r.GetOrdinal("comentario");
            int ordRecom = r.GetOrdinal("recomendaciones");
            int ordCandidato = r.GetOrdinal("candidato_ascenso");
            int ordDoc = r.GetOrdinal("documento");
            int ordRuta = r.GetOrdinal("ruta");

            return new Evaluaciones
            {
                id_evaluacion = (int)(r.IsDBNull(ordIdEval) ? 0m : r.GetInt32(ordIdEval)),
                id_empleado = r.IsDBNull(ordIdEmp) ? 0 : r.GetInt32(ordIdEmp),
                id_evaluador = r.IsDBNull(ordIdEvalr) ? 0 : r.GetInt32(ordIdEvalr),
                fecha_evaluacion = r.IsDBNull(ordFecha) ? DateTime.MinValue : r.GetDateTime(ordFecha),

                ser_actitud = r.IsDBNull(ordSerAct) ? 0m : r.GetDecimal(ordSerAct),
                ser_compromiso = r.IsDBNull(ordSerComp) ? 0m : r.GetDecimal(ordSerComp),
                ser_responsabilidad = r.IsDBNull(ordSerResp) ? 0m : r.GetDecimal(ordSerResp),
                ser_trabajo_equipo = r.IsDBNull(ordSerTeam) ? 0m : r.GetDecimal(ordSerTeam),

                hacer_calidad = r.IsDBNull(ordHacQual) ? 0m : r.GetDecimal(ordHacQual),
                hacer_desempeno = r.IsDBNull(ordHacDesem) ? 0m : r.GetDecimal(ordHacDesem),
                hacer_productividad = r.IsDBNull(ordHacProd) ? 0m : r.GetDecimal(ordHacProd),

                saber_adaptabilidad = r.IsDBNull(ordSabAdapt) ? 0m : r.GetDecimal(ordSabAdapt),
                saber_innovacion = r.IsDBNull(ordSabInnov) ? 0m : r.GetDecimal(ordSabInnov),
                saber_tecnica = r.IsDBNull(ordSabTec) ? 0m : r.GetDecimal(ordSabTec),

                calificacion_general = r.IsDBNull(ordCalGen) ? 0m : r.GetDecimal(ordCalGen),

                comentario = r.IsDBNull(ordComent) ? string.Empty : r.GetString(ordComent),
                recomendaciones = r.IsDBNull(ordRecom) ? string.Empty : r.GetString(ordRecom),

                candidato_ascenso = r.IsDBNull(ordCandidato) ? false : r.GetBoolean(ordCandidato),

                documento = r.IsDBNull(ordDoc) ? null : r.GetString(ordDoc),
                ruta = r.IsDBNull(ordRuta) ? null : r.GetString(ordRuta)
            };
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
                                id_evaluacion = reader["id_evaluacion"] != DBNull.Value ? (int)reader["id_evaluacion"] : 0,
                                id_empleado = reader["id_empleado"] != DBNull.Value ? (int)reader["id_empleado"] : 0,
                                id_evaluador = reader["id_evaluador"] != DBNull.Value ? (int)reader["id_evaluador"] : 0,
                                fecha_evaluacion = reader["fecha_evaluacion"] != DBNull.Value ? (DateTime)reader["fecha_evaluacion"] : DateTime.MinValue,
                                ser_actitud = reader["ser_actitud"] != DBNull.Value ? (decimal)reader["ser_actitud"] : 0,
                                ser_compromiso = reader["ser_compromiso"] != DBNull.Value ? (decimal)reader["ser_compromiso"] : 0,
                                ser_responsabilidad = reader["ser_responsabilidad"] != DBNull.Value ? (decimal)reader["ser_responsabilidad"] : 0,
                                ser_trabajo_equipo = reader["ser_trabajo_equipo"] != DBNull.Value ? (decimal)reader["ser_trabajo_equipo"] : 0,
                                hacer_calidad = reader["hacer_calidad"] != DBNull.Value ? (decimal)reader["hacer_calidad"] : 0,
                                hacer_desempeno = reader["hacer_desempeno"] != DBNull.Value ? (decimal)reader["hacer_desempeno"] : 0,
                                hacer_productividad = reader["hacer_productividad"] != DBNull.Value ? (decimal)reader["hacer_productividad"] : 0,
                                saber_adaptabilidad = reader["saber_adaptabilidad"] != DBNull.Value ? (decimal)reader["saber_adaptabilidad"] : 0,
                                saber_innovacion = reader["saber_innovacion"] != DBNull.Value ? (decimal)reader["saber_innovacion"] : 0,
                                saber_tecnica = reader["saber_tecnica"] != DBNull.Value ? (decimal)reader["saber_tecnica"] : 0,
                                calificacion_general = reader["calificacion_general"] != DBNull.Value ? (decimal)reader["calificacion_general"] : 0,
                                comentario = reader["comentario"] != DBNull.Value ? reader["comentario"].ToString() : string.Empty,
                                recomendaciones = reader["recomendaciones"] != DBNull.Value ? reader["recomendaciones"].ToString() : string.Empty,
                                candidato_ascenso = reader["candidato_ascenso"] != DBNull.Value ? (bool)reader["candidato_ascenso"] : false,
                                documento = reader["documento"] != DBNull.Value ? reader["documento"].ToString() : string.Empty,
                                ruta = reader["ruta"] != DBNull.Value ? reader["ruta"].ToString() : string.Empty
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
            id_empleado = @id_empleado,
            id_evaluador = @id_evaluador,
            fecha_evaluacion = @fecha_evaluacion,
            ser_actitud = @ser_actitud,
            ser_compromiso = @ser_compromiso,
            ser_responsabilidad = @ser_responsabilidad,
            ser_trabajo_equipo = @ser_trabajo_equipo,
            hacer_calidad = @hacer_calidad,
            hacer_desempeno = @hacer_desempeno,
            hacer_productividad = @hacer_productividad,
            saber_adaptabilidad = @saber_adaptabilidad,
            saber_innovacion = @saber_innovacion,
            saber_tecnica = @saber_tecnica,
            calificacion_general = @calificacion_general,
            comentario = @comentario,
            recomendaciones = @recomendaciones,
            candidato_ascenso = @candidato_ascenso,
            documento = @documento,
            ruta = @ruta
        WHERE id_evaluacion = @id_evaluacion;";

                using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_evaluacion", evaluacion.id_evaluacion);
                    command.Parameters.AddWithValue("@id_empleado", evaluacion.id_empleado);
                    command.Parameters.AddWithValue("@id_evaluador", evaluacion.id_evaluador);
                    command.Parameters.AddWithValue("@fecha_evaluacion", evaluacion.fecha_evaluacion);
                    command.Parameters.AddWithValue("@ser_actitud", evaluacion.ser_actitud);
                    command.Parameters.AddWithValue("@ser_compromiso", evaluacion.ser_compromiso);
                    command.Parameters.AddWithValue("@ser_responsabilidad", evaluacion.ser_responsabilidad);
                    command.Parameters.AddWithValue("@ser_trabajo_equipo", evaluacion.ser_trabajo_equipo);
                    command.Parameters.AddWithValue("@hacer_calidad", evaluacion.hacer_calidad);
                    command.Parameters.AddWithValue("@hacer_desempeno", evaluacion.hacer_desempeno);
                    command.Parameters.AddWithValue("@hacer_productividad", evaluacion.hacer_productividad);
                    command.Parameters.AddWithValue("@saber_adaptabilidad", evaluacion.saber_adaptabilidad);
                    command.Parameters.AddWithValue("@saber_innovacion", evaluacion.saber_innovacion);
                    command.Parameters.AddWithValue("@saber_tecnica", evaluacion.saber_tecnica);
                    command.Parameters.AddWithValue("@calificacion_general", evaluacion.calificacion_general);
                    command.Parameters.AddWithValue("@comentario", evaluacion.comentario);
                    command.Parameters.AddWithValue("@recomendaciones", evaluacion.recomendaciones);
                    command.Parameters.AddWithValue("@candidato_ascenso", evaluacion.candidato_ascenso);
                    command.Parameters.AddWithValue("@documento", evaluacion.documento);
                    command.Parameters.AddWithValue("@ruta", evaluacion.ruta);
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
        public async Task<IEnumerable<Evaluacionesresumen>> ObtenerResumen()
        {
            var lista = new List<Evaluacionesresumen>();
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string query = @"
        SELECT 
            e.id_evaluacion,
            e.id_empleado,
            e.id_evaluador,
            emp.nombre_completo AS empleado,
            eval.nombre AS evaluador,
            e.fecha_evaluacion,
            ROUND((e.ser_actitud + e.ser_compromiso + e.ser_responsabilidad + e.ser_trabajo_equipo) / 4, 2) AS ser,
            ROUND((e.hacer_calidad + e.hacer_desempeno + e.hacer_productividad) / 3, 2) AS hacer,
            ROUND((e.saber_adaptabilidad + e.saber_innovacion + e.saber_tecnica) / 3, 2) AS saber,
            ROUND((
                e.ser_actitud + e.ser_compromiso + e.ser_responsabilidad + e.ser_trabajo_equipo +
                e.hacer_calidad + e.hacer_desempeno + e.hacer_productividad +
                e.saber_adaptabilidad + e.saber_innovacion + e.saber_tecnica
            ) / 10, 2) AS calificacion_general
        FROM 
            evaluaciones_puestos e
            JOIN empleados emp ON e.id_empleado = emp.id_empleado
            JOIN evaluadores eval ON e.id_evaluador = eval.id_evaluador;";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new Evaluacionesresumen
                {
                    id_evaluacion = Convert.ToInt32(reader["id_evaluacion"]),
                    id_empleado = Convert.ToInt32(reader["id_empleado"]),
                    id_evaluador = Convert.ToInt32(reader["id_evaluador"]),
                    empleado = reader["empleado"].ToString(),
                    evaluador = reader["evaluador"].ToString(),
                    fecha_evaluacion = Convert.ToDateTime(reader["fecha_evaluacion"]),
                    ser = Convert.ToDecimal(reader["ser"]),
                    hacer = Convert.ToDecimal(reader["hacer"]),
                    saber = Convert.ToDecimal(reader["saber"]),
                    calificacion_general = Convert.ToDecimal(reader["calificacion_general"])
                });
            }

            return lista;
        }

    }
}
