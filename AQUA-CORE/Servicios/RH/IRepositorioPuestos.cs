using AQUA_CORE.Models.rh;
using MySqlConnector;
using System.Data;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioPuestos
    {
        Task CrearAsync(Puestos objPuesto);
        Task<IEnumerable<Puestos>> ObtenerListado(int id_empleado);
        Task<Puestos> ObtenerDetalleAsync(int id_puesto);
        Task ModificarAsync(Puestos objPuesto);
        Task Eliminar(int id_puesto);
        Task<Puestos> ObtenerPorIdAsync(int id_puesto);

       
    }

    public class RepositorioPuestos : IRepositorioPuestos
    {
        private readonly string connectionString;

        public RepositorioPuestos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(Puestos objPuesto)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = @"
                INSERT INTO gestion_puestos (
                  id_puesto,
                    id_empleado,
                    puesto,
                    fecha_asignacion,
                    fecha_final,
                    observacion,
                    documento
                ) VALUES (
                   @id_puesto,
                    @id_empleado,
                    @puesto,
                    @fecha_asignacion,
                    @fecha_final,
                    @observacion,
                    @documento
                );";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@id_puesto", objPuesto.id_puesto);
                    insertCommand.Parameters.AddWithValue("@id_empleado", objPuesto.id_empleado);
                    insertCommand.Parameters.AddWithValue("@puesto", objPuesto.puesto);
                    insertCommand.Parameters.AddWithValue("@fecha_asignacion", objPuesto.fecha_asignacion);
                    insertCommand.Parameters.AddWithValue("@fecha_final", objPuesto.fecha_final);
                    insertCommand.Parameters.AddWithValue("@observacion", objPuesto.observacion);
                    insertCommand.Parameters.AddWithValue("@documento", objPuesto.documento);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<Puestos> ObtenerDetalleAsync(int id_puesto)
        {
            Puestos puesto = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                SELECT 
                   
                    id_empleado,
                    puesto,
                    fecha_asignacion,
                    fecha_final,
                    observacion,
                    documento
                FROM gestion_puestos
                WHERE id_puesto = @id_puesto;";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_puesto", id_puesto);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            puesto = new Puestos
                            {
                                id_puesto = reader.GetInt32("id_puesto"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                puesto = reader.GetString("puesto"),
                                fecha_asignacion = reader.GetDateTime("fecha_asignacion"),
                                fecha_final = reader.GetDateTime("fecha_final"),
                                observacion = reader.GetString("observacion"),
                                documento = reader.GetString("documento")
                            };
                        }
                    }
                }
            }

            return puesto;
        }

        public async Task ModificarAsync(Puestos objPuesto)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = @"
                UPDATE gestion_puestos SET

                    id_empleado = @id_empleado,
                    puesto = @puesto,
                    fecha_asignacion = @fecha_asignacion,
                    fecha_final = @fecha_final,
                    observacion = @observacion,
                    documento = @documento
                WHERE id_puesto = @id_puesto;";

                using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_puesto", objPuesto.id_puesto);
                    command.Parameters.AddWithValue("@id_empleado", objPuesto.id_empleado);
                    command.Parameters.AddWithValue("@puesto", objPuesto.puesto);
                    command.Parameters.AddWithValue("@fecha_asignacion", objPuesto.fecha_asignacion);
                    command.Parameters.AddWithValue("@fecha_final", objPuesto.fecha_final);
                    command.Parameters.AddWithValue("@observacion", objPuesto.observacion);
                    command.Parameters.AddWithValue("@documento", objPuesto.documento);
                    command.Parameters.AddWithValue("@id_puesto", objPuesto.id_puesto);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<Puestos>> ObtenerListado(int id_puesto)
        {
            List<Puestos> listaPuestos = new List<Puestos>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                SELECT 
                    id_empleado,
                    puesto,
                    fecha_asignacion,
                    fecha_final,
                    observacion,
                    documento
                FROM gestion_puestos
                ORDER BY id_puesto;";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Puestos puesto = new Puestos
                            {
                               
                                id_empleado = reader.GetInt32("id_empleado"),
                                puesto = reader.GetString("puesto"),
                                fecha_asignacion = reader.GetDateTime("fecha_asignacion"),
                                fecha_final = reader.GetDateTime("fecha_final"),
                                observacion = reader.GetString("observacion"),
                                documento = reader.GetString("documento")
                            };

                            listaPuestos.Add(puesto);
                        }
                    }
                }
            }

            return listaPuestos;
        }

        public async Task Eliminar(int id_puesto)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = "DELETE FROM gestion_puestos WHERE id_puesto = @id_puesto;";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_puesto", id_puesto);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<Puestos> ObtenerPorIdAsync(int id_puesto)
        {
            Puestos puesto = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Consulta SQL para obtener los detalles del curso
                string query = @"
            SELECT 
                    id_puesto,
                    id_empleado,
                    puesto,
                    fecha_asignacion,
                    fecha_final,
                    observacion,
                    documento
                FROM gestion_puestos
            WHERE id_puesto = @id_puesto;
        ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@id_puesto", id_puesto);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            puesto = new Puestos
                            {
                                id_empleado = reader.GetInt32("id_empleado"),
                                puesto = reader.GetString("puesto"),
                                fecha_asignacion = reader.GetDateTime("fecha_asignacion"),
                                fecha_final = reader.GetDateTime("fecha_final"),
                                observacion = reader.GetString("observacion"),
                                documento = reader.GetString("documento")
                            };
                        }
                    }
                }
            }

            return puesto;
        }

       
    }
}
