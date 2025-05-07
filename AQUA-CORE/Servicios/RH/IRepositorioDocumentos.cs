using AQUA_CORE.Models.rh;
using Google.Protobuf.WellKnownTypes;
using MySqlConnector;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioDocumentos
    {
        Task CrearAsync(Documento documento);
        Task<IEnumerable<Documento>> ObtenerListado(int id_empleado);
        Task<Documento> ObtenerDetalleAsync(int id_documento);
        Task ModificarAsync(Documento documento);
        Task EliminarAsync(int id_documento);
        Task<Documento> ObtenerPorIdAsync(int id_documento);
    }

    public class RepositorioDocumentos : IRepositorioDocumentos
    {
        private readonly string connectionString;

        public RepositorioDocumentos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        // Crear documento
        public async Task CrearAsync(Documento documento)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"
                INSERT INTO documentos_empleado (
                    id_empleado, tipo, archivo, fecha_subida,ruta
                ) VALUES (
                    @id_empleado, @tipo, @archivo, @fecha_subida, @ruta
                );";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id_empleado", documento.id_empleado);
            command.Parameters.AddWithValue("@tipo", documento.tipo);
            command.Parameters.AddWithValue("@archivo", documento.archivo);
            command.Parameters.AddWithValue("@fecha_subida", documento.fecha_subida);
            command.Parameters.AddWithValue("ruta", documento.ruta);

            await command.ExecuteNonQueryAsync();
        }

        // Obtener listado de documentos
        public async Task<IEnumerable<Documento>> ObtenerListado(int id_empleado)
        {
            List<Documento> lista = new List<Documento>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM documentos_empleado where id_empleado ="+ id_empleado;

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new Documento
                {
                    id_documento = (int)reader["id_documento"],
                    id_empleado = (int)reader["id_empleado"],
                    tipo = (string)reader["tipo"],
                    archivo = (string)reader["archivo"],
                    fecha_subida = (DateTime)reader["fecha_subida"],
                    ruta = (string)reader["ruta"]
                });
            }

            return lista;
        }

        // Obtener detalles de un documento
        public async Task<Documento> ObtenerDetalleAsync(int id_documento)
        {
            Documento documento = null;

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM documentos_empleado WHERE id_documento = @id_documento";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id_documento", id_documento);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                documento = new Documento
                {
                    
                    id_documento = (int)reader["id_documento"],
                    id_empleado = (int)reader["id_empleado"],
                    tipo = (string)reader["tipo"],
                    archivo = (string)reader["archivo"],
                    fecha_subida = (DateTime)reader["fecha_subida"],
                    ruta = (string)reader["ruta"]
                };
            }

            return documento;
        }

        public async Task ModificarAsync(Documento documento)
        {
            if (documento.id_documento <= 0 || string.IsNullOrWhiteSpace(documento.tipo))
                throw new ArgumentException("Datos insuficientes para modificar el documento.");

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                var query = @"
            UPDATE documentos_empleado 
            SET tipo = @tipo
            WHERE id_documento = @id_documento";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id_documento", documento.id_documento);
                command.Parameters.AddWithValue("@tipo", documento.tipo);

                int filasAfectadas = await command.ExecuteNonQueryAsync();

                if (filasAfectadas == 0)
                {
                    Console.WriteLine($"No se encontró el documento con ID {documento.id_documento}.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar el tipo del documento: {ex.Message}");
                throw;
            }
        }

        // Eliminar un documento
        public async Task EliminarAsync(int id_documento)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "DELETE FROM documentos_empleado WHERE id_documento = @id_documento";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id_documento", id_documento);

            await command.ExecuteNonQueryAsync();
        }

        public async Task<Documento> ObtenerPorIdAsync(int id_documento)
        {
            Documento document = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

               
                string query = @"
            SELECT 
               id_documento, 
                id_empleado,
                tipo, 
                ruta,
                archivo,
                fecha_subida
            FROM documentos_empleado
            WHERE id_documento = @id_documento;
        ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@id_documento", id_documento);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            document = new Documento
                            {
                                id_documento = reader["id_documento"] == DBNull.Value ? 0 : (int)reader["id_documento"],
                                id_empleado = reader["id_empleado"] == DBNull.Value ? 0 : (int)reader["id_empleado"],
                                archivo = reader["archivo"] == DBNull.Value ? "" : (string)reader["archivo"],
                                fecha_subida = (DateTime)reader["fecha_subida"],
                                ruta = reader["ruta"] == DBNull.Value ? "" : (string)reader["ruta"]



                            };
                        }
                    }
                }
            }

            return document;
        }

    }
}
