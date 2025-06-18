using System.Collections.Generic;
using System;
using System.Text;
using System.Threading.Tasks;
using AQUA_CORE.Models.GC;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;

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
            command.Parameters.AddWithValue("@Clasificacion", c.Clasificacion);
            command.Parameters.AddWithValue("@NoOficio", c.NoOficio);
            command.Parameters.AddWithValue("@IDTipoDocto", c.IDTipoDocto);
            command.Parameters.AddWithValue("@FechaHora", c.FechaHora);
            command.Parameters.AddWithValue("@EntidadEmisora", c.EntidadEmisora);
            command.Parameters.AddWithValue("@Asunto", c.Asunto);
            command.Parameters.AddWithValue("@Telefono", c.Telefono);
            command.Parameters.AddWithValue("@SellosCorrespondientes", c.SellosCorrespondientes);
            command.Parameters.AddWithValue("@UsuarioFirma", c.UsuarioFirma);
            command.Parameters.AddWithValue("@Observaciones", c.Observaciones);
            command.Parameters.AddWithValue("@IDEstado", c.IDEstado);
            command.Parameters.AddWithValue("@Area", c.Area);
            command.Parameters.AddWithValue("@idDepartamento", c.idDepartamento);
            command.Parameters.AddWithValue("@RecibioApoyo", c.RecibioApoyo);
            command.Parameters.AddWithValue("@IDBeneficio", c.IDBeneficio);
            command.Parameters.AddWithValue("@PorcentajeBeneficio", c.PorcentajeBeneficio);
            command.Parameters.AddWithValue("@ApoyoEconomicoMonto", c.ApoyoEconomicoMonto);
            command.Parameters.AddWithValue("@Facebook", c.Facebook);
            command.Parameters.AddWithValue("@Twitter", c.Twitter);
            command.Parameters.AddWithValue("@OtraRedSocial", c.OtraRedSocial);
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
            command.Parameters.AddWithValue("@SellosCorrespondientes", c.SellosCorrespondientes);
            command.Parameters.AddWithValue("@UsuarioFirma", c.UsuarioFirma);
            command.Parameters.AddWithValue("@Observaciones", c.Observaciones);
            command.Parameters.AddWithValue("@IDEstado", c.IDEstado);
            command.Parameters.AddWithValue("@Area", c.Area);
            command.Parameters.AddWithValue("@idDepartamento", c.idDepartamento);
            command.Parameters.AddWithValue("@RecibioApoyo", c.RecibioApoyo);
            command.Parameters.AddWithValue("@IDBeneficio", c.IDBeneficio);
            command.Parameters.AddWithValue("@PorcentajeBeneficio", c.PorcentajeBeneficio);
            command.Parameters.AddWithValue("@ApoyoEconomicoMonto", c.ApoyoEconomicoMonto);
            command.Parameters.AddWithValue("@Facebook", c.Facebook);
            command.Parameters.AddWithValue("@Twitter", c.Twitter);
            command.Parameters.AddWithValue("@OtraRedSocial", c.OtraRedSocial);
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
                IDBeneficio = Convert.ToInt32(reader["IDBeneficio"]) // Corregido aquí
            };
        }


        public async Task<IEnumerable<Correspondencia>> FiltrarCorrespondencia(GCFiltroviewModel filtro)
        {
            var listado = new List<Correspondencia>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var query = new StringBuilder("SELECT * FROM correspondencia WHERE 1=1");

                    if (filtro.ID.HasValue)
                        query.Append(" AND ID = @ID");

                   

                    if (!string.IsNullOrEmpty(filtro.Status))
                        query.Append(" AND Status = @Status");

                    using (var command = new MySqlCommand(query.ToString(), connection))
                    {
                        if (filtro.ID.HasValue)
                            command.Parameters.AddWithValue("@ID", filtro.ID);


                        if (!string.IsNullOrEmpty(filtro.Status))
                            command.Parameters.AddWithValue("@Status", filtro.Status);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var c = new Correspondencia
                                {
                                    ID = (int)reader["ID"],
                                    Asunto = (string)reader["Asunto"],
                                    FechaHora = (DateTime)reader["FechaHora"],
                                    Status = reader["Status"]?.ToString(),
                                    idDepartamento = (int)reader["idDepartamento"]
                                };

                                listado.Add(c);
                            }
                        }
                    }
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
                    ID = reader.GetInt32("ID"),
                    Clasificacion = reader["Clasificacion"]?.ToString(),
                    NoOficio = reader["NoOficio"]?.ToString(),
                    IDTipoDocto = reader.GetInt32("IDTipoDocto"),
                    FechaHora = reader.GetDateTime("FechaHora"),
                    EntidadEmisora = reader["EntidadEmisora"]?.ToString(),
                    Asunto = reader["Asunto"]?.ToString(),
                    Telefono = reader["Telefono"]?.ToString(),
                    SellosCorrespondientes = reader["SellosCorrespondientes"]?.ToString(),
                    UsuarioFirma = reader["UsuarioFirma"]?.ToString(),
                    Observaciones = reader["Observaciones"]?.ToString(),
                    IDEstado = reader.GetInt32("IDEstado"),
                    Area = reader["Area"]?.ToString(),
                    idDepartamento = reader.GetInt32("idDepartamento"),
                    RecibioApoyo = reader.GetBoolean("RecibioApoyo"),
                    IDBeneficio = reader.GetInt32("IDBeneficio"),
                    PorcentajeBeneficio = reader.GetInt32("PorcentajeBeneficio"),
                    ApoyoEconomicoMonto = reader.GetDecimal("ApoyoEconomicoMonto"),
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


    }
}

