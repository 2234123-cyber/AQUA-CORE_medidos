using AQUA_CORE.Models.rh;
using AQUA_CORE.ViewsModels.RH;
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
        Task<IEnumerable<IncidenciasResumen>> ObtenerResumen();
        Task<IncidenciasResumen> ObtenerResumenID(int IdIncidencia);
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
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string insertQuery = @"
                INSERT INTO incidencias (
                    id_empleado,    
                    TipoIncidencia,
                    Gravedad,
                    Descripcion,
                    FechaIncidencia,
                    FechaResolucion,
                    Responsable,
                    AccionTomada,
                    Estado,
                    Observaciones,
                    FirmaSupervisor,
                    ImpactoDesempeno,
                    NotasComite,
                    documento,
                    ruta
                ) VALUES (
                    @id_empleado,
                    @TipoIncidencia,
                    @Gravedad,
                    @Descripcion,
                    @FechaIncidencia,
                    @FechaResolucion,
                    @Responsable,
                    @AccionTomada,
                    @Estado,
                    @Observaciones,
                    @FirmaSupervisor,
                    @ImpactoDesempeno,
                    @NotasComite,
                    @documento,
                    @ruta
                );";

            using var command = new MySqlCommand(insertQuery, connection);
            command.Parameters.AddWithValue("@id_empleado", incidencia.id_empleado);
            command.Parameters.AddWithValue("@TipoIncidencia", incidencia.TipoIncidencia);
            command.Parameters.AddWithValue("@Gravedad", incidencia.Gravedad);
            command.Parameters.AddWithValue("@Descripcion", incidencia.Descripcion);
            command.Parameters.AddWithValue("@FechaIncidencia", incidencia.FechaIncidencia);
            command.Parameters.AddWithValue("@FechaResolucion", incidencia.FechaResolucion);
            command.Parameters.AddWithValue("@Responsable", incidencia.Responsable);
            command.Parameters.AddWithValue("@AccionTomada", incidencia.AccionTomada);
            command.Parameters.AddWithValue("@Estado", incidencia.Estado);
            command.Parameters.AddWithValue("@Observaciones", incidencia.Observaciones);
            command.Parameters.AddWithValue("@FirmaSupervisor", incidencia.FirmaSupervisor);
            command.Parameters.AddWithValue("@ImpactoDesempeno", incidencia.ImpactoDesempeno);
            command.Parameters.AddWithValue("@NotasComite", incidencia.NotasComite);
            command.Parameters.AddWithValue("@documento", incidencia.documento);
            command.Parameters.AddWithValue("@ruta", incidencia.ruta);
            await command.ExecuteNonQueryAsync();
        }

        public async Task<Incidencias> ObtenerDetalleAsync(int id_incidencia)
        {
            Incidencias incidencia = null;

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string query = "SELECT * FROM incidencias WHERE IdIncidencia = @IdIncidencia";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@IdIncidencia", id_incidencia);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                incidencia = new Incidencias
                {
                    IdIncidencia = reader.GetInt32("IdIncidencia"),
                    id_empleado = reader.GetInt32("id_empleado"),
                    TipoIncidencia = reader["TipoIncidencia"]?.ToString(),
                    Gravedad = reader["Gravedad"]?.ToString(),
                    Descripcion = reader["Descripcion"]?.ToString(),
                    FechaIncidencia = reader.GetDateTime("FechaIncidencia"),
                    FechaResolucion = reader["FechaResolucion"] == DBNull.Value ? null : reader.GetDateTime("FechaResolucion"),
                    Responsable = reader["Responsable"]?.ToString(),
                    AccionTomada = reader["AccionTomada"]?.ToString(),
                    Estado = reader["Estado"]?.ToString(),
                    Observaciones = reader["Observaciones"]?.ToString(),
                    FirmaSupervisor = reader["FirmaSupervisor"]?.ToString(),
                    ImpactoDesempeno = reader["ImpactoDesempeno"]?.ToString(),
                    NotasComite = reader["NotasComite"]?.ToString(),
                    documento = reader["documento"]?.ToString(),
                    ruta = reader["ruta"]?.ToString()
                };
            }

            return incidencia;
        }


        public async Task<IEnumerable<Incidencias>> ObtenerListado()
        {
            List<Incidencias> lista = new List<Incidencias>();
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string query = "SELECT * FROM incidencias";
            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new Incidencias
                {
                    IdIncidencia = (int)reader["IdIncidencia"],
                    id_empleado = (int)reader["id_empleado"],
                    TipoIncidencia = reader["TipoIncidencia"].ToString(),
                    Gravedad = reader["Gravedad"].ToString(),
                    Descripcion = reader["Descripcion"].ToString(),
                    FechaIncidencia = (DateTime)reader["FechaIncidencia"],
                    FechaResolucion = reader["FechaResolucion"] == DBNull.Value ? null : (DateTime?)reader["FechaResolucion"],
                    Responsable = reader["Responsable"].ToString(),
                    AccionTomada = reader["AccionTomada"].ToString(),
                    Estado = reader["Estado"].ToString(),
                    Observaciones = reader["Observaciones"].ToString(),
                    FirmaSupervisor = reader["FirmaSupervisor"].ToString(),
                    ImpactoDesempeno = reader["ImpactoDesempeno"].ToString(),
                    NotasComite = reader["NotasComite"].ToString(),
                    documento = reader["documento"].ToString(),
                    ruta = reader["ruta"].ToString()
                });
            }

            return lista;
        }

        public async Task ModificarAsync(Incidencias incidencia)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string updateQuery = @"
        UPDATE incidencias SET
            id_empleado = @id_empleado,
            TipoIncidencia = @TipoIncidencia,
            Gravedad = @Gravedad,
            Descripcion = @Descripcion,
            FechaIncidencia = @FechaIncidencia,
            FechaResolucion = @FechaResolucion,
            Responsable = @Responsable,
            AccionTomada = @AccionTomada,
            Estado = @Estado,
            Observaciones = @Observaciones,
            FirmaSupervisor = @FirmaSupervisor,
            ImpactoDesempeno = @ImpactoDesempeno,
            NotasComite = @NotasComite,
            documento = @documento,
            ruta = @ruta
        WHERE IdIncidencia = @IdIncidencia;";

            using var command = new MySqlCommand(updateQuery, connection);
            command.Parameters.AddWithValue("@IdIncidencia", incidencia.IdIncidencia);
            command.Parameters.AddWithValue("@id_empleado", incidencia.id_empleado);
            command.Parameters.AddWithValue("@TipoIncidencia", incidencia.TipoIncidencia);
            command.Parameters.AddWithValue("@Gravedad", incidencia.Gravedad);
            command.Parameters.AddWithValue("@Descripcion", incidencia.Descripcion);
            command.Parameters.AddWithValue("@FechaIncidencia", incidencia.FechaIncidencia);
            command.Parameters.AddWithValue("@FechaResolucion", incidencia.FechaResolucion);
            command.Parameters.AddWithValue("@Responsable", incidencia.Responsable);
            command.Parameters.AddWithValue("@AccionTomada", incidencia.AccionTomada);
            command.Parameters.AddWithValue("@Estado", incidencia.Estado);
            command.Parameters.AddWithValue("@Observaciones", incidencia.Observaciones);
            command.Parameters.AddWithValue("@FirmaSupervisor", incidencia.FirmaSupervisor);
            command.Parameters.AddWithValue("@ImpactoDesempeno", incidencia.ImpactoDesempeno);
            command.Parameters.AddWithValue("@NotasComite", incidencia.NotasComite);
            command.Parameters.AddWithValue("@documento", incidencia.documento);
            command.Parameters.AddWithValue("@ruta", incidencia.ruta);

            await command.ExecuteNonQueryAsync();
        }

        public async Task Eliminar(int id_incidencia)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string deleteQuery = "DELETE FROM incidencias WHERE IdIncidencia = @IdIncidencia;";
            using var command = new MySqlCommand(deleteQuery, connection);
            command.Parameters.AddWithValue("@IdIncidencia", id_incidencia);

            await command.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<IncidenciasResumen>> ObtenerResumen()
        {
            var lista = new List<IncidenciasResumen>();
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string query = @"
       SELECT 
    I.IdIncidencia,
    I.id_empleado,
    E.nombre_completo,
    I.TipoIncidencia,
    I.Gravedad,
    I.Descripcion,
    I.FechaIncidencia,
    I.Responsable,
    I.AccionTomada,
    I.Estado,
    I.ImpactoDesempeno,
    I.FechaResolucion,
    I.FirmaSupervisor,
    I.Observaciones,
    I.NotasComite,
    I.documento,
    I.ruta
FROM incidencias I JOIN empleados E on I.id_empleado = E.id_empleado;";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new IncidenciasResumen
                {
                    IdIncidencia = Convert.ToInt32(reader["IdIncidencia"]),
                    id_empleado = Convert.ToInt32(reader["id_empleado"]),
                    nombre_completo = reader["nombre_completo"].ToString(),
                    TipoIncidencia = reader["TipoIncidencia"].ToString(),
                    Gravedad = reader["Gravedad"].ToString(),
                    Descripcion = reader["Descripcion"].ToString(),
                    FechaIncidencia= Convert.ToDateTime(reader["FechaIncidencia"]),
                    Responsable = reader["Responsable"].ToString(),
                    AccionTomada = reader["AccionTomada"].ToString(),
                    Estado = reader["Estado"].ToString(),
                    ImpactoDesempeno = reader["ImpactoDesempeno"].ToString(),
                    FechaResolucion = Convert.ToDateTime(reader["FechaResolucion"]),
                    FirmaSupervisor = reader["FirmaSupervisor"].ToString(),
                    Observaciones = reader["Observaciones"].ToString(),
                    NotasComite = reader["NotasComite"].ToString(),
                    documento = reader["documento"].ToString(),
                    ruta = reader["ruta"].ToString()
                });
            }

            return lista;
        }
        public async Task<IncidenciasResumen> ObtenerResumenID(int IdIncidencia)
        {
            var lista = new List<IncidenciasResumen>();
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string query = @"
        SELECT 
            I.IdIncidencia,
            I.id_empleado,
            E.nombre_completo,
            I.TipoIncidencia,
            I.Gravedad,
            I.Descripcion,
            I.FechaIncidencia,
            I.Responsable,
            I.AccionTomada,
            I.Estado,
            I.ImpactoDesempeno,
            I.FechaResolucion,
            I.FirmaSupervisor,
            I.Observaciones,
            I.NotasComite,
            I.documento,
            I.ruta
        FROM incidencias I 
        JOIN empleados E ON I.id_empleado = E.id_empleado
        WHERE I.IdIncidencia = @IdIncidencia;";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@IdIncidencia", IdIncidencia); // ← FALTA EN TU CÓDIGO

            using var reader = await command.ExecuteReaderAsync();

            await reader.ReadAsync();

            IncidenciasResumen incidencia = new IncidenciasResumen();

            incidencia.IdIncidencia = Convert.ToInt32(reader["IdIncidencia"]);
            incidencia.id_empleado = Convert.ToInt32(reader["id_empleado"]);
            incidencia.nombre_completo = reader["nombre_completo"].ToString();
            incidencia.TipoIncidencia = reader["TipoIncidencia"].ToString();
            incidencia.Gravedad = reader["Gravedad"].ToString();
            incidencia.Descripcion = reader["Descripcion"].ToString();
            incidencia.FechaIncidencia = Convert.ToDateTime(reader["FechaIncidencia"]);
            incidencia.Responsable = reader["Responsable"].ToString();
            incidencia.AccionTomada = reader["AccionTomada"].ToString();
            incidencia.Estado = reader["Estado"].ToString();
            incidencia.ImpactoDesempeno = reader["ImpactoDesempeno"].ToString();
            incidencia.FechaResolucion = reader["FechaResolucion"] == DBNull.Value ? null : Convert.ToDateTime(reader["FechaResolucion"]);
            incidencia.FirmaSupervisor = reader["FirmaSupervisor"].ToString();
            incidencia.Observaciones = reader["Observaciones"].ToString();
            incidencia.NotasComite = reader["NotasComite"].ToString();
            incidencia.documento = reader["documento"] == DBNull.Value ? null : reader["documento"].ToString();
            incidencia.ruta = reader["ruta"] == DBNull.Value ? null : reader["ruta"].ToString();


            return incidencia;
        }


    }
}
