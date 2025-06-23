using System.Collections.Generic;
using System;
using System.Text;
using System.Threading.Tasks;
using AQUA_CORE.Models.GC;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using System.Data;
using AQUA_CORE.Helpers;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioGC
    {
        Task CrearAsync(Correspondencia correspondencia);
        Task<IEnumerable<Correspondencia>> ObtenerListado();
        Task<Correspondencia> ObtenerDetalleAsync(int id);
        Task ModificarAsync(Correspondencia correspondencia);
        Task EliminarAsync(int id);
        Task<IEnumerable<Correspondencia>> FiltrarCorrespondencia(GCFiltroviewModel filtro);
        Task CrearSeguimientoAsync(SeguimientoCorrespondencia seguimiento);
        Task<IEnumerable<SeguimientoCorrespondencia>> ObtenerSeguimientosPorCorrespondenciaAsync(int idCorrespondencia);

        Task<IEnumerable<listadocorrespondencia>> ObtenerListadoV();
        Task<IEnumerable<Correspondencia>> ObtenerClasificacionesPorTipo(int idTipoDocto);


        // Evento
        Task<IEnumerable<Evento>> ObtenerEventosAsync();
        Task<Evento?> ObtenerEventoPorIdAsync(int id);
        Task CrearEventoAsync(Evento evento);
        Task EditarEventoAsync(Evento evento);
        Task EliminarEventoAsync(int id);


        Task<int> ObtenerTotalCorrespondencias();

        // Método para obtener datos de gráfica fecha y estado
        Task<List<GraficoFechaEstadoVMViewModels>> ObtenerDatosPorFechaYEstadoAsync();

    }


    public class RepositorioGC : IRepositorioGC
    {
        private readonly string connectionString;

        public RepositorioGC(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(Correspondencia c)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"INSERT INTO correspondencia 
                (Clasificacion, NoOficio, IDTipoDocto, FechaHora, EntidadEmisora, Asunto, Telefono, 
                 SellosCorrespondientes, UsuarioFirma, Observaciones, IDEstado, Area, idDepartamento, 
                 RecibioApoyo, IDBeneficio, PorcentajeBeneficio, ApoyoEconomicoMonto, Facebook, Twitter, 
                 OtraRedSocial, Status, Ruta, Documento)
                VALUES 
                (@Clasificacion, @NoOficio, @IDTipoDocto, @FechaHora, @EntidadEmisora, @Asunto, @Telefono, 
                 @SellosCorrespondientes, @UsuarioFirma, @Observaciones, @IDEstado, @Area, @idDepartamento, 
                 @RecibioApoyo, @IDBeneficio, @PorcentajeBeneficio, @ApoyoEconomicoMonto, @Facebook, @Twitter, 
                 @OtraRedSocial, @Status, @Ruta, @Documento)";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", c.ID);
            command.Parameters.AddWithValue("@Clasificacion", c.Clasificacion);
            command.Parameters.AddWithValue("@NoOficio", c.NoOficio);
            command.Parameters.AddWithValue("@IDTipoDocto", c.IDTipoDocto);
            command.Parameters.AddWithValue("@FechaHora", c.FechaHora);
            command.Parameters.AddWithValue("@EntidadEmisora", c.EntidadEmisora);
            command.Parameters.AddWithValue("@Asunto", c.Asunto);
            command.Parameters.AddWithValue("@Telefono", c.Telefono);
            command.Parameters.AddWithValue("@SellosCorrespondientes", (object?)c.SellosCorrespondientes ?? DBNull.Value);
            command.Parameters.AddWithValue("@UsuarioFirma", (object?)c.UsuarioFirma ?? DBNull.Value);
            command.Parameters.AddWithValue("@Observaciones", (object?)c.Observaciones ?? DBNull.Value);
            command.Parameters.AddWithValue("@IDEstado", c.IDEstado);
            command.Parameters.AddWithValue("@Area", c.Area);
            command.Parameters.AddWithValue("@idDepartamento", c.idDepartamento);
            command.Parameters.AddWithValue("@RecibioApoyo", c.RecibioApoyo);
            command.Parameters.AddWithValue("@IDBeneficio", c.IDBeneficio);
            command.Parameters.AddWithValue("@PorcentajeBeneficio", (object?)c.PorcentajeBeneficio ?? DBNull.Value);
            command.Parameters.AddWithValue("@ApoyoEconomicoMonto", (object?)c.ApoyoEconomicoMonto ?? DBNull.Value);
            command.Parameters.AddWithValue("@Facebook", (object?)c.Facebook ?? DBNull.Value);
            command.Parameters.AddWithValue("@Twitter", (object?)c.Twitter ?? DBNull.Value);
            command.Parameters.AddWithValue("@OtraRedSocial", (object?)c.OtraRedSocial ?? DBNull.Value);
            command.Parameters.AddWithValue("@Status", c.Status);
            command.Parameters.AddWithValue("@Ruta", c.Ruta);
            command.Parameters.AddWithValue("@Documento", c.Documento);

            await command.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<Correspondencia>> ObtenerListado()
        {
            var lista = new List<Correspondencia>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM correspondencia";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(MapearCorrespondencia(reader));
            }

            return lista;
        }

        public async Task<Correspondencia> ObtenerDetalleAsync(int id)
        {
            Correspondencia correspondencia = null;

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM correspondencia WHERE ID = @ID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                correspondencia = MapearCorrespondencia(reader);
            }

            return correspondencia;
        }

        public async Task ModificarAsync(Correspondencia c)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"UPDATE correspondencia SET 
                Clasificacion = @Clasificacion,
                NoOficio = @NoOficio,
                IDTipoDocto = @IDTipoDocto,
                FechaHora = @FechaHora,
                EntidadEmisora = @EntidadEmisora,
                Asunto = @Asunto,
                Telefono = @Telefono,
                SellosCorrespondientes = @SellosCorrespondientes,
                UsuarioFirma = @UsuarioFirma,
                Observaciones = @Observaciones,
                IDEstado = @IDEstado,
                Area = @Area,
                idDepartamento = @idDepartamento,
                RecibioApoyo = @RecibioApoyo,
                IDBeneficio = @IDBeneficio,
                PorcentajeBeneficio = @PorcentajeBeneficio,
                ApoyoEconomicoMonto = @ApoyoEconomicoMonto,
                Facebook = @Facebook,
                Twitter = @Twitter,
                OtraRedSocial = @OtraRedSocial,
                Status = @Status,
                Ruta = @Ruta,
                Documento = @Documento
                WHERE ID = @ID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", c.ID);
            command.Parameters.AddWithValue("@Clasificacion", c.Clasificacion);
            command.Parameters.AddWithValue("@NoOficio", c.NoOficio);
            command.Parameters.AddWithValue("@IDTipoDocto", c.IDTipoDocto);
            command.Parameters.AddWithValue("@FechaHora", c.FechaHora);
            command.Parameters.AddWithValue("@EntidadEmisora", c.EntidadEmisora);
            command.Parameters.AddWithValue("@Asunto", c.Asunto);
            command.Parameters.AddWithValue("@Telefono", c.Telefono);
            command.Parameters.AddWithValue("@SellosCorrespondientes", (object?)c.SellosCorrespondientes ?? DBNull.Value);
            command.Parameters.AddWithValue("@UsuarioFirma", (object?)c.UsuarioFirma ?? DBNull.Value);
            command.Parameters.AddWithValue("@Observaciones", (object?)c.Observaciones ?? DBNull.Value);
            command.Parameters.AddWithValue("@IDEstado", c.IDEstado);
            command.Parameters.AddWithValue("@Area", c.Area);
            command.Parameters.AddWithValue("@idDepartamento", c.idDepartamento);
            command.Parameters.AddWithValue("@RecibioApoyo", c.RecibioApoyo);
            command.Parameters.AddWithValue("@IDBeneficio", c.IDBeneficio);
            command.Parameters.AddWithValue("@PorcentajeBeneficio", (object?)c.PorcentajeBeneficio ?? DBNull.Value);
            command.Parameters.AddWithValue("@ApoyoEconomicoMonto", (object?)c.ApoyoEconomicoMonto ?? DBNull.Value);
            command.Parameters.AddWithValue("@Facebook", (object?)c.Facebook ?? DBNull.Value);
            command.Parameters.AddWithValue("@Twitter", (object?)c.Twitter ?? DBNull.Value);
            command.Parameters.AddWithValue("@OtraRedSocial", (object?)c.OtraRedSocial ?? DBNull.Value);
            command.Parameters.AddWithValue("@Status", c.Status);
            command.Parameters.AddWithValue("@Ruta", c.Ruta);
            command.Parameters.AddWithValue("@Documento", c.Documento);
        
            
           


            await command.ExecuteNonQueryAsync();
        }

        public async Task EliminarAsync(int id)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "DELETE FROM correspondencia WHERE ID = @ID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", id);

            await command.ExecuteNonQueryAsync();
        }

        private Correspondencia MapearCorrespondencia(MySqlDataReader reader)
        {
            return new Correspondencia
            {
                ID = Convert.ToInt32(reader["ID"]),
                Clasificacion = reader["Clasificacion"].ToString(),
                NoOficio = reader["NoOficio"].ToString(),
                IDTipoDocto = Convert.ToInt32(reader["IDTipoDocto"]),
                FechaHora = Convert.ToDateTime(reader["FechaHora"]),
                EntidadEmisora = reader["EntidadEmisora"].ToString(),
                Asunto = reader["Asunto"].ToString(),
                Telefono = reader["Telefono"].ToString(),
                SellosCorrespondientes = reader["SellosCorrespondientes"].ToString(),
                UsuarioFirma = reader["UsuarioFirma"].ToString(),
                Observaciones = reader["Observaciones"].ToString(),
                IDEstado = Convert.ToInt32(reader["IDEstado"]),
                Area = reader["Area"].ToString(),
                idDepartamento = (int)reader["idDepartamento"],
                RecibioApoyo = Convert.ToBoolean(reader["RecibioApoyo"]), // Corregido aquí
                IDBeneficio = Convert.ToInt32(reader["IDBeneficio"]), // Corregido aquí
                ApoyoEconomicoMonto = reader["ApoyoEconomicoMonto"] != DBNull.Value ? Convert.ToDecimal(reader["ApoyoEconomicoMonto"]) : 0,
                PorcentajeBeneficio = reader["PorcentajeBeneficio"] != DBNull.Value ? Convert.ToString(reader["PorcentajeBeneficio"]) : null

            };
        }


        public async Task<IEnumerable<Correspondencia>> FiltrarCorrespondencia(GCFiltroviewModel filtro)
        {
            var listado = new List<Correspondencia>();

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                var query = new StringBuilder("SELECT * FROM correspondencia WHERE 1=1");

                if (filtro.ID.HasValue)
                    query.Append(" AND ID = @ID");

                if (!string.IsNullOrEmpty(filtro.Clasificacion))
                    query.Append(" AND Clasificacion = @Clasificacion");

                if (!string.IsNullOrEmpty(filtro.NoOficio))
                    query.Append(" AND NoOficio LIKE @NoOficio");

                if (!string.IsNullOrEmpty(filtro.EntidadEmisora))
                    query.Append(" AND EntidadEmisora LIKE @EntidadEmisora");

                if (filtro.FechaHora.HasValue)
                    query.Append(" AND DATE(FechaHora) = @FechaHora");

                if (!string.IsNullOrEmpty(filtro.Status))
                    query.Append(" AND Status = @Status");

                using var command = new MySqlCommand(query.ToString(), connection);

                if (filtro.ID.HasValue)
                    command.Parameters.AddWithValue("@ID", filtro.ID);

                if (!string.IsNullOrEmpty(filtro.Clasificacion))
                    command.Parameters.AddWithValue("@Clasificacion", filtro.Clasificacion);

                if (!string.IsNullOrEmpty(filtro.NoOficio))
                    command.Parameters.AddWithValue("@NoOficio", $"%{filtro.NoOficio}%");

                if (!string.IsNullOrEmpty(filtro.EntidadEmisora))
                    command.Parameters.AddWithValue("@EntidadEmisora", $"%{filtro.EntidadEmisora}%");

                if (filtro.FechaHora.HasValue)
                    command.Parameters.AddWithValue("@FechaHora", filtro.FechaHora.Value.Date);

                if (!string.IsNullOrEmpty(filtro.Status))
                    command.Parameters.AddWithValue("@Status", filtro.Status);

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    listado.Add(MapearCorrespondencia(reader));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al filtrar correspondencia: {ex.Message}");
            }

            return listado;
        }

        public async Task CrearSeguimientoAsync(SeguimientoCorrespondencia s)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"INSERT INTO seguimiento_correspondencia
        (IDCorrespondencia, TipoCorrespondencia, FechaSeguimiento, UsuarioResponsable, Observaciones, AccionesTomadas, IDEstado, DocumentoAdjunto, RutaAdjunto)
        VALUES
        (@IDCorrespondencia, @TipoCorrespondencia, @FechaSeguimiento, @UsuarioResponsable, @Observaciones, @AccionesTomadas, @IDEstado, @DocumentoAdjunto, @RutaAdjunto)";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@IDCorrespondencia", s.IDCorrespondencia);
            command.Parameters.AddWithValue("@TipoCorrespondencia", s.TipoCorrespondencia);
            command.Parameters.AddWithValue("@FechaSeguimiento", s.FechaSeguimiento);
            command.Parameters.AddWithValue("@UsuarioResponsable", s.UsuarioResponsable);
            command.Parameters.AddWithValue("@Observaciones", s.Observaciones);
            command.Parameters.AddWithValue("@AccionesTomadas", s.AccionesTomadas);
            command.Parameters.AddWithValue("@IDEstado", s.IDEstado);
            command.Parameters.AddWithValue("@DocumentoAdjunto", s.DocumentoAdjunto);
            command.Parameters.AddWithValue("@RutaAdjunto", s.RutaAdjunto);

            await command.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<SeguimientoCorrespondencia>> ObtenerSeguimientosPorCorrespondenciaAsync(int idCorrespondencia)
        {
            var lista = new List<SeguimientoCorrespondencia>();
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM seguimiento_correspondencia WHERE IDCorrespondencia = @ID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", idCorrespondencia);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new SeguimientoCorrespondencia
                {
                    IDSeguimiento = Convert.ToInt32(reader["IDSeguimiento"]),
                    IDCorrespondencia = Convert.ToInt32(reader["IDCorrespondencia"]),
                    TipoCorrespondencia = reader["TipoCorrespondencia"]?.ToString(),
                    FechaSeguimiento = Convert.ToDateTime(reader["FechaSeguimiento"]),
                    UsuarioResponsable = reader["UsuarioResponsable"]?.ToString(),
                    Observaciones = reader["Observaciones"]?.ToString(),
                    AccionesTomadas = reader["AccionesTomadas"]?.ToString(),
                    IDEstado = Convert.ToInt32(reader["IDEstado"]),
                    DocumentoAdjunto = reader["DocumentoAdjunto"]?.ToString(),
                    RutaAdjunto = reader["RutaAdjunto"]?.ToString()
                });
            }

            return lista;
        }

        public async Task<IEnumerable<listadocorrespondencia>> ObtenerListadoV()
        {
            var lista = new List<listadocorrespondencia>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM listadocorrespondencia";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var item = new listadocorrespondencia
                {
                    ID = reader.GetIntOrDefault("ID"),
                    Clasificacion = reader.GetStringOrEmpty("Clasificacion"),
                    NoOficio = reader.GetStringOrEmpty("NoOficio"),
                    IDTipoDocto = reader.GetIntOrDefault("IDTipoDocto"),
                    FechaHora = reader.GetDateTimeOrDefault("FechaHora"),
                    EntidadEmisora = reader.GetStringOrEmpty("EntidadEmisora"),
                    Asunto = reader.GetStringOrEmpty("Asunto"),
                    Telefono = reader.GetStringOrEmpty("Telefono"),
                    SellosCorrespondientes = reader.GetStringOrEmpty("SellosCorrespondientes"),
                    UsuarioFirma = reader.GetStringOrEmpty("UsuarioFirma"),
                    Observaciones = reader.GetStringOrEmpty("Observaciones"),
                    IDEstado = reader.GetIntOrDefault("IDEstado"),
                    Area = reader.GetStringOrEmpty("Area"),
                    idDepartamento = reader.GetIntOrDefault("idDepartamento"),
                    RecibioApoyo = reader.GetBoolOrFalse("RecibioApoyo"),
                    IDBeneficio = reader.GetIntOrDefault("IDBeneficio"),
                    PorcentajeBeneficio = reader.GetIntOrDefault("PorcentajeBeneficio"),
                    ApoyoEconomicoMonto = reader.GetDecimalOrDefault("ApoyoEconomicoMonto"),
                    Facebook = reader.GetStringOrEmpty("Facebook"),
                    Twitter = reader.GetStringOrEmpty("Twitter"),
                    OtraRedSocial = reader.GetStringOrEmpty("OtraRedSocial"),
                    Status = reader.GetStringOrEmpty("Status"),
                    Ruta = reader.GetStringOrEmpty("Ruta"),
                    Documento = reader.GetStringOrEmpty("Documento"),
                    TipoCorrespondencia = reader.GetStringOrEmpty("TipoCorrespondencia"),
                    Estado = reader.GetStringOrEmpty("Estado"),
                    Beneficio = reader.GetStringOrEmpty("Beneficio"),
                    NombreDepartamento = reader.GetStringOrEmpty("NombreDepartamento")
                    ID = reader["ID"] != DBNull.Value ? Convert.ToInt32(reader["ID"]) : 0,
                    Clasificacion = reader["Clasificacion"]?.ToString(),
                    NoOficio = reader["NoOficio"]?.ToString(),
                    IDTipoDocto = reader["IDTipoDocto"] != DBNull.Value ? Convert.ToInt32(reader["IDTipoDocto"]) : 0,
                    FechaHora = reader["FechaHora"] != DBNull.Value ? Convert.ToDateTime(reader["FechaHora"]) : DateTime.MinValue,
                    EntidadEmisora = reader["EntidadEmisora"]?.ToString(),
                    Asunto = reader["Asunto"]?.ToString(),
                    Telefono = reader["Telefono"]?.ToString(),
                    SellosCorrespondientes = reader["SellosCorrespondientes"]?.ToString(),
                    UsuarioFirma = reader["UsuarioFirma"]?.ToString(),
                    Observaciones = reader["Observaciones"]?.ToString(),
                    IDEstado = reader["IDEstado"] != DBNull.Value ? Convert.ToInt32(reader["IDEstado"]) : 0,
                    Area = reader["Area"]?.ToString(),
                    idDepartamento = reader["idDepartamento"] != DBNull.Value ? Convert.ToInt32(reader["idDepartamento"]) : 0,
                    RecibioApoyo = reader["RecibioApoyo"] != DBNull.Value ? Convert.ToBoolean(reader["RecibioApoyo"]) : false,
                    IDBeneficio = reader["IDBeneficio"] != DBNull.Value ? Convert.ToInt32(reader["IDBeneficio"]) : 0,
                    PorcentajeBeneficio = reader["PorcentajeBeneficio"] != DBNull.Value ? Convert.ToInt32(reader["PorcentajeBeneficio"]) : 0,
                    ApoyoEconomicoMonto = reader["ApoyoEconomicoMonto"] != DBNull.Value ? Convert.ToDecimal(reader["ApoyoEconomicoMonto"]) : 0m,
                    Facebook = reader["Facebook"]?.ToString(),
                    Twitter = reader["Twitter"]?.ToString(),
                    OtraRedSocial = reader["OtraRedSocial"]?.ToString(),
                    Status = reader["Status"]?.ToString(),
                    Ruta = reader["Ruta"]?.ToString(),
                    Documento = reader["Documento"]?.ToString(),
                    TipoCorrespondencia = reader["TipoCorrespondencia"]?.ToString(),
                    Estado = reader["Estado"]?.ToString(),
                    Beneficio = reader["Beneficio"]?.ToString(),
                    NombreDepartamento = reader["NombreDepartamento"]?.ToString()
                };


                lista.Add(item);
            }

            return lista;
        }

        public async Task<IEnumerable<Correspondencia>> ObtenerClasificacionesPorTipo(int idTipoDocto)
        {
            var lista = new List<Correspondencia>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"SELECT DISTINCT Clasificacion 
                  FROM correspondencia 
                  WHERE IDTipoDocto = @IDTipoDocto";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@IDTipoDocto", idTipoDocto);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new Correspondencia
                {
                    Clasificacion = reader["Clasificacion"].ToString()
                });
            }

            return lista;
        }

        // Evento
        public async Task<IEnumerable<Evento>> ObtenerEventosAsync()
        {
            var lista = new List<Evento>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM evento ORDER BY FechaRegistro DESC";
            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new Evento
                {
                    IDEv = reader.GetInt32("IDEv"),
                    TipoEvento = reader.GetString("TipoEvento"),
                    Estatus = reader.GetString("Estatus"),
                    EsVirtual = reader.GetBoolean("EsVirtual"),
                    EnlaceVirtual = reader["EnlaceVirtual"]?.ToString(),
                    DuracionMinutos = reader.GetInt32("DuracionMinutos"),
                    Creadopor = reader.GetString("Creadopor"),
                    FechaRegistro = reader.GetDateTime("FechaRegistro"),
                    HoraI = reader.GetTimeSpan("HoraI"),
                    HoraF = reader.GetTimeSpan("HoraF"),
                    Lugar = reader["Lugar"]?.ToString(),
                    UbicacionDetallada = reader["UbicacionDetallada"]?.ToString(),
                    Titulo = reader.GetString("Titulo"),
                    Tema = reader.GetString("Tema"),
                    IDDepartamento = reader.GetInt32("IDDepartamento"),
                    Responsable = reader.GetString("Responsable"),
                    NoPersonas = reader.GetInt32("NoPersonas"),
                    ParticipacionAbierta = reader.GetBoolean("ParticipacionAbierta"),
                    PublicoObjetivo = reader["PublicoObjetivo"]?.ToString(),
                    Observacion1 = reader["Observacion1"]?.ToString(),
                    Observacion2 = reader["Observacion2"]?.ToString(),
                    Ruta = reader["Ruta"]?.ToString(),
                    Documento = reader["Documento"]?.ToString()
                });
            }

            return lista;
        }

        public async Task<Evento?> ObtenerEventoPorIdAsync(int id)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM evento WHERE IDEv = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Evento
                {
                    IDEv = reader.GetInt32("IDEv"),
                    TipoEvento = reader.GetString("TipoEvento"),
                    Estatus = reader.GetString("Estatus"),
                    EsVirtual = reader.GetBoolean("EsVirtual"),
                    EnlaceVirtual = reader["EnlaceVirtual"]?.ToString(),
                    DuracionMinutos = reader.GetInt32("DuracionMinutos"),
                    Creadopor = reader.GetString("Creadopor"),
                    FechaRegistro = reader.GetDateTime("FechaRegistro"),
                    HoraI = reader.GetTimeSpan("HoraI"),
                    HoraF = reader.GetTimeSpan("HoraF"),
                    Lugar = reader["Lugar"]?.ToString(),
                    UbicacionDetallada = reader["UbicacionDetallada"]?.ToString(),
                    Titulo = reader.GetString("Titulo"),
                    Tema = reader.GetString("Tema"),
                    IDDepartamento = reader.GetInt32("IDDepartamento"),
                    Responsable = reader.GetString("Responsable"),
                    NoPersonas = reader.GetInt32("NoPersonas"),
                    ParticipacionAbierta = reader.GetBoolean("ParticipacionAbierta"),
                    PublicoObjetivo = reader["PublicoObjetivo"]?.ToString(),
                    Observacion1 = reader["Observacion1"]?.ToString(),
                    Observacion2 = reader["Observacion2"]?.ToString(),
                    Ruta = reader["Ruta"]?.ToString(),
                    Documento = reader["Documento"]?.ToString()
                   

                };
            }

            return null;
        }

        public async Task CrearEventoAsync(Evento evento)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"INSERT INTO evento 
        (TipoEvento, Estatus, EsVirtual, EnlaceVirtual, DuracionMinutos, Creadopor, FechaRegistro, HoraI, HoraF, Lugar, UbicacionDetallada,
         Titulo, Tema, IDDepartamento, Responsable, NoPersonas, ParticipacionAbierta, PublicoObjetivo, Observacion1, Observacion2, Ruta, Documento)
        VALUES
        (@TipoEvento, @Estatus, @EsVirtual, @EnlaceVirtual, @DuracionMinutos, @Creadopor, @FechaRegistro, @HoraI, @HoraF, @Lugar, @UbicacionDetallada,
         @Titulo, @Tema, @IDDepartamento, @Responsable, @NoPersonas, @ParticipacionAbierta, @PublicoObjetivo, @Observacion1, @Observacion2, @Ruta, @Documento)";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@TipoEvento", evento.TipoEvento ?? "");
            command.Parameters.AddWithValue("@Estatus", evento.Estatus ?? "");
            command.Parameters.AddWithValue("@EsVirtual", evento.EsVirtual);
            command.Parameters.AddWithValue("@EnlaceVirtual", evento.EnlaceVirtual ?? "");
            command.Parameters.AddWithValue("@DuracionMinutos", evento.DuracionMinutos);
            command.Parameters.AddWithValue("@Creadopor", evento.Creadopor ?? "Sistema");
            command.Parameters.AddWithValue("@FechaRegistro", evento.FechaRegistro);
            command.Parameters.AddWithValue("@HoraI", evento.HoraI);
            command.Parameters.AddWithValue("@HoraF", evento.HoraF);
            command.Parameters.AddWithValue("@Lugar", evento.Lugar ?? "");
            command.Parameters.AddWithValue("@UbicacionDetallada", evento.UbicacionDetallada ?? "");
            command.Parameters.AddWithValue("@Titulo", evento.Titulo ?? "");
            command.Parameters.AddWithValue("@Tema", evento.Tema ?? "");
            command.Parameters.AddWithValue("@IDDepartamento", evento.IDDepartamento);
            command.Parameters.AddWithValue("@Responsable", evento.Responsable ?? "");
            command.Parameters.AddWithValue("@NoPersonas", evento.NoPersonas);
            command.Parameters.AddWithValue("@ParticipacionAbierta", evento.ParticipacionAbierta);
            command.Parameters.AddWithValue("@PublicoObjetivo", evento.PublicoObjetivo ?? "");
            command.Parameters.AddWithValue("@Observacion1", evento.Observacion1 ?? "");
            command.Parameters.AddWithValue("@Observacion2", evento.Observacion2 ?? "");
            command.Parameters.AddWithValue("@Ruta", evento.Ruta ?? "");
            command.Parameters.AddWithValue("@Documento", evento.Documento ?? "");


            await command.ExecuteNonQueryAsync();
        }



        public async Task EditarEventoAsync(Evento evento)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"UPDATE evento SET
        TipoEvento = @TipoEvento, Estatus = @Estatus, EsVirtual = @EsVirtual,
        EnlaceVirtual = @EnlaceVirtual, DuracionMinutos = @DuracionMinutos,
        Creadopor = @Creadopor, FechaRegistro = @FechaRegistro,
        HoraI = @HoraI, HoraF = @HoraF, Lugar = @Lugar, UbicacionDetallada = @UbicacionDetallada,
        Titulo = @Titulo, Tema = @Tema, IDDepartamento = @IDDepartamento, Responsable = @Responsable,
        NoPersonas = @NoPersonas, ParticipacionAbierta = @ParticipacionAbierta,
        PublicoObjetivo = @PublicoObjetivo, Observacion1 = @Observacion1, Observacion2 = @Observacion2,
        Ruta = @Ruta, Documento = @Documento
        WHERE IDEv = @IDEv";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@IDEv", evento.IDEv);
            command.Parameters.AddWithValue("@TipoEvento", evento.TipoEvento);
            command.Parameters.AddWithValue("@Estatus", evento.Estatus);
            command.Parameters.AddWithValue("@EsVirtual", evento.EsVirtual);
            command.Parameters.AddWithValue("@EnlaceVirtual", evento.EnlaceVirtual);
            command.Parameters.AddWithValue("@DuracionMinutos", evento.DuracionMinutos);
            command.Parameters.AddWithValue("@Creadopor", evento.Creadopor);
            command.Parameters.AddWithValue("@FechaRegistro", evento.FechaRegistro);
            command.Parameters.AddWithValue("@HoraI", evento.HoraI);
            command.Parameters.AddWithValue("@HoraF", evento.HoraF);
            command.Parameters.AddWithValue("@Lugar", evento.Lugar);
            command.Parameters.AddWithValue("@UbicacionDetallada", evento.UbicacionDetallada);
            command.Parameters.AddWithValue("@Titulo", evento.Titulo);
            command.Parameters.AddWithValue("@Tema", evento.Tema);
            command.Parameters.AddWithValue("@IDDepartamento", evento.IDDepartamento);
            command.Parameters.AddWithValue("@Responsable", evento.Responsable);
            command.Parameters.AddWithValue("@NoPersonas", evento.NoPersonas);
            command.Parameters.AddWithValue("@ParticipacionAbierta", evento.ParticipacionAbierta);
            command.Parameters.AddWithValue("@PublicoObjetivo", evento.PublicoObjetivo);
            command.Parameters.AddWithValue("@Observacion1", evento.Observacion1);
            command.Parameters.AddWithValue("@Observacion2", evento.Observacion2);
            command.Parameters.AddWithValue("@Ruta", evento.Ruta);
            command.Parameters.AddWithValue("@Documento", evento.Documento);

            await command.ExecuteNonQueryAsync();
        }

        public async Task EliminarEventoAsync(int id)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "DELETE FROM evento WHERE IDEv = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            await command.ExecuteNonQueryAsync();
        }

        public async Task<int> ObtenerTotalCorrespondencias()
        {
            using var conexion = new MySqlConnection(connectionString);
            await conexion.OpenAsync();

            var comando = new MySqlCommand("SELECT COUNT(*) FROM correspondencia", conexion);
            var resultado = await comando.ExecuteScalarAsync();

            return Convert.ToInt32(resultado);
        }


        public async Task<List<GraficoFechaEstadoVMViewModels>> ObtenerDatosPorFechaYEstadoAsync()
        {
            var lista = new List<GraficoFechaEstadoVMViewModels>();

            using var conexion = new MySqlConnection(connectionString);
            await conexion.OpenAsync();

            var query = "SELECT Fecha, Estado, Total FROM vw_dashboard_correspondencia ORDER BY Fecha, Estado;";

            using var comando = new MySqlCommand(query, conexion);
            using var reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                DateTime fecha = reader.IsDBNull("Fecha") ? DateTime.MinValue : reader.GetDateTime("Fecha");
                string estado = reader.IsDBNull("Estado") ? "Sin Estado" : reader.GetString("Estado");
                int total = reader.IsDBNull("Total") ? 0 : Convert.ToInt32(reader["Total"]);

                lista.Add(new GraficoFechaEstadoVMViewModels
                {
                    Fecha = fecha,
                    Estado = estado,
                    Total = total
                });
            }

            return lista;
        }









    }
}

