using System.Collections.Generic;
using System;
using System.Text;
using System.Threading.Tasks;
using AQUA_CORE.Models.GC;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using System.Data;
using AQUA_CORE.Helpers;
using AQUA_CORE.ViewsModels.RH;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using AQUA_CORE.Models.rh;
using AQUA_CORE.Models;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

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
        Task<MemoryStream> GenerarCatalogoVacacionesExcelAsync(IEnumerable<Correspondencia> correspondencia, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
        Task<List<Correspondencia>> ObtenerCorrespondenciaAsync();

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
                    TipoEvento = reader["TipoEvento"]?.ToString() ?? "",
                    Estatus = reader["Estatus"]?.ToString() ?? "",
                    EsVirtual = reader.GetBoolean("EsVirtual"),
                    EnlaceVirtual = reader["EnlaceVirtual"]?.ToString() ?? "",
                    DuracionMinutos = reader.GetInt32("DuracionMinutos"),
                    Creadopor = reader["Creadopor"]?.ToString() ?? "",
                    FechaRegistro = reader.GetDateTime("FechaRegistro"),
                    HoraI = reader.GetTimeSpan("HoraI"),
                    HoraF = reader.GetTimeSpan("HoraF"),
                    Lugar = reader["Lugar"]?.ToString() ?? "",
                    UbicacionDetallada = reader["UbicacionDetallada"]?.ToString() ?? "",
                    Titulo = reader["Titulo"]?.ToString() ?? "",
                    Tema = reader["Tema"]?.ToString() ?? "",
                    IDDepartamento = reader["IDDepartamento"]?.ToString() ?? "",
                    Responsable = reader["Responsable"]?.ToString() ?? "",
                    NoPersonas = reader.GetInt32("NoPersonas"),
                    ParticipacionAbierta = reader.GetBoolean("ParticipacionAbierta"),
                    PublicoObjetivo = reader["PublicoObjetivo"]?.ToString() ?? "",
                    Observacion1 = reader["Observacion1"]?.ToString() ?? "",
                    Observacion2 = reader["Observacion2"]?.ToString() ?? "",
                    Ruta = reader["Ruta"]?.ToString() ?? "",
                    Documento = reader["Documento"]?.ToString() ?? ""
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
                    TipoEvento = reader["TipoEvento"]?.ToString() ?? "",
                    Estatus = reader["Estatus"]?.ToString() ?? "",
                    EsVirtual = reader.GetBoolean("EsVirtual"),
                    EnlaceVirtual = reader["EnlaceVirtual"]?.ToString() ?? "",
                    DuracionMinutos = reader.GetInt32("DuracionMinutos"),
                    Creadopor = reader["Creadopor"]?.ToString() ?? "",
                    FechaRegistro = reader.GetDateTime("FechaRegistro"),
                    HoraI = reader.GetTimeSpan("HoraI"),
                    HoraF = reader.GetTimeSpan("HoraF"),
                    Lugar = reader["Lugar"]?.ToString() ?? "",
                    UbicacionDetallada = reader["UbicacionDetallada"]?.ToString() ?? "",
                    Titulo = reader["Titulo"]?.ToString() ?? "",
                    Tema = reader["Tema"]?.ToString() ?? "",
                    IDDepartamento = reader["IDDepartamento"]?.ToString() ?? "",
                    Responsable = reader["Responsable"]?.ToString() ?? "",
                    NoPersonas = reader.GetInt32("NoPersonas"),
                    ParticipacionAbierta = reader.GetBoolean("ParticipacionAbierta"),
                    PublicoObjetivo = reader["PublicoObjetivo"]?.ToString() ?? "",
                    Observacion1 = reader["Observacion1"]?.ToString() ?? "",
                    Observacion2 = reader["Observacion2"]?.ToString() ?? "",
                    Ruta = reader["Ruta"]?.ToString() ?? "",
                    Documento = reader["Documento"]?.ToString() ?? ""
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
                    TipoEvento = @TipoEvento,
                    Estatus = @Estatus,
                    EsVirtual = @EsVirtual,
                    EnlaceVirtual = @EnlaceVirtual,
                    DuracionMinutos = @DuracionMinutos,
                    Creadopor = @Creadopor,
                    FechaRegistro = @FechaRegistro,
                    HoraI = @HoraI,
                    HoraF = @HoraF,
                    Lugar = @Lugar,
                    UbicacionDetallada = @UbicacionDetallada,
                    Titulo = @Titulo,
                    Tema = @Tema,
                    IDDepartamento = @IDDepartamento,
                    Responsable = @Responsable,
                    NoPersonas = @NoPersonas,
                    ParticipacionAbierta = @ParticipacionAbierta,
                    PublicoObjetivo = @PublicoObjetivo,
                    Observacion1 = @Observacion1,
                    Observacion2 = @Observacion2,
                    Ruta = @Ruta,
                    Documento = @Documento
                WHERE IDEv = @IDEv";

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@TipoEvento", evento.TipoEvento);
            command.Parameters.AddWithValue("@Estatus", evento.Estatus);
            command.Parameters.AddWithValue("@EsVirtual", evento.EsVirtual);
            command.Parameters.AddWithValue("@EnlaceVirtual", evento.EnlaceVirtual ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@DuracionMinutos", evento.DuracionMinutos);
            command.Parameters.AddWithValue("@Creadopor", evento.Creadopor);
            command.Parameters.AddWithValue("@FechaRegistro", evento.FechaRegistro);
            command.Parameters.AddWithValue("@HoraI", evento.HoraI);
            command.Parameters.AddWithValue("@HoraF", evento.HoraF);
            command.Parameters.AddWithValue("@Lugar", evento.Lugar ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@UbicacionDetallada", evento.UbicacionDetallada ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Titulo", evento.Titulo);
            command.Parameters.AddWithValue("@Tema", evento.Tema);
            command.Parameters.AddWithValue("@IDDepartamento", evento.IDDepartamento ?? "");
            command.Parameters.AddWithValue("@Responsable", evento.Responsable);
            command.Parameters.AddWithValue("@NoPersonas", evento.NoPersonas);
            command.Parameters.AddWithValue("@ParticipacionAbierta", evento.ParticipacionAbierta);
            command.Parameters.AddWithValue("@PublicoObjetivo", evento.PublicoObjetivo ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Observacion1", evento.Observacion1 ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Observacion2", evento.Observacion2 ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Ruta", evento.Ruta ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Documento", evento.Documento ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@IDEv", evento.IDEv);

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


        public async Task<MemoryStream> GenerarCatalogoVacacionesExcelAsync(IEnumerable<Correspondencia> correspondencia, string nombreEmpresa)
        {
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Correspondencia");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Título
                    worksheet.Cells["A1:L1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Usuarios Con correspondencia";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Fecha
                    worksheet.Cells["A2:L2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Empresa
                    worksheet.Cells["A3:L3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Encabezados
                    string[] headers = new string[]
                    {
                "Clasificacion","NoOficio","Tipo de Doctocumento","Fecha Hora", "Entidad Emisora", "Asunto" , "Telefono", "SellosCorrespondientes",  "UsuarioFirma","Observaciones", "Estado", "Area",
                "Departamento", "RecibioApoyo", "Beneficio","Porcentaje de Beneficio",  " Monto de ApoyoEconomico" , "Facebook",   "  Twitter",    "OtraRedSocial",    "Status", "Documento"
                    };

                    for (int i = 0; i < headers.Length; i++)
                    {
                        worksheet.Cells[5, i + 1].Value = headers[i];
                        worksheet.Cells[5, i + 1].Style.Font.Bold = true;
                        worksheet.Cells[5, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[5, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        worksheet.Cells[5, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        worksheet.Cells[5, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    // Llenar los datos
                    int row = 6;
                    foreach (var v in correspondencia)
                    {
                        worksheet.Cells[row, 1].Value = v.Clasificacion;
                        worksheet.Cells[row, 2].Value = v.NoOficio;
                        worksheet.Cells[row, 3].Value = v.IDTipoDocto;
                        worksheet.Cells[row, 4].Value = v.FechaHora?.ToString("dd/MM/yyyy");
                        worksheet.Cells[row, 5].Value = v.EntidadEmisora;
                        worksheet.Cells[row, 6].Value = v.Asunto;
                        worksheet.Cells[row, 7].Value = v.Telefono;
                        worksheet.Cells[row, 8].Value = v.SellosCorrespondientes;
                        worksheet.Cells[row, 9].Value = v.UsuarioFirma;
                        worksheet.Cells[row, 10].Value = v.Observaciones;
                        worksheet.Cells[row, 11].Value = v.IDEstado;
                        worksheet.Cells[row, 12].Value = v.Area;
                        worksheet.Cells[row, 13].Value = v.idDepartamento;
                        worksheet.Cells[row, 14].Value = v.RecibioApoyo? "Sí" : "No";
                        worksheet.Cells[row, 15].Value = v.IDBeneficio;
                        worksheet.Cells[row, 16].Value = v.PorcentajeBeneficio;
                        worksheet.Cells[row, 17].Value = v.ApoyoEconomicoMonto;
                        worksheet.Cells[row, 18].Value = v.Facebook;
                        worksheet.Cells[row, 19].Value = v.Twitter;
                        worksheet.Cells[row, 20].Value = v.OtraRedSocial;
                        worksheet.Cells[row, 21].Value = v.Status;
                        worksheet.Cells[row, 22].Value = v.Documento;
                        row++;
                    }

                    worksheet.Cells.AutoFitColumns();

                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    return stream;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar el catálogo de vacaciones en Excel", ex);
            }
        }

        public async Task<byte[]> ObtenerLogotipoEmpresaAsync()
        {
            byte[] logotipo = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT Logo_Empresa FROM empresa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                logotipo = (byte[])reader["Logo_Empresa"];
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el logotipo de la empresa: {ex.Message}");
            }

            return logotipo;
        }

        public async Task<string> ObtenerNombreEmpresaAsync()
        {
            string nombreEmpresa = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT Nombre_Empresa FROM empresa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                nombreEmpresa = reader.GetString("Nombre_Empresa");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el nombre de la empresa: {ex.Message}");
            }

            return nombreEmpresa;
        }

        public async Task<List<Correspondencia>> ObtenerCorrespondenciaAsync()
        {
            var lista = new List<Correspondencia>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string query = "SELECT * FROM correspondencia"; // Ajusta el nombre de la tabla y columnas si es necesario

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var item = new Correspondencia
                                {
                                    Clasificacion = reader["Clasificacion"]?.ToString(),
                                    NoOficio = reader["NoOficio"]?.ToString(),
                                    IDTipoDocto = reader["IDTipoDocto"] != DBNull.Value ? Convert.ToInt32(reader["IDTipoDocto"]) : 0,
                                    FechaHora = reader["FechaHora"] != DBNull.Value ? Convert.ToDateTime(reader["FechaHora"]) : (DateTime?)null,
                                    EntidadEmisora = reader["EntidadEmisora"]?.ToString(),
                                    Asunto = reader["Asunto"]?.ToString(),
                                    Telefono = reader["Telefono"]?.ToString(),
                                    SellosCorrespondientes = reader["SellosCorrespondientes"]?.ToString(),
                                    UsuarioFirma = reader["UsuarioFirma"]?.ToString(),
                                    Observaciones = reader["Observaciones"]?.ToString(),
                                    IDEstado = reader["IDEstado"] != DBNull.Value ? Convert.ToInt32(reader["IDEstado"]) : 0,
                                    Area = reader["Area"]?.ToString(),
                                    idDepartamento = reader["idDepartamento"] != DBNull.Value ? Convert.ToInt32(reader["idDepartamento"]) : 0,
                                    RecibioApoyo = reader["RecibioApoyo"] != DBNull.Value && Convert.ToBoolean(reader["RecibioApoyo"]),
                                    IDBeneficio = reader["IDBeneficio"] != DBNull.Value ? Convert.ToInt32(reader["IDBeneficio"]) : 0,
                                    PorcentajeBeneficio = reader["PorcentajeBeneficio"] != DBNull.Value ? Convert.ToString(reader["PorcentajeBeneficio"]) : null,
                                    ApoyoEconomicoMonto = reader["ApoyoEconomicoMonto"] != DBNull.Value ? Convert.ToDecimal(reader["ApoyoEconomicoMonto"]) : (decimal?)null,
                                    Facebook = reader["Facebook"]?.ToString(),
                                    Twitter = reader["Twitter"]?.ToString(),
                                    OtraRedSocial = reader["OtraRedSocial"]?.ToString(),
                                    Status = reader["Status"]?.ToString(),
                                    Documento = reader["Documento"]?.ToString()
                                };


                                lista.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener correspondencia: {ex.Message}");
                throw;
            }

            return lista;
        }




    }
}

