using AQUA_CORE.Models.rh;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;

namespace AQUA_CORE.Servicios.RH

{
    public interface IRepositorioExperiencia
    {
        Task CrearAsync(Experiencia experiencia);
        Task<IEnumerable<Experiencia>> ObtenerListado(int id_empleado);
        Task<Experiencia> ObtenerDetalleAsync(int id_experiencia);
        Task ModificarAsync(Experiencia experiencia);
        Task Eliminar(int id_experiencia);
        Task<Experiencia> ObtenerPorIdAsync(int id_experiencia);
    }

    public class RepositorioExperiencia : IRepositorioExperiencia
    {
        private readonly string connectionString;

        public RepositorioExperiencia(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(Experiencia experiencia)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = @"
                    INSERT INTO experiencia_laboral (
                        id_empleado, empresa, puesto, fecha_inicio, fecha_fin, descripcion,
                        contacto_referencia, telefono_referencia, email_referencia, tipo_contrato,
                        motivo_salida, documento, verificado, observaciones_jefe,ruta
                    ) VALUES (
                        @id_empleado, @empresa, @puesto, @fecha_inicio, @fecha_fin, @descripcion,
                        @contacto_referencia, @telefono_referencia, @email_referencia, @tipo_contrato,
                        @motivo_salida, @documento, @verificado, @observaciones_jefe,@ruta
                    );";

                using (var command = new MySqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_empleado", experiencia.id_empleado);
                    command.Parameters.AddWithValue("@empresa", experiencia.empresa);
                    command.Parameters.AddWithValue("@puesto", experiencia.puesto);
                    command.Parameters.AddWithValue("@fecha_inicio", experiencia.fecha_inicio);
                    command.Parameters.AddWithValue("@fecha_fin", experiencia.fecha_fin);
                    command.Parameters.AddWithValue("@descripcion", experiencia.descripcion);
                    command.Parameters.AddWithValue("@contacto_referencia", experiencia.contacto_referencia);
                    command.Parameters.AddWithValue("@telefono_referencia", experiencia.telefono_referencia);
                    command.Parameters.AddWithValue("@email_referencia", experiencia.email_referencia);
                    command.Parameters.AddWithValue("@tipo_contrato", experiencia.tipo_contrato);
                    command.Parameters.AddWithValue("@motivo_salida", experiencia.motivo_salida);
                    command.Parameters.AddWithValue("@documento", experiencia.documento);
                    command.Parameters.AddWithValue("@verificado", experiencia.verificado);
                    command.Parameters.AddWithValue("@observaciones_jefe", experiencia.observaciones_jefe);
                    command.Parameters.AddWithValue("@ruta", experiencia.ruta);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<Experiencia>> ObtenerListado(int id_empleado)
        {
            var experiencias = new List<Experiencia>();

            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                    SELECT 
                        id_experiencia, id_empleado, empresa, puesto, fecha_inicio, fecha_fin, descripcion,
                        contacto_referencia, telefono_referencia, email_referencia, tipo_contrato,
                        motivo_salida, documento, verificado, observaciones_jefe,ruta
                    FROM experiencia_laboral
                    WHERE id_empleado = @id_empleado
                    ORDER BY fecha_inicio DESC;";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_empleado", id_empleado);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var experiencia = new Experiencia
                            {
                                id_experiencia = reader.GetInt32("id_experiencia"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                empresa = reader["empresa"].ToString(),
                                puesto = reader["puesto"].ToString(),
                                fecha_inicio = reader.GetDateTime("fecha_inicio"),
                                fecha_fin = reader.GetDateTime("fecha_fin"),
                                descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader["descripcion"].ToString(),
                                contacto_referencia = reader["contacto_referencia"].ToString(),
                                telefono_referencia = reader["telefono_referencia"].ToString(),
                                email_referencia = reader["email_referencia"].ToString(),
                                tipo_contrato = reader["tipo_contrato"].ToString(),
                                motivo_salida = reader["motivo_salida"].ToString(),
                                documento = reader.IsDBNull(reader.GetOrdinal("documento")) ? null : reader["documento"].ToString(),
                                verificado = reader.GetBoolean("verificado"),
                                observaciones_jefe = reader.IsDBNull(reader.GetOrdinal("observaciones_jefe")) ? null : reader["observaciones_jefe"].ToString(),
                                ruta = reader.IsDBNull(reader.GetOrdinal("ruta")) ? null : reader["ruta"].ToString()
                            };

                            experiencias.Add(experiencia);
                        }
                    }
                }
            }

            return experiencias;
        }

        public async Task<Experiencia> ObtenerDetalleAsync(int id_experiencia)
        {
            Experiencia experiencia = null;

            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                    SELECT 
                        id_experiencia, id_empleado, empresa, puesto, fecha_inicio, fecha_fin, descripcion,
                        contacto_referencia, telefono_referencia, email_referencia, tipo_contrato,
                        motivo_salida, documento, verificado, observaciones_jefe,ruta
                    FROM experiencia_laboral
                    WHERE id_experiencia = @id_experiencia;";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_experiencia", id_experiencia);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            experiencia = new Experiencia
                            {
                                id_experiencia = reader.GetInt32("id_experiencia"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                empresa = reader["empresa"].ToString(),
                                puesto = reader["puesto"].ToString(),
                                fecha_inicio = reader.GetDateTime("fecha_inicio"),
                                fecha_fin = reader.GetDateTime("fecha_fin"),
                                descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader["descripcion"].ToString(),
                                contacto_referencia = reader["contacto_referencia"].ToString(),
                                telefono_referencia = reader["telefono_referencia"].ToString(),
                                email_referencia = reader["email_referencia"].ToString(),
                                tipo_contrato = reader["tipo_contrato"].ToString(),
                                motivo_salida = reader["motivo_salida"].ToString(),
                                documento = reader.IsDBNull(reader.GetOrdinal("documento")) ? null : reader["documento"].ToString(),
                                verificado = reader.GetBoolean("verificado"),
                                observaciones_jefe = reader.IsDBNull(reader.GetOrdinal("observaciones_jefe")) ? null : reader["observaciones_jefe"].ToString(),
                                ruta = reader.IsDBNull(reader.GetOrdinal("ruta")) ? null : reader["ruta"].ToString()
                            };
                        }
                    }
                }
            }

            return experiencia;
        }

        public async Task ModificarAsync(Experiencia experiencia)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string updateQuery = @"
                    UPDATE experiencia_laboral SET
                        empresa = @empresa, puesto = @puesto, fecha_inicio = @fecha_inicio,
                        fecha_fin = @fecha_fin, descripcion = @descripcion,
                        contacto_referencia = @contacto_referencia, telefono_referencia = @telefono_referencia,
                        email_referencia = @email_referencia, tipo_contrato = @tipo_contrato,
                        motivo_salida = @motivo_salida, documento = @documento, verificado = @verificado,
                        observaciones_jefe = @observaciones_jefe, ruta = @ruta
                    WHERE id_experiencia = @id_experiencia;";

                using (var command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_experiencia", experiencia.id_experiencia);
                    command.Parameters.AddWithValue("@empresa", experiencia.empresa);
                    command.Parameters.AddWithValue("@puesto", experiencia.puesto);
                    command.Parameters.AddWithValue("@fecha_inicio", experiencia.fecha_inicio);
                    command.Parameters.AddWithValue("@fecha_fin", experiencia.fecha_fin);
                    command.Parameters.AddWithValue("@descripcion", experiencia.descripcion ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@contacto_referencia", experiencia.contacto_referencia);
                    command.Parameters.AddWithValue("@telefono_referencia", experiencia.telefono_referencia);
                    command.Parameters.AddWithValue("@email_referencia", experiencia.email_referencia);
                    command.Parameters.AddWithValue("@tipo_contrato", experiencia.tipo_contrato);
                    command.Parameters.AddWithValue("@motivo_salida", experiencia.motivo_salida);
                    command.Parameters.AddWithValue("@documento", experiencia.documento ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@verificado", experiencia.verificado);
                    command.Parameters.AddWithValue("@observaciones_jefe", experiencia.observaciones_jefe ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@ruta", experiencia.ruta);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task Eliminar(int id_experiencia)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM experiencia_laboral WHERE id_experiencia = @id_experiencia";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_experiencia", id_experiencia);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<Experiencia> ObtenerPorIdAsync(int id_experiencia)
        {
            Experiencia experiencia = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Consulta SQL para obtener los detalles del curso
                string query = @"
            SELECT 
              id_experiencia, id_empleado, empresa, puesto, fecha_inicio, fecha_fin, descripcion,
                        contacto_referencia, telefono_referencia, email_referencia, tipo_contrato,
                        motivo_salida, documento, verificado, observaciones_jefe,ruta
                    FROM experiencia_laboral
                    WHERE id_experiencia = @id_experiencia;
        ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@id_experiencia", id_experiencia);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            experiencia = new Experiencia
                            {
                                id_experiencia = reader.GetInt32("id_experiencia"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                empresa = reader["empresa"].ToString(),
                                puesto = reader["puesto"].ToString(),
                                fecha_inicio = reader.GetDateTime("fecha_inicio"),
                                fecha_fin = reader.GetDateTime("fecha_fin"),
                                descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader["descripcion"].ToString(),
                                contacto_referencia = reader["contacto_referencia"].ToString(),
                                telefono_referencia = reader["telefono_referencia"].ToString(),
                                email_referencia = reader["email_referencia"].ToString(),
                                tipo_contrato = reader["tipo_contrato"].ToString(),
                                motivo_salida = reader["motivo_salida"].ToString(),
                                documento = reader.IsDBNull(reader.GetOrdinal("documento")) ? null : reader["documento"].ToString(),
                                verificado = reader.GetBoolean("verificado"),
                                observaciones_jefe = reader.IsDBNull(reader.GetOrdinal("observaciones_jefe")) ? null : reader["observaciones_jefe"].ToString(),
                                ruta = reader.IsDBNull(reader.GetOrdinal("ruta")) ? null : reader["ruta"].ToString()
                            };
                        }
                    }
                }
            }

            return experiencia;
        }
    }
}



