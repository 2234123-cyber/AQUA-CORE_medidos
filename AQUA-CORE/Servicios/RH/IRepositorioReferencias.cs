using AQUA_CORE.Models.rh;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;
using System.Data;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioReferencias
    {
        Task CrearAsync(Referencia referencia);
        Task<IEnumerable<Referencia>> ObtenerListado(int id_empleado);
        Task<Referencia> ObtenerDetalleAsync(int id_referencia);
        Task ModificarAsync(Referencia referencia);
        Task EliminarAsync(int id_referencia);
        Task<Referencia> ObtenerPorIdAsync(int id_referencia);
    }


    public class RepositorioReferencia : IRepositorioReferencias
    {
        private readonly string connectionString;

        public RepositorioReferencia(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(Referencia referencia)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = @"
                    INSERT INTO referencias_familiares
                      (id_referencia,
                        id_empleado,
                        tipo,
                        nombre,
                        edad,
                        dependiente,
                        Telefono
                    ) VALUES (
                        @id_referencia,
                        @id_empleado,
                        @tipo,
                        @nombre,
                        @edad,
                        @dependiente,
                        @Telefono

                    );";

                using (var command = new MySqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_referencia", referencia.id_referencia);
                    command.Parameters.AddWithValue("@id_empleado", referencia.id_empleado);
                    command.Parameters.AddWithValue("@tipo", referencia.tipo);
                    command.Parameters.AddWithValue("@nombre", referencia.nombre);
                    command.Parameters.AddWithValue("@edad", referencia.edad);
                    command.Parameters.AddWithValue("@dependiente", referencia.dependiente);
                    command.Parameters.AddWithValue("@Telefono", referencia.Telefono);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<Referencia>> ObtenerListado(int id_empleado)
        {
            List<Referencia> listaReferencias = new List<Referencia>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
            SELECT 
                id_referencia,
                id_empleado,
                tipo,
                nombre,
                edad,
                dependiente,
                Telefono
            FROM referencias_familiares 
            WHERE id_empleado = @id_empleado
            ORDER BY nombre;";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_empleado", id_empleado);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Referencia referencia = new Referencia
                            {
                                id_referencia = reader.IsDBNull("id_referencia") ? 0 : reader.GetInt32("id_referencia"),
                                id_empleado = reader.IsDBNull("id_empleado") ? 0 : reader.GetInt32("id_empleado"),
                                tipo = reader.IsDBNull("tipo") ? string.Empty : reader.GetString("tipo"),
                                nombre = reader.IsDBNull("nombre") ? string.Empty : reader.GetString("nombre"),
                                edad = reader.IsDBNull("edad") ? 0 : reader.GetInt32("edad"),
                                dependiente = reader.IsDBNull("dependiente") ? false : reader.GetBoolean("dependiente"),
                                Telefono = reader.IsDBNull("Telefono") ? string.Empty : reader.GetString("Telefono")
                            };

                            listaReferencias.Add(referencia);
                        }
                    }
                }
            }

            return listaReferencias;
        }


        public async Task<Referencia> ObtenerDetalleAsync(int id_referencia)
        {
            Referencia referencia = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
            SELECT 
                id_referencia,
                id_empleado,
                tipo,
                nombre,
                edad,
                dependiente,
                Telefono
            FROM referencias_familiares 
            WHERE id_referencia = @id_referencia;";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_referencia", id_referencia);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            referencia = new Referencia
                            {
                                id_referencia = reader.IsDBNull("id_referencia") ? 0 : reader.GetInt32("id_referencia"),
                                id_empleado = reader.IsDBNull("id_empleado") ? 0 : reader.GetInt32("id_empleado"),
                                tipo = reader.IsDBNull("tipo") ? string.Empty : reader.GetString("tipo"),
                                nombre = reader.IsDBNull("nombre") ? string.Empty : reader.GetString("nombre"),
                                edad = reader.IsDBNull("edad") ? 0 : reader.GetInt32("edad"),
                                dependiente = reader.IsDBNull("dependiente") ? false : reader.GetBoolean("dependiente"),
                                Telefono = reader.IsDBNull("Telefono") ? string.Empty : reader.GetString("Telefono")
                            };
                        }
                    }
                }
            }

            return referencia;
        }


        public async Task ModificarAsync(Referencia referencia)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = @"
                    UPDATE referencias_familiares SET   
                        id_empleado = @id_empleado,
                        tipo = @tipo,
                        nombre = @nombre,
                        edad = @edad,
                        dependiente = @dependiente,
                        Telefono = @Telefono
                    WHERE id_referencia = @id_referencia;";

                using (var command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_referencia", referencia.id_referencia);
                    command.Parameters.AddWithValue("@tipo", referencia.tipo);
                    command.Parameters.AddWithValue("@nombre", referencia.nombre);
                    command.Parameters.AddWithValue("@edad", referencia.edad);
                    command.Parameters.AddWithValue("@dependiente", referencia.dependiente);
                    command.Parameters.AddWithValue("@id_empleado", referencia.id_empleado);
                    command.Parameters.AddWithValue("@Telefono", referencia.Telefono);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task EliminarAsync(int id_referencia)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = "DELETE FROM referencias_familiares WHERE id_referencia = @id_referencia;";  // Cambié de 'empleados' a 'referencias'

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_referencia", id_referencia);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<Referencia> ObtenerPorIdAsync(int id_referencia)
        {
            Referencia re = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Consulta SQL para obtener los detalles del curso
                string query = @"
            SELECT 
                id_referencia,
                        id_empleado,
                        tipo,
                        nombre,
                        edad,
                        dependiente,
                        Telefono
            FROM referencias_familiares
            WHERE id_referencia = @id_referencia;
        ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@id_referencia", id_referencia);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            re = new Referencia
                            {
                                id_referencia = reader.GetInt32("id_referencia"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                tipo = reader.GetString("tipo"),
                                nombre = reader.GetString("nombre"),
                                edad = reader.GetInt32("edad"),
                                dependiente = reader.GetBoolean("dependiente"),
                                 Telefono = reader.GetString("Telefono")
                            };
                        }
                    }
                }
            }

            return re;
        }
    }
}

