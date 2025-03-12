using AQUA_CORE.Models.rh;
using MySqlConnector;
using System.Data;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioIncidencias
    {
        Task CrearAsync(Incidencias incidencia);
        Task<IEnumerable<Incidencias>> ObtenerListado();
        Task<Incidencias> ObtenerDetalleAsync(int id_incidencia);
        Task ModificarAsync(Incidencias incidencia);
        Task Eliminar(int id_incidencia);
    }

    public class RepositorioIncidencias : IRepositorioIncidencias
    {
        private readonly string connectionString;

        public RepositorioIncidencias(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(Incidencias incidencia)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string insertQuery = @"
                INSERT INTO incidencias (
                    IdEmpleado,
                    TipoIncidencia,
                    Gravedad,
                    Descripcion,
                    FechaIncidencia,
                    Responsable,
                    AccionTomada,
                    Estado,
                    FechaResolucion,
                    Observaciones,
                    FirmaSupervisor,
                    DocumentoAdjunto,
                    ImpactoDesempeno,
                    NotasComite
                ) VALUES (
                    @IdEmpleado,
                    @TipoIncidencia,
                    @Gravedad,
                    @Descripcion,
                    @FechaIncidencia,
                    @Responsable,
                    @AccionTomada,
                    @Estado,
                    @FechaResolucion,
                    @Observaciones,
                    @FirmaSupervisor,
                    @DocumentoAdjunto,
                    @ImpactoDesempeno,
                    @NotasComite
                );";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@IdEmpleado", incidencia.IdEmpleado);
                    insertCommand.Parameters.AddWithValue("@TipoIncidencia", incidencia.TipoIncidencia);
                    insertCommand.Parameters.AddWithValue("@Gravedad", incidencia.Gravedad);
                    insertCommand.Parameters.AddWithValue("@Descripcion", incidencia.Descripcion);
                    insertCommand.Parameters.AddWithValue("@FechaIncidencia", incidencia.FechaIncidencia);
                    insertCommand.Parameters.AddWithValue("@Responsable", incidencia.Responsable);
                    insertCommand.Parameters.AddWithValue("@AccionTomada", incidencia.AccionTomada);
                    insertCommand.Parameters.AddWithValue("@Estado", incidencia.Estado);
                    insertCommand.Parameters.AddWithValue("@FechaResolucion", incidencia.FechaResolucion);
                    insertCommand.Parameters.AddWithValue("@Observaciones", incidencia.Observaciones);
                    insertCommand.Parameters.AddWithValue("@FirmaSupervisor", incidencia.FirmaSupervisor);
                    insertCommand.Parameters.AddWithValue("@DocumentoAdjunto", incidencia.DocumentoAdjunto);
                    insertCommand.Parameters.AddWithValue("@ImpactoDesempeno", incidencia.ImpactoDesempeno);
                    insertCommand.Parameters.AddWithValue("@NotasComite", incidencia.NotasComite);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<Incidencias> ObtenerDetalleAsync(int id_incidencia)
        {
            Incidencias incidencia = null;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT * FROM incidencias WHERE IdIncidencia = @IdIncidencia";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@IdIncidencia", id_incidencia);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            incidencia = new Incidencias
                            {
                                IdIncidencia = (int)reader["IdIncidencia"],
                                IdEmpleado = (int)reader["IdEmpleado"],
                                TipoIncidencia = reader["TipoIncidencia"].ToString(),
                                Gravedad = reader["Gravedad"].ToString(),
                                Descripcion = reader["Descripcion"].ToString(),
                                FechaIncidencia = (DateTime)reader["FechaIncidencia"],
                                Responsable = reader["Responsable"].ToString(),
                                AccionTomada = reader["AccionTomada"].ToString(),
                                Estado = reader["Estado"].ToString(),
                                FechaResolucion = reader["FechaResolucion"] as DateTime?,
                                Observaciones = reader["Observaciones"].ToString(),
                                FirmaSupervisor = reader["FirmaSupervisor"].ToString(),
                                DocumentoAdjunto = reader["DocumentoAdjunto"].ToString(),
                                ImpactoDesempeno = reader["ImpactoDesempeno"].ToString(),
                                NotasComite = reader["NotasComite"].ToString()
                            };
                        }
                    }
                }
            }
            return incidencia;
        }

        public async Task<IEnumerable<Incidencias>> ObtenerListado()
        {
            List<Incidencias> lista = new List<Incidencias>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT * FROM incidencias";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new Incidencias
                            {
                                IdIncidencia = (int)reader["IdIncidencia"],
                                IdEmpleado = (int)reader["IdEmpleado"],
                                TipoIncidencia = reader["TipoIncidencia"].ToString(),
                                Gravedad = reader["Gravedad"].ToString(),
                                Descripcion = reader["Descripcion"].ToString(),
                                FechaIncidencia = (DateTime)reader["FechaIncidencia"],
                                Responsable = reader["Responsable"].ToString(),
                                AccionTomada = reader["AccionTomada"].ToString(),
                                Estado = reader["Estado"].ToString(),
                                FechaResolucion = reader["FechaResolucion"] as DateTime?,
                                Observaciones = reader["Observaciones"].ToString(),
                                FirmaSupervisor = reader["FirmaSupervisor"].ToString(),
                                DocumentoAdjunto = reader["DocumentoAdjunto"].ToString(),
                                ImpactoDesempeno = reader["ImpactoDesempeno"].ToString(),
                                NotasComite = reader["NotasComite"].ToString()
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task ModificarAsync(Incidencias incidencia)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string updateQuery = @"
                UPDATE incidencias SET
                    IdEmpleado = @IdEmpleado,
                    TipoIncidencia = @TipoIncidencia,
                    Gravedad = @Gravedad,
                    Descripcion = @Descripcion,
                    FechaIncidencia = @FechaIncidencia,
                    Responsable = @Responsable,
                    AccionTomada = @AccionTomada,
                    Estado = @Estado,
                    FechaResolucion = @FechaResolucion,
                    Observaciones = @Observaciones,
                    FirmaSupervisor = @FirmaSupervisor,
                    DocumentoAdjunto = @DocumentoAdjunto,
                    ImpactoDesempeno = @ImpactoDesempeno,
                    NotasComite = @NotasComite
                WHERE IdIncidencia = @IdIncidencia;";

                using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@IdIncidencia", incidencia.IdIncidencia);
                    command.Parameters.AddWithValue("@IdEmpleado", incidencia.IdEmpleado);
                    command.Parameters.AddWithValue("@TipoIncidencia", incidencia.TipoIncidencia);
                    command.Parameters.AddWithValue("@Gravedad", incidencia.Gravedad);
                    command.Parameters.AddWithValue("@Descripcion", incidencia.Descripcion);
                    command.Parameters.AddWithValue("@FechaIncidencia", incidencia.FechaIncidencia);
                    command.Parameters.AddWithValue("@Responsable", incidencia.Responsable);
                    command.Parameters.AddWithValue("@AccionTomada", incidencia.AccionTomada);
                    command.Parameters.AddWithValue("@Estado", incidencia.Estado);
                    command.Parameters.AddWithValue("@FechaResolucion", incidencia.FechaResolucion);
                    command.Parameters.AddWithValue("@Observaciones", incidencia.Observaciones);
                    command.Parameters.AddWithValue("@FirmaSupervisor", incidencia.FirmaSupervisor);
                    command.Parameters.AddWithValue("@DocumentoAdjunto", incidencia.DocumentoAdjunto);
                    command.Parameters.AddWithValue("@ImpactoDesempeno", incidencia.ImpactoDesempeno);
                    command.Parameters.AddWithValue("@NotasComite", incidencia.NotasComite);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task Eliminar(int id_incidencia)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string deleteQuery = "DELETE FROM incidencias WHERE IdIncidencia = @IdIncidencia";

                using (MySqlCommand command = new MySqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@IdIncidencia", id_incidencia);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }
    }
}
