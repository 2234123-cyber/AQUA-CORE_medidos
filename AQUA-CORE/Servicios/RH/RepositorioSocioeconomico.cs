using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using AQUA_CORE.Models.GC;
using AQUA_CORE.Models.rh;
using MySqlConnector;
using OfficeOpenXml;
using System.Linq;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioSocioeconomico
    {
        // socio_estudio
        Task<IEnumerable<Socioeconomico>> ObtenerPaginadoAsync(int page, int pageSize, string? filtro);
        Task<int> ContarAsync(string? filtro);
        Task<int> EliminarAsync(long id);
        Task<SocioEstudioCreateVM?> ObtenerDetalleCompletoAsync(long id);

        Task<int> EditarCompletoAsync(long id, SocioEstudioCreateVM data);

        // vusuario (búsqueda para prellenar)
        Task<List<VUsuarioRh>> BuscarVUsuarioPorNombreAsync(string q);

        Task<VUsuarioRh?> ObtenerVUsuarioPorCuentaAsync(int cuenta);

        Task<long> CrearCompletoAsync(SocioEstudioCreateVM data);

        Task<SocioVivienda?> ObtenerViviendaAsync(long id);
        Task<SocioGastos?> ObtenerGastosAsync(long id);
        Task<SocioSalud?> ObtenerSaludAsync(long id);

        Task<SocioApoyos?> ObtenerApoyosAsync(long id); // 👈 NUEVO

        // Verificación
        Task<SocioVerificacion?> ObtenerVerificacionAsync(long id);

        Task<List<SocioIntegrante>> ObtenerIntegrantesAsync(long id);
        Task<List<SocioSaludFamiliar>> ObtenerSaludFamiliarAsync(long id);

        Task<MemoryStream> GenerarExcelEstudiosAsync( EstudiosExcelResult data, string nombreEmpresa, DateTime? del,DateTime? al);

        Task<EstudiosExcelResult> ListarEstudiosParaExcelAsync(DateTime? del, DateTime? al, string? q);

        Task<int> DesactivarVencidosAsync();

        // Archivos
        Task<List<SocioArchivo>> ListarArchivosAsync(long idEstudio);
        Task<long> AgregarArchivoAsync(long idEstudio, ArchivoCreate dto, Stream fileStream, string fileName, string? contentType, int? userId);
        Task<int> EliminarArchivoAsync(long idArchivo, int? userId);

        // Firmas
        Task<List<FirmaRol>> ListarRolesFirmaAsync();
        Task<List<SocioFirma>> ListarFirmasAsync(long idEstudio);
        Task<long> GuardarFirmaAsync(long idEstudio, FirmaCreate dto, Stream imagenStream, string fileName, string? contentType, int? userId);
        Task<int> EliminarFirmaAsync(long idFirma, int? userId);


    }

    public class RepositorioSocioeconomico : IRepositorioSocioeconomico
    {
        private readonly string _cs;
        private readonly IConfiguration _cfg;
        public RepositorioSocioeconomico(IConfiguration configuration)
        {
            _cs = configuration.GetConnectionString("ConexionMySql");
            _cfg = configuration;
        }

        // ==================== socio_estudio ====================



        public async Task<int> ContarAsync(string? filtro)
        {
            string sql = "SELECT COUNT(*) FROM socio_estudio";
            if (!string.IsNullOrWhiteSpace(filtro))
                sql += " WHERE nombre_solicitante LIKE @f OR municipio LIKE @f OR comunidad LIKE @f OR CAST(cuenta AS CHAR) LIKE @f";

            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();
            using var cmd = new MySqlCommand(sql, cn);

            if (!string.IsNullOrWhiteSpace(filtro))
                cmd.Parameters.AddWithValue("@f", $"%{filtro}%");

            var o = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(o);
        }

        public async Task<IEnumerable<Socioeconomico>> ObtenerPaginadoAsync(int page, int pageSize, string? filtro)
        {
            int offset = (page - 1) * pageSize;

            string sql = @"
SELECT id_estudio, cuenta, idusuario_padron, fecha_levantamiento, fecha_vencimiento, activo, folio_interno,
       nombre_solicitante, edad, comunidad, municipio
FROM socio_estudio";
            if (!string.IsNullOrWhiteSpace(filtro))
                sql += " WHERE nombre_solicitante LIKE @f OR municipio LIKE @f OR comunidad LIKE @f OR CAST(cuenta AS CHAR) LIKE @f";
            sql += " ORDER BY fecha_levantamiento DESC LIMIT @take OFFSET @skip;";

            var lista = new List<Socioeconomico>();
            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();
            using var cmd = new MySqlCommand(sql, cn);

            if (!string.IsNullOrWhiteSpace(filtro))
                cmd.Parameters.AddWithValue("@f", $"%{filtro}%");

            cmd.Parameters.AddWithValue("@take", pageSize);
            cmd.Parameters.AddWithValue("@skip", offset);

            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                int I(string n) => rd.GetOrdinal(n);
                bool N(string n) => rd.IsDBNull(I(n));

                lista.Add(new Socioeconomico
                {
                    id_estudio = rd.GetInt64(rd.GetOrdinal("id_estudio")),
                    cuenta = rd.GetInt32(rd.GetOrdinal("cuenta")),
                    idusuario_padron = rd.IsDBNull(rd.GetOrdinal("idusuario_padron"))
                        ? (int?)null : rd.GetInt32(rd.GetOrdinal("idusuario_padron")),
                    fecha_levantamiento = rd.GetDateTime(rd.GetOrdinal("fecha_levantamiento")),
                    // 👇 NUEVO MAPE0
                    fecha_vencimiento = N("fecha_vencimiento") ? (DateTime?)null : rd.GetDateTime(I("fecha_vencimiento")),
                    activo = !N("activo") && rd.GetBoolean(I("activo")),
                    folio_interno = rd.IsDBNull(rd.GetOrdinal("folio_interno"))
                        ? null : rd.GetString(rd.GetOrdinal("folio_interno")),
                    nombre_solicitante = rd.GetString(rd.GetOrdinal("nombre_solicitante")),
                    Edad = rd.IsDBNull(rd.GetOrdinal("edad"))
                        ? (int?)null : rd.GetInt32(rd.GetOrdinal("edad")),
                    Comunidad = rd.IsDBNull(rd.GetOrdinal("comunidad"))
                        ? null : rd.GetString(rd.GetOrdinal("comunidad")),
                    Municipio = rd.IsDBNull(rd.GetOrdinal("municipio"))
                        ? null : rd.GetString(rd.GetOrdinal("municipio")),
                });
            }

            return lista;
        }



        // ==================== vusuario ====================

        public async Task<List<VUsuarioRh>> BuscarVUsuarioPorNombreAsync(string q)
        {
            var list = new List<VUsuarioRh>();
            if (string.IsNullOrWhiteSpace(q)) return list;

            // Búsqueda tolerante a acentos y mayúsculas. Puedes ajustar el collation según tu MySQL.
            const string sql = @"
        SELECT
          cuenta, IDUsuario, Nombre,
          IDcalle, Calle, NumExt, Numint,
          IDColonia, NombreAsentamiento, CP,
          Comunidad, Municipio, Estado,
          Telefono, Telefono2
        FROM vusuario_huejutla_compat
        WHERE Nombre COLLATE utf8mb4_0900_ai_ci LIKE CONCAT('%', @q, '%')
        ORDER BY Nombre
        LIMIT 20;";

            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();
            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@q", q.Trim());

            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                VUsuarioRh u = new()
                {
                    cuenta = rd.GetInt32("cuenta"),
                    IDUsuario = rd.IsDBNull(rd.GetOrdinal("IDUsuario")) ? null : rd.GetInt32("IDUsuario"),
                    Nombre = rd.IsDBNull(rd.GetOrdinal("Nombre")) ? null : rd.GetString("Nombre"),

                    IDcalle = rd.IsDBNull(rd.GetOrdinal("IDcalle")) ? null : rd.GetInt32("IDcalle"),
                    Calle = rd.IsDBNull(rd.GetOrdinal("Calle")) ? null : rd.GetString("Calle"),
                    NumExt = rd.IsDBNull(rd.GetOrdinal("NumExt")) ? null : rd.GetString("NumExt"),
                    Numint = rd.IsDBNull(rd.GetOrdinal("Numint")) ? null : rd.GetString("Numint"),

                    IDColonia = rd.IsDBNull(rd.GetOrdinal("IDColonia")) ? null : rd.GetInt32("IDColonia"),
                    NombreAsentamiento = rd.IsDBNull(rd.GetOrdinal("NombreAsentamiento")) ? null : rd.GetString("NombreAsentamiento"),
                    CP = rd.IsDBNull(rd.GetOrdinal("CP")) ? null : rd.GetString("CP"),

                    Comunidad = rd.IsDBNull(rd.GetOrdinal("Comunidad")) ? null : rd.GetString("Comunidad"),
                    Municipio = rd.IsDBNull(rd.GetOrdinal("Municipio")) ? null : rd.GetString("Municipio"),
                    Estado = rd.IsDBNull(rd.GetOrdinal("Estado")) ? null : rd.GetString("Estado"),

                    Telefono = rd.IsDBNull(rd.GetOrdinal("Telefono")) ? null : rd.GetString("Telefono"),
                    Telefono2 = rd.IsDBNull(rd.GetOrdinal("Telefono2")) ? null : rd.GetString("Telefono2"),
                };
                list.Add(u);
            }
            return list;
        }


        public async Task<VUsuarioRh?> ObtenerVUsuarioPorCuentaAsync(int cuenta)
        {
            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();

            // Traemos TODAS las columnas que necesitamos para el prefill
            const string sql = @"
            SELECT
              cuenta, IDUsuario, Nombre,
              IDcalle, Calle, NumExt, Numint,
              IDColonia, NombreAsentamiento, CP,
              Comunidad, Municipio, Estado,
              Telefono, Telefono2
            FROM vusuario_huejutla_compat
            WHERE cuenta=@c
            LIMIT 1;";

            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@c", cuenta);

            using var rd = await cmd.ExecuteReaderAsync();
            if (await rd.ReadAsync())
            {
                return new VUsuarioRh
                {
                    cuenta = rd.GetInt32("cuenta"),
                    IDUsuario = rd.IsDBNull(rd.GetOrdinal("IDUsuario")) ? null : rd.GetInt32("IDUsuario"),
                    Nombre = rd.IsDBNull(rd.GetOrdinal("Nombre")) ? null : rd.GetString("Nombre"),

                    IDcalle = rd.IsDBNull(rd.GetOrdinal("IDcalle")) ? null : rd.GetInt32("IDcalle"),
                    Calle = rd.IsDBNull(rd.GetOrdinal("Calle")) ? null : rd.GetString("Calle"),
                    NumExt = rd.IsDBNull(rd.GetOrdinal("NumExt")) ? null : rd.GetString("NumExt"),
                    Numint = rd.IsDBNull(rd.GetOrdinal("Numint")) ? null : rd.GetString("Numint"),

                    IDColonia = rd.IsDBNull(rd.GetOrdinal("IDColonia")) ? null : rd.GetInt32("IDColonia"),
                    NombreAsentamiento = rd.IsDBNull(rd.GetOrdinal("NombreAsentamiento")) ? null : rd.GetString("NombreAsentamiento"),
                    CP = rd.IsDBNull(rd.GetOrdinal("CP")) ? null : rd.GetString("CP"),

                    Comunidad = rd.IsDBNull(rd.GetOrdinal("Comunidad")) ? null : rd.GetString("Comunidad"),
                    Municipio = rd.IsDBNull(rd.GetOrdinal("Municipio")) ? null : rd.GetString("Municipio"),
                    Estado = rd.IsDBNull(rd.GetOrdinal("Estado")) ? null : rd.GetString("Estado"),

                    Telefono = rd.IsDBNull(rd.GetOrdinal("Telefono")) ? null : rd.GetString("Telefono"),
                    Telefono2 = rd.IsDBNull(rd.GetOrdinal("Telefono2")) ? null : rd.GetString("Telefono2"),
                };
            }
            return null;
        }




        public async Task<SocioEstudioCreateVM?> ObtenerDetalleCompletoAsync(long id)
        {
            // 1) Trae el encabezado del estudio
            const string sql = @"SELECT * FROM socio_estudio WHERE id_estudio=@id LIMIT 1;";

            Socioeconomico? est = null;
            using (var cn = new MySqlConnection(_cs))
            {
                await cn.OpenAsync();
                using var cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@id", id);

                using var rd = await cmd.ExecuteReaderAsync();
                if (await rd.ReadAsync())
                {
                    // Mapea con null-safety
                    int I(string n) => rd.GetOrdinal(n);
                    bool N(string n) => rd.IsDBNull(I(n));

                    est = new Socioeconomico
                    {
                        id_estudio = rd.GetInt64(I("id_estudio")),
                        cuenta = rd.GetInt32(I("cuenta")),
                        idusuario_padron = N("idusuario_padron") ? (int?)null : rd.GetInt32(I("idusuario_padron")),
                        fecha_levantamiento = rd.GetDateTime(I("fecha_levantamiento")),
                        folio_interno = N("folio_interno") ? null : rd.GetString(I("folio_interno")),

                        nombre_solicitante = rd.GetString(I("nombre_solicitante")),
                        ApPaterno = N("ap_paterno") ? null : rd.GetString(I("ap_paterno")),
                        ApMaterno = N("ap_materno") ? null : rd.GetString(I("ap_materno")),
                        FechaNacimiento = N("fecha_nacimiento") ? (DateTime?)null : rd.GetDateTime(I("fecha_nacimiento")),
                        Edad = N("edad") ? (int?)null : rd.GetInt32(I("edad")),

                        Telefono = N("telefono") ? null : rd.GetString(I("telefono")),
                        Celular = N("celular") ? null : rd.GetString(I("celular")),

                        Calle = N("calle") ? null : rd.GetString(I("calle")),
                        NumExt = N("num_ext") ? null : rd.GetString(I("num_ext")),
                        NumInt = N("num_int") ? null : rd.GetString(I("num_int")),
                        Colonia = N("colonia") ? null : rd.GetString(I("colonia")),
                        CP = N("cp") ? null : rd.GetString(I("cp")),
                        Comunidad = N("comunidad") ? null : rd.GetString(I("comunidad")),
                        Municipio = N("municipio") ? null : rd.GetString(I("municipio")),
                        Estado = N("estado") ? null : rd.GetString(I("estado")),

                        EstadoCivil = N("estado_civil") ? null : rd.GetString(I("estado_civil")),
                        Discapacidad = N("discapacidad") ? "Ninguna" : rd.GetString(I("discapacidad")),
                        CabezaFamilia = N("cabeza_familia") ? "No" : rd.GetString(I("cabeza_familia")),
                        TenenciaVivienda = N("tenencia_vivienda") ? null : rd.GetString(I("tenencia_vivienda")),
                        IngresoMensual = N("ingreso_mensual") ? (decimal?)null : rd.GetDecimal(I("ingreso_mensual")),

                        Observaciones = N("observaciones") ? null : rd.GetString(I("observaciones")),
                        fecha_vencimiento = rd.GetDateTime(I("fecha_vencimiento")),
                        activo = !rd.IsDBNull(I("activo")) && rd.GetBoolean(I("activo"))

                    };
                }
            }

            if (est == null) return null;

            // 2) Trae las secciones con tus métodos ya implementados
            var vm = new SocioEstudioCreateVM
            {
                Estudio = est,
                Vivienda = await ObtenerViviendaAsync(id) ?? new SocioVivienda(),
                Gastos = await ObtenerGastosAsync(id) ?? new SocioGastos(),
                Salud = await ObtenerSaludAsync(id) ?? new SocioSalud(),
                Integrantes = await ObtenerIntegrantesAsync(id) ?? new List<SocioIntegrante>(),
                SaludFamilia = await ObtenerSaludFamiliarAsync(id) ?? new List<SocioSaludFamiliar>(),
                Apoyos = await ObtenerApoyosAsync(id) ?? new SocioApoyos(),
                Verificacion = await ObtenerVerificacionAsync(id) ?? new SocioVerificacion()   // 👈 NUEVO

            };

            return vm;
        }






        // =====================================================================================
        // PUBLIC: CrearCompletoAsync (delgado)  ---> abre conexión, inicia tx, llama helpers.
        // =====================================================================================
        public async Task<long> CrearCompletoAsync(SocioEstudioCreateVM data)
        {
            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();
            using var tx = await cn.BeginTransactionAsync();

            try
            {
                NormalizarEnums(data.Estudio); // evita choques con ENUM en MySQL


                // 1) Estudio (encabezado)
                long id = await InsertarEstudioAsync(cn, (MySqlTransaction)tx, data.Estudio);

                // 2) Vivienda
                await InsertarViviendaAsync(cn, (MySqlTransaction)tx, id, data.Vivienda ?? new SocioVivienda());

                // 3) Gastos
                await InsertarGastosAsync(cn, (MySqlTransaction)tx, id, data.Gastos ?? new SocioGastos());

                // 4) Salud
                await InsertarSaludAsync(cn, (MySqlTransaction)tx, id, data.Salud ?? new SocioSalud());

                // 5) Integrantes
                await InsertarIntegrantesAsync(cn, (MySqlTransaction)tx, id, data.Integrantes ?? new List<SocioIntegrante>());

                // 6) Salud Familiar
                await InsertarSaludFamiliarAsync(cn, (MySqlTransaction)tx, id, data.SaludFamilia ?? new List<SocioSaludFamiliar>());

                await InsertarApoyosAsync(cn, (MySqlTransaction)tx, id, data.Apoyos ?? new SocioApoyos());

                // 7) Verificación
                await InsertarVerificacionAsync(cn, (MySqlTransaction)tx, id, data.Verificacion ?? new SocioVerificacion());



                await tx.CommitAsync();
                return id;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        // =====================================================================================
        // PRIVATE HELPERS
        // =====================================================================================

        private static object DbNullIfEmpty(string? s) => string.IsNullOrWhiteSpace(s) ? DBNull.Value : s;

        private static object DbNullIfNull<T>(T? v) where T : struct =>v.HasValue ? v.Value : (object)DBNull.Value;


        private static void NormalizarEnums(Socioeconomico e)
        {
            // Cabeza de familia → ENUM('Sí','No') en BD
            if (string.IsNullOrWhiteSpace(e.CabezaFamilia)) e.CabezaFamilia = "No";
            e.CabezaFamilia = (e.CabezaFamilia.Equals("Sí", StringComparison.OrdinalIgnoreCase) ||
                               e.CabezaFamilia.Equals("Si", StringComparison.OrdinalIgnoreCase))
                               ? "Sí" : "No";

            // Si en tu BD tienes ENUM fijos para estado_civil/tenencia, puedes mapear aquí:
            // e.EstadoCivil = MapEstadoCivil(e.EstadoCivil);
            // e.TenenciaVivienda = MapTenencia(e.TenenciaVivienda);
            // e.Discapacidad = MapDiscapacidad(e.Discapacidad);
        }

        private async Task<long> InsertarEstudioAsync(MySqlConnection cn, MySqlTransaction tx, Socioeconomico e)
        {
            // NOTA:
            // - No incluimos fecha_levantamiento ni folio_interno: DEFAULT + trigger.
            // - Si nombre_solicitante va NULL/vacío, el trigger lo toma de vusuario o pone '(SIN NOMBRE)'.
            // - Snapshot (calle, colonia, etc.): si van NULL, el trigger los completa desde vusuario.
            // - idusuario_padron: si no viene, NULL → trigger lo resuelve con vusuario.

            // 1) Calcular vencimiento/activo
            var fechaLev = (e.fecha_levantamiento == default) ? DateTime.Now : e.fecha_levantamiento;
            var fechaVenc = (e.fecha_vencimiento ?? fechaLev.Date.AddYears(1));
            var activo = DateTime.Today < fechaVenc.Date;



            const string sql = @"
INSERT INTO socio_estudio
(
  cuenta,
  idusuario_padron,
  nombre_solicitante, ap_paterno, ap_materno, fecha_nacimiento, edad,
  telefono, celular,
  calle, num_ext, num_int, colonia, cp, comunidad, municipio, estado,
  estado_civil, discapacidad, cabeza_familia, tenencia_vivienda, ingreso_mensual, observaciones, fecha_vencimiento, activo
)
VALUES
(
  @cuenta,
  @idusuario_padron,
  @nombre_solicitante, @ap_paterno, @ap_materno, @fecha_nacimiento, @edad,
  @telefono, @celular,
  @calle, @num_ext, @num_int, @colonia, @cp, @comunidad, @municipio, @estado,
  @estado_civil, @discapacidad, @cabeza_familia, @tenencia_vivienda, @ingreso_mensual, @observaciones, @fecha_vencimiento, @activo
);
SELECT LAST_INSERT_ID();";


            using var cmd = new MySqlCommand(sql, cn, tx);
      

            // FK (obligatorio)
            cmd.Parameters.AddWithValue("@cuenta", e.cuenta);

            // Relación opcional al padrón (trigger puede completarla)
            cmd.Parameters.AddWithValue("@idusuario_padron", e.idusuario_padron == 0 ? DBNull.Value : e.idusuario_padron);
            cmd.Parameters.AddWithValue("@fecha_levantamiento", fechaLev);
            cmd.Parameters.AddWithValue("@folio_interno", DbNullIfEmpty(e.folio_interno));
            // Campos autorrellenables
            cmd.Parameters.AddWithValue("@nombre_solicitante", DbNullIfEmpty(e.nombre_solicitante));
            cmd.Parameters.AddWithValue("@ap_paterno", DbNullIfEmpty(e.ApPaterno));
            cmd.Parameters.AddWithValue("@ap_materno", DbNullIfEmpty(e.ApMaterno));
            cmd.Parameters.AddWithValue("@fecha_nacimiento", DbNullIfNull(e.FechaNacimiento));
            cmd.Parameters.AddWithValue("@edad", DbNullIfNull(e.Edad));

            cmd.Parameters.AddWithValue("@telefono", DbNullIfEmpty(e.Telefono));
            cmd.Parameters.AddWithValue("@celular", DbNullIfEmpty(e.Celular));

            cmd.Parameters.AddWithValue("@calle", DbNullIfEmpty(e.Calle));
            cmd.Parameters.AddWithValue("@num_ext", DbNullIfEmpty(e.NumExt));
            cmd.Parameters.AddWithValue("@num_int", DbNullIfEmpty(e.NumInt));
            cmd.Parameters.AddWithValue("@colonia", DbNullIfEmpty(e.Colonia));
            cmd.Parameters.AddWithValue("@cp", DbNullIfEmpty(e.CP));
            cmd.Parameters.AddWithValue("@comunidad", DbNullIfEmpty(e.Comunidad));
            cmd.Parameters.AddWithValue("@municipio", DbNullIfEmpty(e.Municipio));
            cmd.Parameters.AddWithValue("@estado", DbNullIfEmpty(e.Estado));

            // ENUMs: si llegan vacíos, manda NULL (excepto discapacidad → “Ninguna” por tu modelo)
            cmd.Parameters.AddWithValue("@estado_civil", DbNullIfEmpty(e.EstadoCivil));
            cmd.Parameters.AddWithValue("@discapacidad", string.IsNullOrWhiteSpace(e.Discapacidad) ? "Ninguna" : e.Discapacidad);
            cmd.Parameters.AddWithValue("@cabeza_familia", e.CabezaFamilia); // ya normalizado a 'Sí'/'No'
            cmd.Parameters.AddWithValue("@tenencia_vivienda", DbNullIfEmpty(e.TenenciaVivienda));
            cmd.Parameters.AddWithValue("@ingreso_mensual", e.IngresoMensual.HasValue ? e.IngresoMensual.Value : (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@observaciones", DbNullIfEmpty(e.Observaciones));

            // 👇 Estos dos son los que faltaban en tu error
            cmd.Parameters.AddWithValue("@fecha_vencimiento", fechaVenc);
            cmd.Parameters.AddWithValue("@activo", activo);

            var obj = await cmd.ExecuteScalarAsync();
            e.id_estudio = Convert.ToInt64(obj);
            return e.id_estudio;
        }








        private async Task InsertarViviendaAsync(MySqlConnection cn, MySqlTransaction tx, long id, SocioVivienda v)
        {
            const string sql = @"
INSERT INTO socio_vivienda
(id_estudio, plantas, no_recamaras, no_banos, tiene_sala, tiene_comedor, tiene_cocina, tiene_patio, tiene_cochera,
 piso, techo, automovil, condicion_vivienda, especificacion_espacio,
 srv_energia_electrica, srv_drenaje, srv_agua_potable, srv_instalacion_gas, srv_telefono_fijo, srv_telefono_celular, srv_internet,
 eq_television, eq_microondas, eq_radio_stereo, eq_computadora, eq_videojuegos, eq_refrigerador, eq_lavadora, eq_sala, eq_comedor,
 tipo_vivienda)
VALUES
(@id,@plantas,@no_recamaras,@no_banos,@tiene_sala,@tiene_comedor,@tiene_cocina,@tiene_patio,@tiene_cochera,
 @piso,@techo,@automovil,@condicion_vivienda,@especificacion_espacio,
 @srv_energia_electrica,@srv_drenaje,@srv_agua_potable,@srv_instalacion_gas,@srv_telefono_fijo,@srv_telefono_celular,@srv_internet,
 @eq_television,@eq_microondas,@eq_radio_stereo,@eq_computadora,@eq_videojuegos,@eq_refrigerador,@eq_lavadora,@eq_sala,@eq_comedor,
 @tipo_vivienda);";

            using var cmd = new MySqlCommand(sql, cn, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@plantas", (object?)v.plantas ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@no_recamaras", (object?)v.no_recamaras ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@no_banos", (object?)v.no_banos ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@tiene_sala", v.tiene_sala);
            cmd.Parameters.AddWithValue("@tiene_comedor", v.tiene_comedor);
            cmd.Parameters.AddWithValue("@tiene_cocina", v.tiene_cocina);
            cmd.Parameters.AddWithValue("@tiene_patio", v.tiene_patio);
            cmd.Parameters.AddWithValue("@tiene_cochera", v.tiene_cochera);
            cmd.Parameters.AddWithValue("@piso", (object?)v.piso ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@techo", (object?)v.techo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@automovil", (object?)v.automovil ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@condicion_vivienda", (object?)v.condicion_vivienda ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@especificacion_espacio", (object?)v.especificacion_espacio ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@srv_energia_electrica", v.srv_energia_electrica);
            cmd.Parameters.AddWithValue("@srv_drenaje", v.srv_drenaje);
            cmd.Parameters.AddWithValue("@srv_agua_potable", v.srv_agua_potable);
            cmd.Parameters.AddWithValue("@srv_instalacion_gas", v.srv_instalacion_gas);
            cmd.Parameters.AddWithValue("@srv_telefono_fijo", v.srv_telefono_fijo);
            cmd.Parameters.AddWithValue("@srv_telefono_celular", v.srv_telefono_celular);
            cmd.Parameters.AddWithValue("@srv_internet", v.srv_internet);
            cmd.Parameters.AddWithValue("@eq_television", v.eq_television);
            cmd.Parameters.AddWithValue("@eq_microondas", v.eq_microondas);
            cmd.Parameters.AddWithValue("@eq_radio_stereo", v.eq_radio_stereo);
            cmd.Parameters.AddWithValue("@eq_computadora", v.eq_computadora);
            cmd.Parameters.AddWithValue("@eq_videojuegos", v.eq_videojuegos);
            cmd.Parameters.AddWithValue("@eq_refrigerador", v.eq_refrigerador);
            cmd.Parameters.AddWithValue("@eq_lavadora", v.eq_lavadora);
            cmd.Parameters.AddWithValue("@eq_sala", v.eq_sala);
            cmd.Parameters.AddWithValue("@eq_comedor", v.eq_comedor);

            // Nuevo campo agregado
            cmd.Parameters.AddWithValue("@tipo_vivienda", (object?)v.tipo_vivienda ?? "Casa");

            await cmd.ExecuteNonQueryAsync();
        }




        private async Task InsertarGastosAsync(MySqlConnection cn, MySqlTransaction tx, long id, SocioGastos g)
        {
            const string sql = @"
INSERT INTO socio_gastos
(id_estudio, alimentacion, transporte, combustible, gas, plan_celular, educacion, renta, luz, ropa_calzado, diversiones,
 servicios_tv, agua, internet, ahorros_tandas, otros_descripcion, otros_monto)
VALUES
(@id,@alimentacion,@transporte,@combustible,@gas,@plan_celular,@educacion,@renta,@luz,@ropa_calzado,@diversiones,
 @servicios_tv,@agua,@internet,@ahorros_tandas,@otros_descripcion,@otros_monto);";

            using var cmd = new MySqlCommand(sql, cn, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@alimentacion", g.alimentacion);
            cmd.Parameters.AddWithValue("@transporte", g.transporte);
            cmd.Parameters.AddWithValue("@combustible", g.combustible);
            cmd.Parameters.AddWithValue("@gas", g.gas);
            cmd.Parameters.AddWithValue("@plan_celular", g.plan_celular);
            cmd.Parameters.AddWithValue("@educacion", g.educacion);
            cmd.Parameters.AddWithValue("@renta", g.renta);
            cmd.Parameters.AddWithValue("@luz", g.luz);
            cmd.Parameters.AddWithValue("@ropa_calzado", g.ropa_calzado);
            cmd.Parameters.AddWithValue("@diversiones", g.diversiones);
            cmd.Parameters.AddWithValue("@servicios_tv", g.servicios_tv);
            cmd.Parameters.AddWithValue("@agua", g.agua);
            cmd.Parameters.AddWithValue("@internet", g.internet);
            cmd.Parameters.AddWithValue("@ahorros_tandas", g.ahorros_tandas);
            cmd.Parameters.AddWithValue("@otros_descripcion", (object?)g.otros_descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@otros_monto", g.otros_monto);
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task InsertarSaludAsync(MySqlConnection cn, MySqlTransaction tx, long id, SocioSalud s)
        {
            const string sql = @"
INSERT INTO socio_salud
(id_estudio, srv_imss, srv_issste, srv_seguro_bienestar, srv_particular,
 enf_cancer, enf_presion_baja, enf_cardiopata, enf_hipertension, enf_cardiacos, enf_alzheimer, enf_epilepsia, enf_renales, enf_diabetes, enf_otros_texto)
VALUES
(@id,@imss,@issste,@bienestar,@particular,
 @cancer,@pbaja,@cardiopata,@hipertension,@cardiacos,@alz,@epilepsia,@renales,@diabetes,@otros);";

            using var cmd = new MySqlCommand(sql, cn, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@imss", s.srv_imss);
            cmd.Parameters.AddWithValue("@issste", s.srv_issste);
            cmd.Parameters.AddWithValue("@bienestar", s.srv_seguro_bienestar);
            cmd.Parameters.AddWithValue("@particular", s.srv_particular);
            cmd.Parameters.AddWithValue("@cancer", s.enf_cancer);
            cmd.Parameters.AddWithValue("@pbaja", s.enf_presion_baja);
            cmd.Parameters.AddWithValue("@cardiopata", s.enf_cardiopata);
            cmd.Parameters.AddWithValue("@hipertension", s.enf_hipertension);
            cmd.Parameters.AddWithValue("@cardiacos", s.enf_cardiacos);
            cmd.Parameters.AddWithValue("@alz", s.enf_alzheimer);
            cmd.Parameters.AddWithValue("@epilepsia", s.enf_epilepsia);
            cmd.Parameters.AddWithValue("@renales", s.enf_renales);
            cmd.Parameters.AddWithValue("@diabetes", s.enf_diabetes);
            cmd.Parameters.AddWithValue("@otros", (object?)s.enf_otros_texto ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task InsertarIntegrantesAsync(MySqlConnection cn, MySqlTransaction tx, long id, List<SocioIntegrante> lista)
        {
            if (lista == null || lista.Count == 0) return;

            const string sql = @"
INSERT INTO socio_integrante (id_estudio, nombre, edad, parentesco, escolaridad, ocupacion, ingreso_mensual)
VALUES (@id,@nombre,@edad,@parentesco,@escolaridad,@ocupacion,@ingreso);";

            foreach (var i in lista)
            {
                if (string.IsNullOrWhiteSpace(i.nombre)) continue;
                using var cmd = new MySqlCommand(sql, cn, tx);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nombre", i.nombre);
                cmd.Parameters.AddWithValue("@edad", (object?)i.edad ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@parentesco", (object?)i.parentesco ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@escolaridad", (object?)i.escolaridad ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ocupacion", (object?)i.ocupacion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ingreso", i.ingreso_mensual);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private async Task InsertarSaludFamiliarAsync(MySqlConnection cn, MySqlTransaction tx, long id, List<SocioSaludFamiliar> lista)
        {
            if (lista == null || lista.Count == 0) return;

            const string sql = @"
INSERT INTO socio_salud_familiar (id_estudio, nombre_completo, enfermedad, parentesco)
VALUES (@id,@nombre,@enfer,@parentesco);";

            foreach (var f in lista)
            {
                if (string.IsNullOrWhiteSpace(f.nombre_completo) || string.IsNullOrWhiteSpace(f.enfermedad)) continue;
                using var cmd = new MySqlCommand(sql, cn, tx);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nombre", f.nombre_completo);
                cmd.Parameters.AddWithValue("@enfer", f.enfermedad);
                cmd.Parameters.AddWithValue("@parentesco", (object?)f.parentesco ?? DBNull.Value);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private static string SiNo(string? s) =>
        (s ?? "No").Equals("Sí", StringComparison.OrdinalIgnoreCase) || s.Equals("Si", StringComparison.OrdinalIgnoreCase) ? "Sí" : "No";

        private async Task InsertarApoyosAsync(MySqlConnection cn, MySqlTransaction tx, long id, SocioApoyos a)
        {
            const string sql = @"
INSERT INTO socio_apoyos
(id_estudio, recibio_apoyo, tipo_apoyo, monto_apoyo, otro_familiar_apoyo, familiar_que_recibe, otro_familiar, diagnostico)
VALUES
(@id, @recibio, @tipo, @monto, @otro, @familiar, @otroFam, @diag);";

            using var cmd = new MySqlCommand(sql, cn, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@recibio", SiNo(a.recibio_apoyo));
            cmd.Parameters.AddWithValue("@tipo", (object?)a.tipo_apoyo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@monto", a.monto_apoyo.HasValue ? a.monto_apoyo.Value : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@otro", SiNo(a.otro_familiar_apoyo));
            cmd.Parameters.AddWithValue("@familiar", (object?)a.familiar_que_recibe ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@otroFam", (object?)a.otro_familiar ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@diag", (object?)a.diagnostico ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync();
        }


        private async Task InsertarVerificacionAsync(MySqlConnection cn, MySqlTransaction tx, long id, SocioVerificacion v)
        {
            const string sql = @"
    INSERT INTO socio_verificacion (id_estudio, metodo, observaciones)
    VALUES (@id, @metodo, @obs);";

            using var cmd = new MySqlCommand(sql, cn, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@metodo",
                string.IsNullOrWhiteSpace(v.Metodo) ? "OFICINA" : v.Metodo);
            cmd.Parameters.AddWithValue("@obs",
                string.IsNullOrWhiteSpace(v.Observaciones) ? (object)DBNull.Value : v.Observaciones);

            await cmd.ExecuteNonQueryAsync();
        }



        public async Task<int> EliminarAsync(long id)
        {
            using var cn = new MySqlConnector.MySqlConnection(_cs);
            await cn.OpenAsync();
            using var tx = await cn.BeginTransactionAsync();

            try
            {
                // Elimina primero tablas hijas
                var delHijosSql = new[]
                {
            "DELETE FROM socio_salud_familiar WHERE id_estudio=@id;",
            "DELETE FROM socio_integrante WHERE id_estudio=@id;",
            "DELETE FROM socio_salud WHERE id_estudio=@id;",
            "DELETE FROM socio_gastos WHERE id_estudio=@id;",
            "DELETE FROM socio_vivienda WHERE id_estudio=@id;",
            "DELETE FROM socio_apoyos WHERE id_estudio=@id;" // 👈 NUEVO
        };

                foreach (var s in delHijosSql)
                {
                    using var cmdH = new MySqlConnector.MySqlCommand(s, cn, (MySqlConnector.MySqlTransaction)tx);
                    cmdH.Parameters.AddWithValue("@id", id);
                    await cmdH.ExecuteNonQueryAsync();
                }

                // Finalmente el padre
                const string delPadre = "DELETE FROM socio_estudio WHERE id_estudio=@id;";
                using var cmdP = new MySqlConnector.MySqlCommand(delPadre, cn, (MySqlConnector.MySqlTransaction)tx);
                cmdP.Parameters.AddWithValue("@id", id);
                int rows = await cmdP.ExecuteNonQueryAsync();

                await tx.CommitAsync();
                return rows; // 1 si eliminó, 0 si no existía
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }


        public async Task<int> EditarCompletoAsync(long id, SocioEstudioCreateVM data)
        {
            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();
            using var tx = await cn.BeginTransactionAsync();

            try
            {
                var e = data.Estudio ?? throw new ArgumentNullException(nameof(data.Estudio));
                NormalizarEnums(e);

                // ===================== 2.1) UPDATE socio_estudio (padre)
                const string updPadre = @"
UPDATE socio_estudio
SET
  cuenta               = @cuenta,
  idusuario_padron     = @idusuario_padron,
  nombre_solicitante   = @nombre_solicitante,
  ap_paterno           = @ap_paterno,
  ap_materno           = @ap_materno,
  fecha_nacimiento     = @fecha_nacimiento,
  edad                 = @edad,
  telefono             = @telefono,
  celular              = @celular,
  calle                = @calle,
  num_ext              = @num_ext,
  num_int              = @num_int,
  colonia              = @colonia,
  cp                   = @cp,
  comunidad            = @comunidad,
  municipio            = @municipio,
  estado               = @estado,
  estado_civil         = @estado_civil,
  discapacidad         = @discapacidad,
  cabeza_familia       = @cabeza_familia,
  tenencia_vivienda    = @tenencia_vivienda,
  ingreso_mensual      = @ingreso_mensual,
  observaciones        = @observaciones
WHERE id_estudio = @id;";


                using (var cmd = new MySqlCommand(updPadre, cn, (MySqlTransaction)tx))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@cuenta", e.cuenta);
                    cmd.Parameters.AddWithValue("@idusuario_padron", e.idusuario_padron == 0 ? DBNull.Value : (object)e.idusuario_padron);

                    cmd.Parameters.AddWithValue("@nombre_solicitante", DbNullIfEmpty(e.nombre_solicitante));
                    cmd.Parameters.AddWithValue("@ap_paterno", DbNullIfEmpty(e.ApPaterno));
                    cmd.Parameters.AddWithValue("@ap_materno", DbNullIfEmpty(e.ApMaterno));

                    cmd.Parameters.AddWithValue("@fecha_nacimiento", DbNullIfNull(e.FechaNacimiento));
                    cmd.Parameters.AddWithValue("@edad", DbNullIfNull(e.Edad));

                    cmd.Parameters.AddWithValue("@telefono", DbNullIfEmpty(e.Telefono));
                    cmd.Parameters.AddWithValue("@celular", DbNullIfEmpty(e.Celular));

                    cmd.Parameters.AddWithValue("@calle", DbNullIfEmpty(e.Calle));
                    cmd.Parameters.AddWithValue("@num_ext", DbNullIfEmpty(e.NumExt));
                    cmd.Parameters.AddWithValue("@num_int", DbNullIfEmpty(e.NumInt));
                    cmd.Parameters.AddWithValue("@colonia", DbNullIfEmpty(e.Colonia));
                    cmd.Parameters.AddWithValue("@cp", DbNullIfEmpty(e.CP));
                    cmd.Parameters.AddWithValue("@comunidad", DbNullIfEmpty(e.Comunidad));
                    cmd.Parameters.AddWithValue("@municipio", DbNullIfEmpty(e.Municipio));
                    cmd.Parameters.AddWithValue("@estado", DbNullIfEmpty(e.Estado));

                    cmd.Parameters.AddWithValue("@estado_civil", DbNullIfEmpty(e.EstadoCivil));
                    cmd.Parameters.AddWithValue("@discapacidad", string.IsNullOrWhiteSpace(e.Discapacidad) ? "Ninguna" : e.Discapacidad);
                    cmd.Parameters.AddWithValue("@cabeza_familia", e.CabezaFamilia);
                    cmd.Parameters.AddWithValue("@tenencia_vivienda", DbNullIfEmpty(e.TenenciaVivienda));
                    cmd.Parameters.AddWithValue("@ingreso_mensual", e.IngresoMensual.HasValue ? e.IngresoMensual.Value : (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@observaciones", DbNullIfEmpty(e.Observaciones));


                    await cmd.ExecuteNonQueryAsync();
                }

                // ===================== 2.2) UPSERT 1:1
                await UpsertViviendaAsync(cn, (MySqlTransaction)tx, id, data.Vivienda ?? new SocioVivienda());
                await UpsertGastosAsync(cn, (MySqlTransaction)tx, id, data.Gastos ?? new SocioGastos());
                await UpsertSaludAsync(cn, (MySqlTransaction)tx, id, data.Salud ?? new SocioSalud());
                await UpsertApoyosAsync(cn, (MySqlTransaction)tx, id, data.Apoyos ?? new SocioApoyos());
                await UpsertVerificacionAsync(cn, (MySqlTransaction)tx, id, data.Verificacion ?? new SocioVerificacion());



                // ===================== 2.3) REEMPLAZO 1:N
                await ReplaceIntegrantesAsync(cn, (MySqlTransaction)tx, id, data.Integrantes ?? new List<SocioIntegrante>());
                await ReplaceSaludFamiliarAsync(cn, (MySqlTransaction)tx, id, data.SaludFamilia ?? new List<SocioSaludFamiliar>());

                await tx.CommitAsync();
                return 1;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        // -------- UPSERT 1:1 --------

        private static string V(object? v) => v is null ? "NULL" : "VALUES(" + ")"; // (dummy, no se usa)

        private async Task UpsertViviendaAsync(MySqlConnection cn, MySqlTransaction tx, long id, SocioVivienda v)
        {
            const string sql = @"
INSERT INTO socio_vivienda
(id_estudio, plantas, no_recamaras, no_banos, tiene_sala, tiene_comedor, tiene_cocina, tiene_patio, tiene_cochera,
 piso, techo, automovil, condicion_vivienda, especificacion_espacio,
 srv_energia_electrica, srv_drenaje, srv_agua_potable, srv_instalacion_gas, srv_telefono_fijo, srv_telefono_celular, srv_internet,
 eq_television, eq_microondas, eq_radio_stereo, eq_computadora, eq_videojuegos, eq_refrigerador, eq_lavadora, eq_sala, eq_comedor,
 tipo_vivienda)
VALUES
(@id,@plantas,@no_recamaras,@no_banos,@tiene_sala,@tiene_comedor,@tiene_cocina,@tiene_patio,@tiene_cochera,
 @piso,@techo,@automovil,@condicion_vivienda,@especificacion_espacio,
 @srv_energia_electrica,@srv_drenaje,@srv_agua_potable,@srv_instalacion_gas,@srv_telefono_fijo,@srv_telefono_celular,@srv_internet,
 @eq_television,@eq_microondas,@eq_radio_stereo,@eq_computadora,@eq_videojuegos,@eq_refrigerador,@eq_lavadora,@eq_sala,@eq_comedor,
 @tipo_vivienda)
ON DUPLICATE KEY UPDATE
  plantas=VALUES(plantas),
  no_recamaras=VALUES(no_recamaras),
  no_banos=VALUES(no_banos),
  tiene_sala=VALUES(tiene_sala),
  tiene_comedor=VALUES(tiene_comedor),
  tiene_cocina=VALUES(tiene_cocina),
  tiene_patio=VALUES(tiene_patio),
  tiene_cochera=VALUES(tiene_cochera),
  piso=VALUES(piso),
  techo=VALUES(techo),
  automovil=VALUES(automovil),
  condicion_vivienda=VALUES(condicion_vivienda),
  especificacion_espacio=VALUES(especificacion_espacio),
  srv_energia_electrica=VALUES(srv_energia_electrica),
  srv_drenaje=VALUES(srv_drenaje),
  srv_agua_potable=VALUES(srv_agua_potable),
  srv_instalacion_gas=VALUES(srv_instalacion_gas),
  srv_telefono_fijo=VALUES(srv_telefono_fijo),
  srv_telefono_celular=VALUES(srv_telefono_celular),
  srv_internet=VALUES(srv_internet),
  eq_television=VALUES(eq_television),
  eq_microondas=VALUES(eq_microondas),
  eq_radio_stereo=VALUES(eq_radio_stereo),
  eq_computadora=VALUES(eq_computadora),
  eq_videojuegos=VALUES(eq_videojuegos),
  eq_refrigerador=VALUES(eq_refrigerador),
  eq_lavadora=VALUES(eq_lavadora),
  eq_sala=VALUES(eq_sala),
  eq_comedor=VALUES(eq_comedor),
  tipo_vivienda=VALUES(tipo_vivienda);";

            using var cmd = new MySqlCommand(sql, cn, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@plantas", (object?)v.plantas ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@no_recamaras", (object?)v.no_recamaras ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@no_banos", (object?)v.no_banos ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@tiene_sala", v.tiene_sala);
            cmd.Parameters.AddWithValue("@tiene_comedor", v.tiene_comedor);
            cmd.Parameters.AddWithValue("@tiene_cocina", v.tiene_cocina);
            cmd.Parameters.AddWithValue("@tiene_patio", v.tiene_patio);
            cmd.Parameters.AddWithValue("@tiene_cochera", v.tiene_cochera);
            cmd.Parameters.AddWithValue("@piso", (object?)v.piso ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@techo", (object?)v.techo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@automovil", (object?)v.automovil ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@condicion_vivienda", (object?)v.condicion_vivienda ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@especificacion_espacio", (object?)v.especificacion_espacio ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@srv_energia_electrica", v.srv_energia_electrica);
            cmd.Parameters.AddWithValue("@srv_drenaje", v.srv_drenaje);
            cmd.Parameters.AddWithValue("@srv_agua_potable", v.srv_agua_potable);
            cmd.Parameters.AddWithValue("@srv_instalacion_gas", v.srv_instalacion_gas);
            cmd.Parameters.AddWithValue("@srv_telefono_fijo", v.srv_telefono_fijo);
            cmd.Parameters.AddWithValue("@srv_telefono_celular", v.srv_telefono_celular);
            cmd.Parameters.AddWithValue("@srv_internet", v.srv_internet);
            cmd.Parameters.AddWithValue("@eq_television", v.eq_television);
            cmd.Parameters.AddWithValue("@eq_microondas", v.eq_microondas);
            cmd.Parameters.AddWithValue("@eq_radio_stereo", v.eq_radio_stereo);
            cmd.Parameters.AddWithValue("@eq_computadora", v.eq_computadora);
            cmd.Parameters.AddWithValue("@eq_videojuegos", v.eq_videojuegos);
            cmd.Parameters.AddWithValue("@eq_refrigerador", v.eq_refrigerador);
            cmd.Parameters.AddWithValue("@eq_lavadora", v.eq_lavadora);
            cmd.Parameters.AddWithValue("@eq_sala", v.eq_sala);
            cmd.Parameters.AddWithValue("@eq_comedor", v.eq_comedor);
            cmd.Parameters.AddWithValue("@tipo_vivienda", (object?)v.tipo_vivienda ?? "Casa");
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task UpsertGastosAsync(MySqlConnection cn, MySqlTransaction tx, long id, SocioGastos g)
        {
            const string sql = @"
INSERT INTO socio_gastos
(id_estudio, alimentacion, transporte, combustible, gas, plan_celular, educacion, renta, luz, ropa_calzado, diversiones,
 servicios_tv, agua, internet, ahorros_tandas, otros_descripcion, otros_monto)
VALUES
(@id,@alimentacion,@transporte,@combustible,@gas,@plan_celular,@educacion,@renta,@luz,@ropa_calzado,@diversiones,
 @servicios_tv,@agua,@internet,@ahorros_tandas,@otros_descripcion,@otros_monto)
ON DUPLICATE KEY UPDATE
  alimentacion=VALUES(alimentacion),
  transporte=VALUES(transporte),
  combustible=VALUES(combustible),
  gas=VALUES(gas),
  plan_celular=VALUES(plan_celular),
  educacion=VALUES(educacion),
  renta=VALUES(renta),
  luz=VALUES(luz),
  ropa_calzado=VALUES(ropa_calzado),
  diversiones=VALUES(diversiones),
  servicios_tv=VALUES(servicios_tv),
  agua=VALUES(agua),
  internet=VALUES(internet),
  ahorros_tandas=VALUES(ahorros_tandas),
  otros_descripcion=VALUES(otros_descripcion),
  otros_monto=VALUES(otros_monto);";

            using var cmd = new MySqlCommand(sql, cn, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@alimentacion", g.alimentacion);
            cmd.Parameters.AddWithValue("@transporte", g.transporte);
            cmd.Parameters.AddWithValue("@combustible", g.combustible);
            cmd.Parameters.AddWithValue("@gas", g.gas);
            cmd.Parameters.AddWithValue("@plan_celular", g.plan_celular);
            cmd.Parameters.AddWithValue("@educacion", g.educacion);
            cmd.Parameters.AddWithValue("@renta", g.renta);
            cmd.Parameters.AddWithValue("@luz", g.luz);
            cmd.Parameters.AddWithValue("@ropa_calzado", g.ropa_calzado);
            cmd.Parameters.AddWithValue("@diversiones", g.diversiones);
            cmd.Parameters.AddWithValue("@servicios_tv", g.servicios_tv);
            cmd.Parameters.AddWithValue("@agua", g.agua);
            cmd.Parameters.AddWithValue("@internet", g.internet);
            cmd.Parameters.AddWithValue("@ahorros_tandas", g.ahorros_tandas);
            cmd.Parameters.AddWithValue("@otros_descripcion", (object?)g.otros_descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@otros_monto", g.otros_monto);
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task UpsertSaludAsync(MySqlConnection cn, MySqlTransaction tx, long id, SocioSalud s)
        {
            const string sql = @"
INSERT INTO socio_salud
(id_estudio, srv_imss, srv_issste, srv_seguro_bienestar, srv_particular,
 enf_cancer, enf_presion_baja, enf_cardiopata, enf_hipertension, enf_cardiacos, enf_alzheimer, enf_epilepsia, enf_renales, enf_diabetes, enf_otros_texto)
VALUES
(@id,@imss,@issste,@bienestar,@particular,
 @cancer,@pbaja,@cardiopata,@hipertension,@cardiacos,@alz,@epilepsia,@renales,@diabetes,@otros)
ON DUPLICATE KEY UPDATE
  srv_imss=VALUES(srv_imss),
  srv_issste=VALUES(srv_issste),
  srv_seguro_bienestar=VALUES(srv_seguro_bienestar),
  srv_particular=VALUES(srv_particular),
  enf_cancer=VALUES(enf_cancer),
  enf_presion_baja=VALUES(enf_presion_baja),
  enf_cardiopata=VALUES(enf_cardiopata),
  enf_hipertension=VALUES(enf_hipertension),
  enf_cardiacos=VALUES(enf_cardiacos),
  enf_alzheimer=VALUES(enf_alzheimer),
  enf_epilepsia=VALUES(enf_epilepsia),
  enf_renales=VALUES(enf_renales),
  enf_diabetes=VALUES(enf_diabetes),
  enf_otros_texto=VALUES(enf_otros_texto);";

            using var cmd = new MySqlCommand(sql, cn, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@imss", s.srv_imss);
            cmd.Parameters.AddWithValue("@issste", s.srv_issste);
            cmd.Parameters.AddWithValue("@bienestar", s.srv_seguro_bienestar);
            cmd.Parameters.AddWithValue("@particular", s.srv_particular);
            cmd.Parameters.AddWithValue("@cancer", s.enf_cancer);
            cmd.Parameters.AddWithValue("@pbaja", s.enf_presion_baja);
            cmd.Parameters.AddWithValue("@cardiopata", s.enf_cardiopata);
            cmd.Parameters.AddWithValue("@hipertension", s.enf_hipertension);
            cmd.Parameters.AddWithValue("@cardiacos", s.enf_cardiacos);
            cmd.Parameters.AddWithValue("@alz", s.enf_alzheimer);
            cmd.Parameters.AddWithValue("@epilepsia", s.enf_epilepsia);
            cmd.Parameters.AddWithValue("@renales", s.enf_renales);
            cmd.Parameters.AddWithValue("@diabetes", s.enf_diabetes);
            cmd.Parameters.AddWithValue("@otros", (object?)s.enf_otros_texto ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task UpsertApoyosAsync(MySqlConnection cn, MySqlTransaction tx, long id, SocioApoyos a)
        {
            const string sql = @"
INSERT INTO socio_apoyos
(id_estudio, recibio_apoyo, tipo_apoyo, monto_apoyo, otro_familiar_apoyo, familiar_que_recibe, otro_familiar, diagnostico)
VALUES
(@id, @recibio, @tipo, @monto, @otro, @familiar, @otroFam, @diag)
ON DUPLICATE KEY UPDATE
  recibio_apoyo       = VALUES(recibio_apoyo),
  tipo_apoyo          = VALUES(tipo_apoyo),
  monto_apoyo         = VALUES(monto_apoyo),
  otro_familiar_apoyo = VALUES(otro_familiar_apoyo),
  familiar_que_recibe = VALUES(familiar_que_recibe),
  otro_familiar       = VALUES(otro_familiar),
  diagnostico         = VALUES(diagnostico);";

            using var cmd = new MySqlCommand(sql, cn, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@recibio", SiNo(a.recibio_apoyo));
            cmd.Parameters.AddWithValue("@tipo", (object?)a.tipo_apoyo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@monto", a.monto_apoyo.HasValue ? a.monto_apoyo.Value : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@otro", SiNo(a.otro_familiar_apoyo));
            cmd.Parameters.AddWithValue("@familiar", (object?)a.familiar_que_recibe ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@otroFam", (object?)a.otro_familiar ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@diag", (object?)a.diagnostico ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync();
        }


        private async Task UpsertVerificacionAsync(MySqlConnection cn, MySqlTransaction tx, long id, SocioVerificacion v)
        {
            const string sql = @"
    INSERT INTO socio_verificacion (id_estudio, metodo, observaciones)
    VALUES (@id, @metodo, @obs)
    ON DUPLICATE KEY UPDATE
        metodo = VALUES(metodo),
        observaciones = VALUES(observaciones);";

            using var cmd = new MySqlCommand(sql, cn, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@metodo",
                string.IsNullOrWhiteSpace(v.Metodo) ? "OFICINA" : v.Metodo);
            cmd.Parameters.AddWithValue("@obs",
                string.IsNullOrWhiteSpace(v.Observaciones) ? (object)DBNull.Value : v.Observaciones);

            await cmd.ExecuteNonQueryAsync();
        }




        // -------- REPLACE 1:N --------

        private async Task ReplaceIntegrantesAsync(MySqlConnection cn, MySqlTransaction tx, long id, List<SocioIntegrante> lista)
        {
            // Eliminamos todos los existentes
            using (var del = new MySqlCommand("DELETE FROM socio_integrante WHERE id_estudio=@id;", cn, tx))
            {
                del.Parameters.AddWithValue("@id", id);
                await del.ExecuteNonQueryAsync();
            }

            if (lista == null || lista.Count == 0) return;

            const string ins = @"
INSERT INTO socio_integrante (id_estudio, nombre, edad, parentesco, escolaridad, ocupacion, ingreso_mensual)
VALUES (@id,@nombre,@edad,@parentesco,@escolaridad,@ocupacion,@ingreso);";

            foreach (var i in lista)
            {
                if (string.IsNullOrWhiteSpace(i.nombre)) continue;
                using var cmd = new MySqlCommand(ins, cn, tx);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nombre", i.nombre);
                cmd.Parameters.AddWithValue("@edad", (object?)i.edad ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@parentesco", (object?)i.parentesco ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@escolaridad", (object?)i.escolaridad ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ocupacion", (object?)i.ocupacion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ingreso", i.ingreso_mensual);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private async Task ReplaceSaludFamiliarAsync(MySqlConnection cn, MySqlTransaction tx, long id, List<SocioSaludFamiliar> lista)
        {
            using (var del = new MySqlCommand("DELETE FROM socio_salud_familiar WHERE id_estudio=@id;", cn, tx))
            {
                del.Parameters.AddWithValue("@id", id);
                await del.ExecuteNonQueryAsync();
            }

            if (lista == null || lista.Count == 0) return;

            const string ins = @"
INSERT INTO socio_salud_familiar (id_estudio, nombre_completo, enfermedad, parentesco)
VALUES (@id,@nombre,@enfer,@parentesco);";

            foreach (var f in lista)
            {
                if (string.IsNullOrWhiteSpace(f.nombre_completo) || string.IsNullOrWhiteSpace(f.enfermedad)) continue;
                using var cmd = new MySqlCommand(ins, cn, tx);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nombre", f.nombre_completo);
                cmd.Parameters.AddWithValue("@enfer", f.enfermedad);
                cmd.Parameters.AddWithValue("@parentesco", (object?)f.parentesco ?? DBNull.Value);
                await cmd.ExecuteNonQueryAsync();
            }
        }


        public async Task<SocioVivienda?> ObtenerViviendaAsync(long id)
        {
            const string sql = "SELECT * FROM socio_vivienda WHERE id_estudio=@id LIMIT 1;";
            using var cn = new MySqlConnection(_cs); await cn.OpenAsync();
            using var cmd = new MySqlCommand(sql, cn); cmd.Parameters.AddWithValue("@id", id);
            using var rd = await cmd.ExecuteReaderAsync();
            if (!await rd.ReadAsync()) return null;
            return new SocioVivienda
            {
                plantas = rd.IsDBNull("plantas") ? (byte?)null : rd.GetByte("plantas"),
                no_recamaras = rd.IsDBNull("no_recamaras") ? (byte?)null : rd.GetByte("no_recamaras"),
                no_banos = rd.IsDBNull("no_banos") ? (byte?)null : rd.GetByte("no_banos"),

                tiene_sala = rd.GetBoolean("tiene_sala"),
                tiene_comedor = rd.GetBoolean("tiene_comedor"),
                tiene_cocina = rd.GetBoolean("tiene_cocina"),
                tiene_patio = rd.GetBoolean("tiene_patio"),
                tiene_cochera = rd.GetBoolean("tiene_cochera"),
                piso = rd.IsDBNull("piso") ? null : rd.GetString("piso"),
                techo = rd.IsDBNull("techo") ? null : rd.GetString("techo"),
                automovil = rd.IsDBNull("automovil") ? null : rd.GetString("automovil"),
                condicion_vivienda = rd.IsDBNull("condicion_vivienda") ? null : rd.GetString("condicion_vivienda"),
                especificacion_espacio = rd.IsDBNull("especificacion_espacio") ? null : rd.GetString("especificacion_espacio"),
                srv_energia_electrica = rd.GetBoolean("srv_energia_electrica"),
                srv_drenaje = rd.GetBoolean("srv_drenaje"),
                srv_agua_potable = rd.GetBoolean("srv_agua_potable"),
                srv_instalacion_gas = rd.GetBoolean("srv_instalacion_gas"),
                srv_telefono_fijo = rd.GetBoolean("srv_telefono_fijo"),
                srv_telefono_celular = rd.GetBoolean("srv_telefono_celular"),
                srv_internet = rd.GetBoolean("srv_internet"),
                eq_television = rd.GetBoolean("eq_television"),
                eq_microondas = rd.GetBoolean("eq_microondas"),
                eq_radio_stereo = rd.GetBoolean("eq_radio_stereo"),
                eq_computadora = rd.GetBoolean("eq_computadora"),
                eq_videojuegos = rd.GetBoolean("eq_videojuegos"),
                eq_refrigerador = rd.GetBoolean("eq_refrigerador"),
                eq_lavadora = rd.GetBoolean("eq_lavadora"),
                eq_sala = rd.GetBoolean("eq_sala"),
                eq_comedor = rd.GetBoolean("eq_comedor"),
                tipo_vivienda = rd.IsDBNull("tipo_vivienda") ? null : rd.GetString("tipo_vivienda"),
            };
        }

        public async Task<SocioGastos?> ObtenerGastosAsync(long id)
        {
            const string sql = "SELECT * FROM socio_gastos WHERE id_estudio=@id LIMIT 1;";
            using var cn = new MySqlConnection(_cs); await cn.OpenAsync();
            using var cmd = new MySqlCommand(sql, cn); cmd.Parameters.AddWithValue("@id", id);
            using var rd = await cmd.ExecuteReaderAsync();
            if (!await rd.ReadAsync()) return null;
            return new SocioGastos
            {
                alimentacion = rd.GetDecimal("alimentacion"),
                transporte = rd.GetDecimal("transporte"),
                combustible = rd.GetDecimal("combustible"),
                gas = rd.GetDecimal("gas"),
                plan_celular = rd.GetDecimal("plan_celular"),
                educacion = rd.GetDecimal("educacion"),
                renta = rd.GetDecimal("renta"),
                luz = rd.GetDecimal("luz"),
                ropa_calzado = rd.GetDecimal("ropa_calzado"),
                diversiones = rd.GetDecimal("diversiones"),
                servicios_tv = rd.GetDecimal("servicios_tv"),
                agua = rd.GetDecimal("agua"),
                internet = rd.GetDecimal("internet"),
                ahorros_tandas = rd.GetDecimal("ahorros_tandas"),
                otros_descripcion = rd.IsDBNull("otros_descripcion") ? null : rd.GetString("otros_descripcion"),
                otros_monto = rd.GetDecimal("otros_monto")
            };
        }

        public async Task<SocioSalud?> ObtenerSaludAsync(long id)
        {
            const string sql = "SELECT * FROM socio_salud WHERE id_estudio=@id LIMIT 1;";
            using var cn = new MySqlConnection(_cs); await cn.OpenAsync();
            using var cmd = new MySqlCommand(sql, cn); cmd.Parameters.AddWithValue("@id", id);
            using var rd = await cmd.ExecuteReaderAsync();
            if (!await rd.ReadAsync()) return null;
            return new SocioSalud
            {
                srv_imss = rd.GetBoolean("srv_imss"),
                srv_issste = rd.GetBoolean("srv_issste"),
                srv_seguro_bienestar = rd.GetBoolean("srv_seguro_bienestar"),
                srv_particular = rd.GetBoolean("srv_particular"),
                enf_cancer = rd.GetBoolean("enf_cancer"),
                enf_presion_baja = rd.GetBoolean("enf_presion_baja"),
                enf_cardiopata = rd.GetBoolean("enf_cardiopata"),
                enf_hipertension = rd.GetBoolean("enf_hipertension"),
                enf_cardiacos = rd.GetBoolean("enf_cardiacos"),
                enf_alzheimer = rd.GetBoolean("enf_alzheimer"),
                enf_epilepsia = rd.GetBoolean("enf_epilepsia"),
                enf_renales = rd.GetBoolean("enf_renales"),
                enf_diabetes = rd.GetBoolean("enf_diabetes"),
                enf_otros_texto = rd.IsDBNull("enf_otros_texto") ? null : rd.GetString("enf_otros_texto")
            };
        }

        public async Task<List<SocioIntegrante>> ObtenerIntegrantesAsync(long id)
        {
            const string sql = @"SELECT id_integrante, id_estudio, nombre, edad, parentesco, escolaridad, ocupacion, ingreso_mensual
                         FROM socio_integrante
                         WHERE id_estudio=@id
                         ORDER BY id_integrante;";
            using var cn = new MySqlConnection(_cs); await cn.OpenAsync();
            using var cmd = new MySqlCommand(sql, cn); cmd.Parameters.AddWithValue("@id", id);
            using var rd = await cmd.ExecuteReaderAsync();

            var list = new List<SocioIntegrante>();
            int O(string n) => rd.GetOrdinal(n);
            bool N(string n) => rd.IsDBNull(O(n));

            while (await rd.ReadAsync())
            {
                list.Add(new SocioIntegrante
                {
                    id_integrante = N("id_integrante") ? 0L : rd.GetInt64(O("id_integrante")),
                    id_estudio = rd.GetInt64(O("id_estudio")),
                    nombre = N("nombre") ? "" : rd.GetString(O("nombre")),
                    edad = N("edad") ? (int?)null : rd.GetInt32(O("edad")),
                    parentesco = N("parentesco") ? null : rd.GetString(O("parentesco")),
                    escolaridad = N("escolaridad") ? null : rd.GetString(O("escolaridad")),
                    ocupacion = N("ocupacion") ? null : rd.GetString(O("ocupacion")),
                    ingreso_mensual = N("ingreso_mensual") ? 0m : rd.GetDecimal(O("ingreso_mensual"))
                });
            }
            return list;
        }

        public async Task<List<SocioSaludFamiliar>> ObtenerSaludFamiliarAsync(long id)
        {
            const string sql = @"SELECT id_salud_fam, id_estudio, nombre_completo, enfermedad, parentesco
                         FROM socio_salud_familiar
                         WHERE id_estudio=@id
                         ORDER BY id_salud_fam;";
            using var cn = new MySqlConnection(_cs); await cn.OpenAsync();
            using var cmd = new MySqlCommand(sql, cn); cmd.Parameters.AddWithValue("@id", id);
            using var rd = await cmd.ExecuteReaderAsync();

            var list = new List<SocioSaludFamiliar>();
            int O(string n) => rd.GetOrdinal(n);
            bool N(string n) => rd.IsDBNull(O(n));

            while (await rd.ReadAsync())
            {
                list.Add(new SocioSaludFamiliar
                {
                    id_salud_fam = N("id_salud_fam") ? 0L : rd.GetInt64(O("id_salud_fam")),
                    id_estudio = rd.GetInt64(O("id_estudio")),
                    nombre_completo = N("nombre_completo") ? "" : rd.GetString(O("nombre_completo")),
                    enfermedad = N("enfermedad") ? "" : rd.GetString(O("enfermedad")),
                    parentesco = N("parentesco") ? null : rd.GetString(O("parentesco"))
                });
            }
            return list;
        }


        public async Task<SocioApoyos?> ObtenerApoyosAsync(long id)
        {
            const string sql = @"SELECT * FROM socio_apoyos WHERE id_estudio=@id LIMIT 1;";
            using var cn = new MySqlConnection(_cs); await cn.OpenAsync();
            using var cmd = new MySqlCommand(sql, cn); cmd.Parameters.AddWithValue("@id", id);
            using var rd = await cmd.ExecuteReaderAsync();
            if (!await rd.ReadAsync()) return null;

            int I(string n) => rd.GetOrdinal(n);
            bool N(string n) => rd.IsDBNull(I(n));
            return new SocioApoyos
            {
                id_estudio = rd.GetInt64(I("id_estudio")),
                recibio_apoyo = N("recibio_apoyo") ? "No" : rd.GetString(I("recibio_apoyo")),
                tipo_apoyo = N("tipo_apoyo") ? null : rd.GetString(I("tipo_apoyo")),
                monto_apoyo = N("monto_apoyo") ? (decimal?)null : rd.GetDecimal(I("monto_apoyo")),
                otro_familiar_apoyo = N("otro_familiar_apoyo") ? "No" : rd.GetString(I("otro_familiar_apoyo")),
                familiar_que_recibe = N("familiar_que_recibe") ? null : rd.GetString(I("familiar_que_recibe")),
                otro_familiar = N("otro_familiar") ? null : rd.GetString(I("otro_familiar")),
                diagnostico = N("diagnostico") ? null : rd.GetString(I("diagnostico")),
            };
        }




        public async Task<SocioVerificacion?> ObtenerVerificacionAsync(long id)
        {
            const string sql = @"
        SELECT id_estudio, metodo, observaciones
        FROM socio_verificacion
        WHERE id_estudio = @id
        LIMIT 1;";

            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();

            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id", id);

            using var rd = await cmd.ExecuteReaderAsync();
            if (!await rd.ReadAsync())
                return null;

            return new SocioVerificacion
            {
                id_estudio = rd.GetInt64(rd.GetOrdinal("id_estudio")),
                Metodo = rd.IsDBNull(rd.GetOrdinal("metodo"))
                    ? "OFICINA" // valor por defecto
                    : rd.GetString(rd.GetOrdinal("metodo")),
                Observaciones = rd.IsDBNull(rd.GetOrdinal("observaciones"))
                    ? null
                    : rd.GetString(rd.GetOrdinal("observaciones"))
            };
        }





        public async Task<MemoryStream> GenerarExcelEstudiosAsync(
        EstudiosExcelResult data,
        string nombreEmpresa,
        DateTime? del,
        DateTime? al)
        {
            const string F_MXN = "$ #,##0.00";

            using var package = new ExcelPackage();
            var wb = package.Workbook;

            // =========================
            // Hoja 1: ESTUDIOS (maestro)
            // =========================
            var ws = wb.Worksheets.Add("Estudios");

            // Encabezado (título + fecha + empresa)
            string rango = (del.HasValue || al.HasValue)
                ? $"Rango: {(del?.ToString("dd/MM/yyyy") ?? "—")} a {(al?.ToString("dd/MM/yyyy") ?? "—")}"
                : "Rango: Todos";

            // Headers
            int r = 5, c = 1;
            string[] headers = new[]{
        // Identificación
        "ID Estudio","Cuenta","Fecha levantamiento","Folio interno",
        // Solicitante
        "Nombre completo","Edad","Estado civil","Cabeza de familia","Discapacidad","Ingreso mensual (solicitante)",
        // Domicilio
        "Calle","No. ext","No. int","Colonia","CP","Comunidad","Municipio","Estado",
        // Vivienda
        "Tipo vivienda","Plantas","Recámaras","Baños","Piso","Techo","Automóvil","Condición",
        "Electricidad","Drenaje","Agua","Gas","Teléfono","Celular","Internet",
        // Gastos
        "Alimentación","Transporte","Gas (gasto)","Plan celular","Educación","Combustible",
        "Renta","Luz","Ropa/Calzado","Diversiones","Servicios TV","Agua (gasto)","Internet (gasto)","Ahorros/Tandas","Otros (monto)","Total mensual",
        // Resumen familia
        "# Integrantes","Suma ingresos integrantes","# Salud fam",
        // Notas
        "Observaciones",
        // Apoyos
        "Recibió apoyo","Tipo de apoyo","Monto apoyo","¿Otro familiar con apoyo?","Familiar que recibe","Otro familiar","Diagnóstico",
        //Verificacion
        "Método verificación","Obs. verificación"

    };

            // Encabezados (A1..ancho dinámico)
            ws.Cells[1, 1, 1, headers.Length].Merge = true;
            ws.Cells[1, 1].Value = "Listado de Estudios Socioeconómicos";
            ws.Cells[1, 1].Style.Font.Bold = true;
            ws.Cells[1, 1].Style.Font.Size = 14;
            ws.Cells[1, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

            ws.Cells[2, 1, 2, headers.Length].Merge = true;
            ws.Cells[2, 1].Value = $"{rango}   |   Fecha exportación: {DateTime.Now:dd/MM/yyyy}";
            ws.Cells[2, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

            ws.Cells[3, 1, 3, headers.Length].Merge = true;
            ws.Cells[3, 1].Value = nombreEmpresa;
            ws.Cells[3, 1].Style.Font.Bold = true;
            ws.Cells[3, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

            // Títulos de columnas
            for (int i = 0; i < headers.Length; i++)
                ws.Cells[r, i + 1].Value = headers[i];

            using (var rng = ws.Cells[r, 1, r, headers.Length])
            {
                rng.Style.Font.Bold = true;
                rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                rng.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                rng.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            }
            r++;

            // Datos
            foreach (var e in data.Estudios)
            {
                c = 1;
                ws.Cells[r, c++].Value = e.IdEstudio;
                ws.Cells[r, c++].Value = e.Cuenta;

                ws.Cells[r, c].Value = e.FechaLevantamiento;
                ws.Cells[r, c++].Style.Numberformat.Format = "dd/mm/yyyy";

                ws.Cells[r, c++].Value = e.FolioInterno;

                ws.Cells[r, c++].Value = e.NombreSolicitante;
                ws.Cells[r, c++].Value = e.Edad;
                ws.Cells[r, c++].Value = e.EstadoCivil;
                ws.Cells[r, c++].Value = e.CabezaFamiliaBool ? "Sí" : "No";
                ws.Cells[r, c++].Value = e.Discapacidad;

                // 👇 Ingreso mensual del solicitante (formato MXN si tiene valor)
                if (e.IngresoMensual.HasValue)
                {
                    ws.Cells[r, c].Value = e.IngresoMensual.Value;
                    ws.Cells[r, c].Style.Numberformat.Format = F_MXN;
                }
                c++;

                ws.Cells[r, c++].Value = e.Calle;
                ws.Cells[r, c++].Value = e.NumExt;
                ws.Cells[r, c++].Value = e.NumInt;
                ws.Cells[r, c++].Value = e.Colonia;
                ws.Cells[r, c++].Value = e.CP;
                ws.Cells[r, c++].Value = e.Comunidad;
                ws.Cells[r, c++].Value = e.Municipio;
                ws.Cells[r, c++].Value = e.Estado;

                ws.Cells[r, c++].Value = e.TipoVivienda;
                ws.Cells[r, c++].Value = e.Plantas;
                ws.Cells[r, c++].Value = e.Recamaras;
                ws.Cells[r, c++].Value = e.Banos;
                ws.Cells[r, c++].Value = e.Piso;
                ws.Cells[r, c++].Value = e.Techo;
                ws.Cells[r, c++].Value = e.Automovil;
                ws.Cells[r, c++].Value = e.Condicion;

                ws.Cells[r, c++].Value = e.SrvElectricidad ? "Sí" : "No";
                ws.Cells[r, c++].Value = e.SrvDrenaje ? "Sí" : "No";
                ws.Cells[r, c++].Value = e.SrvAgua ? "Sí" : "No";
                ws.Cells[r, c++].Value = e.SrvGas ? "Sí" : "No";
                ws.Cells[r, c++].Value = e.SrvTelefono ? "Sí" : "No";
                ws.Cells[r, c++].Value = e.SrvCelular ? "Sí" : "No";
                ws.Cells[r, c++].Value = e.SrvInternet ? "Sí" : "No";

                // Gastos (formato MXN)
                decimal[] gastos = {
            e.GtoAlimentacion, e.GtoTransporte, e.GtoGas, e.GtoPlanCelular, e.GtoEducacion, e.GtoCombustible,
            e.GtoRenta, e.GtoLuz, e.GtoRopaCalzado, e.GtoDiversiones, e.GtoServiciosTv, e.GtoAgua, e.GtoInternet,
            e.GtoAhorrosTandas, e.GtoOtrosMonto, e.GtoTotal
        };
                foreach (var g in gastos)
                {
                    ws.Cells[r, c].Value = g;
                    ws.Cells[r, c].Style.Numberformat.Format = F_MXN;
                    c++;
                }

                ws.Cells[r, c++].Value = e.NumIntegrantes;

                ws.Cells[r, c].Value = e.SumaIngresosIntegrantes;
                ws.Cells[r, c].Style.Numberformat.Format = F_MXN; c++;

                ws.Cells[r, c++].Value = e.NumSaludFamilia;

                ws.Cells[r, c++].Value = e.Observaciones;

                // ===== Apoyos =====
                ws.Cells[r, c++].Value = e.RecibioApoyo;
                ws.Cells[r, c++].Value = e.TipoApoyo;

                if (e.MontoApoyo.HasValue)
                {
                    ws.Cells[r, c].Value = e.MontoApoyo.Value;
                    ws.Cells[r, c].Style.Numberformat.Format = F_MXN;
                }
                c++;

                ws.Cells[r, c++].Value = e.OtroFamiliarApoyo;
                ws.Cells[r, c++].Value = e.FamiliarQueRecibe;
                ws.Cells[r, c++].Value = e.OtroFamiliar;
                ws.Cells[r, c++].Value = e.Diagnostico;

                // ===== Verificación =====  ✅ ANTES DE r++
                ws.Cells[r, c++].Value = e.MetodoVerificacion ?? "OFICINA";        // nombre correcto en DTO
                ws.Cells[r, c++].Value = e.Observaciones;              // nombre correcto en DTO

                r++;
            }

            ws.Cells[5, 1, r - 1, headers.Length].AutoFitColumns();
            ws.View.FreezePanes(6, 1); // congela encabezado
            ws.Cells[5, 1, 5, headers.Length].AutoFilter = true;

            // =========================
            // Hoja 2: INTEGRANTES
            // =========================
            var wi = wb.Worksheets.Add("Integrantes");
            wi.Cells[1, 1].LoadFromCollection(data.Integrantes, true);
            if (wi.Dimension != null)
            {
                wi.Cells[1, 1, wi.Dimension.End.Row, wi.Dimension.End.Column].AutoFitColumns();
                wi.View.FreezePanes(2, 1);
                wi.Cells[1, 1, 1, wi.Dimension.End.Column].Style.Font.Bold = true;

                // Columna IngresoMensual → MXN
                var props = typeof(IntegranteExcelDto).GetProperties();
                int colIngreso = Array.FindIndex(props, p => p.Name == nameof(IntegranteExcelDto.IngresoMensual)) + 1;
                if (colIngreso > 0)
                    wi.Column(colIngreso).Style.Numberformat.Format = F_MXN;
            }

            // =========================
            // Hoja 3: SALUD FAMILIAR
            // =========================
            var ws2 = wb.Worksheets.Add("SaludFamiliar");
            ws2.Cells[1, 1].LoadFromCollection(data.SaludFam, true);
            if (ws2.Dimension != null)
            {
                ws2.Cells[1, 1, ws2.Dimension.End.Row, ws2.Dimension.End.Column].AutoFitColumns();
                ws2.View.FreezePanes(2, 1);
                ws2.Cells[1, 1, 1, ws2.Dimension.End.Column].Style.Font.Bold = true;
            }

            // Resultado
            var stream = new MemoryStream();
            package.SaveAs(stream);
            stream.Position = 0;
            return stream;
        }





        public async Task<EstudiosExcelResult> ListarEstudiosParaExcelAsync(DateTime? del, DateTime? al, string? q)
        {
            var result = new EstudiosExcelResult();

            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();

            // ---------------------------
            // 1) WHERE dinámico (fecha + texto)
            // ---------------------------
            var filtros = new List<string>();

            // Fechas: patrón inclusivo/exclusivo (>= del y < al+1 día)
            if (del.HasValue && al.HasValue)
            {
                filtros.Add("e.fecha_levantamiento >= @del AND e.fecha_levantamiento < @alNext");
            }
            else if (del.HasValue)
            {
                filtros.Add("e.fecha_levantamiento >= @del");
            }
            else if (al.HasValue)
            {
                filtros.Add("e.fecha_levantamiento < @alNext");
            }

            bool qHas = !string.IsNullOrWhiteSpace(q);
            bool qIsNum = false;
            int qnum = 0;

            if (qHas)
            {
                var qTrim = q!.Trim();
                qIsNum = int.TryParse(qTrim, NumberStyles.Integer, CultureInfo.InvariantCulture, out qnum);

                // Texto: nombre/municipio y opcionalmente cuenta si q es numérica
                var texto = new StringBuilder("(e.nombre_solicitante LIKE CONCAT('%', @qtxt, '%') OR e.municipio LIKE CONCAT('%', @qtxt, '%')");
                if (qIsNum)
                    texto.Append(" OR e.cuenta = @qnum");
                texto.Append(")");
                filtros.Add(texto.ToString());
            }

            var where = filtros.Count > 0 ? "WHERE " + string.Join(" AND ", filtros) : "";

            // ---------------------------
            // 2) Maestro (Estudios + Vivienda + Gastos)
            // ---------------------------
            var sqlMaestro = $@"
SELECT
  e.id_estudio, e.cuenta, e.fecha_levantamiento, e.folio_interno,
  e.nombre_solicitante, e.edad, e.estado_civil, e.cabeza_familia, e.discapacidad,
  e.calle, e.num_ext, e.num_int, e.colonia, e.cp, e.comunidad, e.municipio, e.estado,
  e.observaciones,
  e.ingreso_mensual,
  v.tipo_vivienda, v.plantas, v.no_recamaras, v.no_banos, v.piso, v.techo, v.automovil, v.condicion_vivienda,
  v.srv_energia_electrica, v.srv_drenaje, v.srv_agua_potable, v.srv_instalacion_gas, v.srv_telefono_fijo, v.srv_telefono_celular, v.srv_internet,
  g.alimentacion, g.transporte, g.gas, g.plan_celular, g.educacion, g.combustible,
  g.renta, g.luz, g.ropa_calzado, g.diversiones, g.servicios_tv, g.agua, g.internet,
  g.ahorros_tandas, g.otros_monto,
  a.recibio_apoyo, a.tipo_apoyo, a.monto_apoyo, a.otro_familiar_apoyo, a.familiar_que_recibe, a.otro_familiar, a.diagnostico,
  COALESCE(ver.metodo, 'OFICINA') AS metodo,          -- 👈 CAMBIO
  ver.observaciones AS observaciones                  -- 👈 CAMBIO
FROM socio_estudio e
LEFT JOIN socio_vivienda v   ON v.id_estudio = e.id_estudio
LEFT JOIN socio_gastos   g   ON g.id_estudio = e.id_estudio
LEFT JOIN socio_apoyos   a   ON a.id_estudio = e.id_estudio
LEFT JOIN socio_verificacion ver ON ver.id_estudio = e.id_estudio
{where}
ORDER BY e.fecha_levantamiento DESC, e.id_estudio DESC;";




            var estudios = new List<EstudioExcelDto>();
            using (var cmd = new MySqlCommand(sqlMaestro, cn))
            {
                // Fechas
                if (del.HasValue) cmd.Parameters.AddWithValue("@del", del.Value.Date);
                if (al.HasValue) cmd.Parameters.AddWithValue("@alNext", al.Value.Date.AddDays(1));

                // Texto
                if (qHas)
                {
                    cmd.Parameters.AddWithValue("@qtxt", q!.Trim());
                    if (qIsNum) cmd.Parameters.AddWithValue("@qnum", qnum);
                }

                using var rd = await cmd.ExecuteReaderAsync(); // ❗ NO CloseConnection
                while (await rd.ReadAsync())
                {
                    int I(string n) => rd.GetOrdinal(n);
                    bool N(string n) => rd.IsDBNull(I(n));

                    var dto = new EstudioExcelDto
                    {
                        IdEstudio = rd.GetInt64(I("id_estudio")),
                        Cuenta = rd.GetInt32(I("cuenta")),
                        FechaLevantamiento = rd.GetDateTime(I("fecha_levantamiento")),
                        FolioInterno = N("folio_interno") ? null : rd.GetString(I("folio_interno")),

                        NombreSolicitante = N("nombre_solicitante") ? null : rd.GetString(I("nombre_solicitante")),
                        Edad = N("edad") ? (int?)null : rd.GetInt32(I("edad")),
                        EstadoCivil = N("estado_civil") ? null : rd.GetString(I("estado_civil")),
                        CabezaFamiliaBool = !N("cabeza_familia") && rd.GetString(I("cabeza_familia")).Equals("Sí", StringComparison.OrdinalIgnoreCase),
                        Discapacidad = N("discapacidad") ? null : rd.GetString(I("discapacidad")),

                        Calle = N("calle") ? null : rd.GetString(I("calle")),
                        NumExt = N("num_ext") ? null : rd.GetString(I("num_ext")),
                        NumInt = N("num_int") ? null : rd.GetString(I("num_int")),
                        Colonia = N("colonia") ? null : rd.GetString(I("colonia")),
                        CP = N("cp") ? null : rd.GetString(I("cp")),
                        Comunidad = N("comunidad") ? null : rd.GetString(I("comunidad")),
                        Municipio = N("municipio") ? null : rd.GetString(I("municipio")),
                        Estado = N("estado") ? null : rd.GetString(I("estado")),
                        // Ingreso mensual del solicitante (puede ser NULL)
                        IngresoMensual = N("ingreso_mensual") ? (decimal?)null : rd.GetDecimal(I("ingreso_mensual")),
                        Observaciones = N("observaciones") ? null : rd.GetString(I("observaciones")),

                        TipoVivienda = N("tipo_vivienda") ? null : rd.GetString(I("tipo_vivienda")),
                        Plantas = N("plantas") ? (int?)null : rd.GetInt32(I("plantas")),
                        Recamaras = N("no_recamaras") ? (int?)null : rd.GetInt32(I("no_recamaras")),
                        Banos = N("no_banos") ? (int?)null : rd.GetInt32(I("no_banos")),
                        Piso = N("piso") ? null : rd.GetString(I("piso")),
                        Techo = N("techo") ? null : rd.GetString(I("techo")),
                        Automovil = N("automovil") ? null : rd.GetString(I("automovil")),
                        Condicion = N("condicion_vivienda") ? null : rd.GetString(I("condicion_vivienda")),

                        SrvElectricidad = !N("srv_energia_electrica") && rd.GetBoolean(I("srv_energia_electrica")),
                        SrvDrenaje = !N("srv_drenaje") && rd.GetBoolean(I("srv_drenaje")),
                        SrvAgua = !N("srv_agua_potable") && rd.GetBoolean(I("srv_agua_potable")),
                        SrvGas = !N("srv_instalacion_gas") && rd.GetBoolean(I("srv_instalacion_gas")),
                        SrvTelefono = !N("srv_telefono_fijo") && rd.GetBoolean(I("srv_telefono_fijo")),
                        SrvCelular = !N("srv_telefono_celular") && rd.GetBoolean(I("srv_telefono_celular")),
                        SrvInternet = !N("srv_internet") && rd.GetBoolean(I("srv_internet")),

                        GtoAlimentacion = N("alimentacion") ? 0m : rd.GetDecimal(I("alimentacion")),
                        GtoTransporte = N("transporte") ? 0m : rd.GetDecimal(I("transporte")),
                        GtoGas = N("gas") ? 0m : rd.GetDecimal(I("gas")),
                        GtoPlanCelular = N("plan_celular") ? 0m : rd.GetDecimal(I("plan_celular")),
                        GtoEducacion = N("educacion") ? 0m : rd.GetDecimal(I("educacion")),
                        GtoCombustible = N("combustible") ? 0m : rd.GetDecimal(I("combustible")),
                        GtoRenta = N("renta") ? 0m : rd.GetDecimal(I("renta")),
                        GtoLuz = N("luz") ? 0m : rd.GetDecimal(I("luz")),
                        GtoRopaCalzado = N("ropa_calzado") ? 0m : rd.GetDecimal(I("ropa_calzado")),
                        GtoDiversiones = N("diversiones") ? 0m : rd.GetDecimal(I("diversiones")),
                        GtoServiciosTv = N("servicios_tv") ? 0m : rd.GetDecimal(I("servicios_tv")),
                        GtoAgua = N("agua") ? 0m : rd.GetDecimal(I("agua")),
                        GtoInternet = N("internet") ? 0m : rd.GetDecimal(I("internet")),
                        GtoAhorrosTandas = N("ahorros_tandas") ? 0m : rd.GetDecimal(I("ahorros_tandas")),
                        GtoOtrosMonto = N("otros_monto") ? 0m : rd.GetDecimal(I("otros_monto")),


                        // Campos de apoyo socio_apoyos (pueden ser NULL si no hay fila)
                        // Campos de apoyo socio_apoyos (pueden ser NULL si no hay fila)
                        RecibioApoyo = N("recibio_apoyo")
    ? (bool?)null
    : rd.GetString(I("recibio_apoyo")).Trim() == "Sí",

                        TipoApoyo = N("tipo_apoyo") ? null : rd.GetString(I("tipo_apoyo")),

                        MontoApoyo = N("monto_apoyo") ? (decimal?)null : rd.GetDecimal(I("monto_apoyo")),

                        OtroFamiliarApoyo = N("otro_familiar_apoyo")
    ? (bool?)null
    : rd.GetString(I("otro_familiar_apoyo")).Trim() == "Sí",

                        FamiliarQueRecibe = N("familiar_que_recibe") ? null : rd.GetString(I("familiar_que_recibe")),
                        OtroFamiliar = N("otro_familiar") ? null : rd.GetString(I("otro_familiar")),
                        Diagnostico = N("diagnostico") ? null : rd.GetString(I("diagnostico")),

                        MetodoVerificacion = N("metodo") ? null : rd.GetString(I("metodo")),
                        ObservacionesVerificacion = N("observaciones") ? null : rd.GetString(I("observaciones")),


                    };

                    dto.GtoTotal =
                        dto.GtoAlimentacion + dto.GtoTransporte + dto.GtoGas + dto.GtoPlanCelular + dto.GtoEducacion +
                        dto.GtoCombustible + dto.GtoRenta + dto.GtoLuz + dto.GtoRopaCalzado + dto.GtoDiversiones +
                        dto.GtoServiciosTv + dto.GtoAgua + dto.GtoInternet + dto.GtoAhorrosTandas + dto.GtoOtrosMonto;

                    estudios.Add(dto);
                }
            }

            if (estudios.Count == 0)
                return result; // sin datos → sin detalles

            // ---------------------------
            // 3) Integrantes y SaludFamiliar (por id_estudio)
            // ---------------------------
            var ids = estudios.Select(x => x.IdEstudio).Distinct().ToList();

            string BuildInParams(string baseName, int count) =>
                string.Join(",", Enumerable.Range(0, count).Select(i => $"@{baseName}{i}"));

            // 3a) Integrantes
            var integrantes = new List<IntegranteExcelDto>();
            {
                var inList = BuildInParams("id", ids.Count);
                var sql = $@"
SELECT id_estudio, nombre, edad, parentesco, escolaridad, ocupacion, ingreso_mensual
FROM socio_integrante
WHERE id_estudio IN ({inList})
ORDER BY id_estudio, id_integrante;";

                using var cmd = new MySqlCommand(sql, cn);
                for (int i = 0; i < ids.Count; i++)
                    cmd.Parameters.AddWithValue($"@id{i}", ids[i]);

                using var rd = await cmd.ExecuteReaderAsync();
                while (await rd.ReadAsync())
                {
                    int I(string n) => rd.GetOrdinal(n);
                    bool N(string n) => rd.IsDBNull(I(n));

                    integrantes.Add(new IntegranteExcelDto
                    {
                        IdEstudio = rd.GetInt64(I("id_estudio")),
                        Nombre = N("nombre") ? null : rd.GetString(I("nombre")),
                        Edad = N("edad") ? (int?)null : rd.GetInt32(I("edad")),
                        Parentesco = N("parentesco") ? null : rd.GetString(I("parentesco")),
                        Escolaridad = N("escolaridad") ? null : rd.GetString(I("escolaridad")),
                        Ocupacion = N("ocupacion") ? null : rd.GetString(I("ocupacion")),
                        IngresoMensual = N("ingreso_mensual") ? 0m : rd.GetDecimal(I("ingreso_mensual"))
                    });
                }
            }

            // 3b) Salud Familiar
            var saludFam = new List<SaludFamExcelDto>();
            {
                var inList = BuildInParams("idb", ids.Count);
                var sql = $@"
SELECT id_estudio, nombre_completo, enfermedad, parentesco
FROM socio_salud_familiar
WHERE id_estudio IN ({inList})
ORDER BY id_estudio, id_salud_fam;";

                using var cmd = new MySqlCommand(sql, cn);
                for (int i = 0; i < ids.Count; i++)
                    cmd.Parameters.AddWithValue($"@idb{i}", ids[i]);

                using var rd = await cmd.ExecuteReaderAsync();
                while (await rd.ReadAsync())
                {
                    int I(string n) => rd.GetOrdinal(n);
                    bool N(string n) => rd.IsDBNull(I(n));

                    saludFam.Add(new SaludFamExcelDto
                    {
                        IdEstudio = rd.GetInt64(I("id_estudio")),
                        NombreCompleto = N("nombre_completo") ? null : rd.GetString(I("nombre_completo")),
                        Enfermedad = N("enfermedad") ? null : rd.GetString(I("enfermedad")),
                        Parentesco = N("parentesco") ? null : rd.GetString(I("parentesco"))
                    });
                }
            }

            // ---------------------------
            // 4) Métricas por estudio
            // ---------------------------
            var ingresosPorEstudio = integrantes
                .GroupBy(x => x.IdEstudio)
                .ToDictionary(g => g.Key, g => g.Sum(i => i.IngresoMensual));

            var conteoIntegrantes = integrantes
                .GroupBy(x => x.IdEstudio)
                .ToDictionary(g => g.Key, g => g.Count());

            var conteoSalud = saludFam
                .GroupBy(x => x.IdEstudio)
                .ToDictionary(g => g.Key, g => g.Count());

            foreach (var e in estudios)
            {
                e.NumIntegrantes = conteoIntegrantes.TryGetValue(e.IdEstudio, out var ni) ? ni : 0;
                e.SumaIngresosIntegrantes = ingresosPorEstudio.TryGetValue(e.IdEstudio, out var si) ? si : 0m;
                e.NumSaludFamilia = conteoSalud.TryGetValue(e.IdEstudio, out var ns) ? ns : 0;
            }

            // ---------------------------
            // 5) Devolver
            // ---------------------------
            result.Estudios = estudios;
            result.Integrantes = integrantes;
            result.SaludFam = saludFam;
            return result;
        }




        public async Task<int> DesactivarVencidosAsync()
        {
            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();
            const string sql = @"
UPDATE socio_estudio
SET activo = 0
WHERE activo = 1 AND fecha_vencimiento <= CURDATE();";
            using var cmd = new MySqlCommand(sql, cn);
            return await cmd.ExecuteNonQueryAsync();
        }



        // ==== Helpers Uploads ====
        private record UploadsCfg(string BasePath, string EstudiosSubfolder, long MaxBytes, HashSet<string> AllowedExt, int MaxFiles);

        private UploadsCfg GetUploadsCfg(IConfiguration cfg)
        {
            var basePath = cfg["Uploads:BasePath"] ?? "wwwroot/uploads";
            var sub = cfg["Uploads:EstudiosSubfolder"] ?? "estudios";
            var max = long.TryParse(cfg["Uploads:MaxFileSizeBytes"], out var x) ? x : 10_485_760; // 10MB
            var allowed = (cfg.GetSection("Uploads:AllowedExtensions").Get<string[]>() ?? Array.Empty<string>())
                          .Select(s => s.Trim().TrimStart('.').ToLowerInvariant())
                          .Where(s => !string.IsNullOrWhiteSpace(s))
                          .ToHashSet();
            var maxFiles = int.TryParse(cfg["Uploads:MaxFilesPerEstudio"], out var mf) ? mf : 50;
            return new UploadsCfg(basePath, sub, max, allowed, maxFiles);
        }

        private static string GetExt(string fileName)
            => Path.GetExtension(fileName ?? "").ToLowerInvariant().TrimStart('.');

        private static async Task<string> SaveToDiskAsync(string fullDir, string fileName, Stream stream)
        {
            Directory.CreateDirectory(fullDir);
            var ext = Path.GetExtension(fileName).ToLowerInvariant();
            var safe = $"{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(fullDir, safe);
            using (var fs = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                await stream.CopyToAsync(fs);
            return safe; // sólo el nombre nuevo
        }

        private static async Task<string> Sha256Async(Stream stream)
        {
            stream.Position = 0;
            using var sha = System.Security.Cryptography.SHA256.Create();
            var hash = await sha.ComputeHashAsync(stream);
            stream.Position = 0;
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }

        // Ruta web: /uploads/estudios/{id}/{file}
        private string BuildWebPath(UploadsCfg u, long idEstudio, string fileName)
            => $"/uploads/{u.EstudiosSubfolder}/{idEstudio}/{fileName}";

        // Ruta física
        private string BuildPhysicalDir(UploadsCfg u, long idEstudio)
            => Path.Combine(u.BasePath, u.EstudiosSubfolder, idEstudio.ToString());

        // ==== Helpers BD/Auditoría ====
        private async Task<int> GetCuentaPorEstudioAsync(MySqlConnection cn, MySqlTransaction? tx, long idEstudio)
        {
            using var cmd = new MySqlCommand("SELECT cuenta FROM socio_estudio WHERE id_estudio=@id LIMIT 1;", cn, tx);
            cmd.Parameters.AddWithValue("@id", idEstudio);
            var o = await cmd.ExecuteScalarAsync();
            return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
        }

        private async Task RegistrarBitacoraAsync(
     MySqlConnection cn, MySqlTransaction? tx,
     DateTime fecha, string evento, int cuenta, int? usuario, string? concepto, string? motivo)
        {
            const string sql = @"
INSERT INTO bitacora (Cuenta, Evento, Fecha, Hora, Usuario, Concepto, Motivo)
VALUES (@c, @e, @f, @h, @u, @con, @mot);";

            using var cmd = new MySqlCommand(sql, cn, tx);
            cmd.Parameters.AddWithValue("@c", cuenta);
            cmd.Parameters.AddWithValue("@e", evento);
            cmd.Parameters.AddWithValue("@f", fecha); // DATETIME completo
            cmd.Parameters.AddWithValue("@h", fecha.ToString("HH:mm:ss")); // formato 24h, compatible con TIME
            cmd.Parameters.AddWithValue("@u", (object?)usuario?.ToString() ?? "SISTEMA"); // usuario es VARCHAR
            cmd.Parameters.AddWithValue("@con", (object?)concepto ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@mot", (object?)motivo ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync();
        }





        //CONTRATOS DE ARCHIVOS
        public async Task<List<SocioArchivo>> ListarArchivosAsync(long idEstudio)
        {
            const string sql = @"
SELECT id_archivo, id_estudio, nombre_original, ruta_storage, content_type, tamano_bytes,
       categoria, checksum_sha256, creado_en, creado_por
FROM socio_archivo
WHERE id_estudio=@id AND eliminado_en IS NULL
ORDER BY creado_en DESC;";
            var list = new List<SocioArchivo>();
            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();
            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id", idEstudio);
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(new SocioArchivo
                {
                    IdArchivo = rd.GetInt64("id_archivo"),
                    IdEstudio = rd.GetInt64("id_estudio"),
                    NombreOriginal = rd.GetString("nombre_original"),
                    RutaStorage = rd.GetString("ruta_storage"),
                    ContentType = rd.GetString("content_type"),
                    TamanoBytes = rd.GetInt64("tamano_bytes"),
                    Categoria = rd.IsDBNull("categoria") ? null : rd.GetString("categoria"),
                    ChecksumSha256 = rd.IsDBNull("checksum_sha256") ? null : rd.GetString("checksum_sha256"),
                    CreadoEn = rd.GetDateTime("creado_en"),
                    CreadoPor = rd.IsDBNull("creado_por") ? (int?)null : rd.GetInt32("creado_por"),
                });
            }
            return list;
        }

        public async Task<long> AgregarArchivoAsync(
            long idEstudio, ArchivoCreate dto, Stream fileStream, string fileName, string? contentType, int? userId)
        {
            if (fileStream == null || fileStream.Length == 0)
                throw new InvalidOperationException("Archivo vacío.");

            var u = GetUploadsCfg(_cfg);


            // ^ Si no tienes ese field, usa el que ya tienes en el constructor (guárdalo en un campo _cfg).

            var ext = GetExt(fileName);
            if (u.AllowedExt.Count > 0 && !u.AllowedExt.Contains(ext))
                throw new InvalidOperationException($"Extensión no permitida: .{ext}");

            if (fileStream.Length > u.MaxBytes)
                throw new InvalidOperationException($"El archivo excede el tamaño máximo ({u.MaxBytes} bytes).");

            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();
            using var tx = await cn.BeginTransactionAsync();

            // Límite por estudio (si aplica)
            if (u.MaxFiles > -1)
            {
                using var cmdCount = new MySqlCommand(
                    "SELECT COUNT(*) FROM socio_archivo WHERE id_estudio=@id AND eliminado_en IS NULL;", cn, (MySqlTransaction)tx);
                cmdCount.Parameters.AddWithValue("@id", idEstudio);
                var count = Convert.ToInt32(await cmdCount.ExecuteScalarAsync());
                if (count >= u.MaxFiles)
                    throw new InvalidOperationException($"Se alcanzó el máximo de {u.MaxFiles} archivos para este estudio.");
            }

            // SHA-256 (opcional para evitar duplicados exactos)
            var sha = await Sha256Async(fileStream);

            // Guardar en disco
            var dir = BuildPhysicalDir(u, idEstudio);
            var newName = Path.GetFileName(await SaveToDiskAsync(dir, fileName, fileStream));
            var webPath = BuildWebPath(u, idEstudio, newName);

            // Insertar BD
            const string ins = @"
INSERT INTO socio_archivo
(id_estudio, nombre_original, ruta_storage, content_type, tamano_bytes, categoria, checksum_sha256, creado_por)
VALUES(@id,@nom,@ruta,@ct,@tam,@cat,@sha,@user);
SELECT LAST_INSERT_ID();";
            using (var cmd = new MySqlCommand(ins, cn, (MySqlTransaction)tx))
            {
                cmd.Parameters.AddWithValue("@id", idEstudio);
                cmd.Parameters.AddWithValue("@nom", fileName);
                cmd.Parameters.AddWithValue("@ruta", webPath);
                cmd.Parameters.AddWithValue("@ct", (object?)contentType ?? "application/octet-stream");
                cmd.Parameters.AddWithValue("@tam", fileStream.Length);
                cmd.Parameters.AddWithValue("@cat", (object?)dto.Categoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@sha", (object?)sha ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@user", (object?)userId ?? DBNull.Value);
                var idArchivo = Convert.ToInt64(await cmd.ExecuteScalarAsync());

                // Bitácora
                var cuenta = await GetCuentaPorEstudioAsync(cn, (MySqlTransaction)tx, idEstudio);
                await RegistrarBitacoraAsync(cn, (MySqlTransaction)tx, DateTime.Now,
                    "Estudio Archivo Subido", cuenta, userId, fileName, webPath);

                await tx.CommitAsync();
                return idArchivo;
            }
        }

        public async Task<int> EliminarArchivoAsync(long idArchivo, int? userId)
        {
            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();
            using var tx = await cn.BeginTransactionAsync();

            // Obtener datos (para borrar físico y bitácora)
            const string sel = @"SELECT id_estudio, ruta_storage FROM socio_archivo WHERE id_archivo=@id LIMIT 1;";
            long idEstudio = 0;
            string? ruta = null;
            using (var s = new MySqlCommand(sel, cn, (MySqlTransaction)tx))
            {
                s.Parameters.AddWithValue("@id", idArchivo);
                using var rd = await s.ExecuteReaderAsync();
                if (await rd.ReadAsync())
                {
                    idEstudio = rd.GetInt64("id_estudio");
                    ruta = rd.IsDBNull("ruta_storage") ? null : rd.GetString("ruta_storage");
                }
            }
            if (idEstudio == 0) { await tx.RollbackAsync(); return 0; }

            // Soft delete (registramos quién/cuándo)
            const string upd = @"UPDATE socio_archivo SET eliminado_en=NOW(), eliminado_por=@u WHERE id_archivo=@id LIMIT 1;";
            using (var u = new MySqlCommand(upd, cn, (MySqlTransaction)tx))
            {
                u.Parameters.AddWithValue("@u", (object?)userId ?? DBNull.Value);
                u.Parameters.AddWithValue("@id", idArchivo);
                var rows = await u.ExecuteNonQueryAsync();

                // Bitácora
                var cuenta = await GetCuentaPorEstudioAsync(cn, (MySqlTransaction)tx, idEstudio);
                await RegistrarBitacoraAsync(cn, (MySqlTransaction)tx, DateTime.Now,
                    "Estudio Archivo Eliminado", cuenta, userId, ruta, null);

                await tx.CommitAsync();

                // Borrado físico (opcionalmente puedes mantenerlo; aquí lo intentamos)
                try
                {
                    if (!string.IsNullOrWhiteSpace(ruta) && ruta.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
                    {
                        var ucfg = GetUploadsCfg(_cfg);

                        var physical = Path.Combine(ucfg.BasePath, ruta.Replace("/uploads/", "").Replace("/", Path.DirectorySeparatorChar.ToString()));
                        if (File.Exists(physical)) File.Delete(physical);
                    }
                }
                catch { /* swallow */ }

                return rows;
            }
        }




        //CONTRATOS DE FIRMAS


        public async Task<List<FirmaRol>> ListarRolesFirmaAsync()
        {
            const string sql = @"SELECT id_firma_rol, nombre, default_nombre_firmante, activo, orden
                         FROM firma_rol
                         WHERE activo = 1
                         ORDER BY orden, nombre;";
            var list = new List<FirmaRol>();
            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();
            using var cmd = new MySqlCommand(sql, cn);
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(new FirmaRol
                {
                    id_firma_rol = rd.GetInt32("id_firma_rol"),
                    nombre = rd.GetString("nombre"),
                    default_nombre_firmante = rd.IsDBNull(rd.GetOrdinal("default_nombre_firmante"))
                                                ? null : rd.GetString("default_nombre_firmante"),
                    activo = rd.GetBoolean("activo"),
                    orden = rd.GetInt32("orden")
                });
            }
            return list;
        }




        public async Task<List<SocioFirma>> ListarFirmasAsync(long idEstudio)
        {
            const string sql = @"
SELECT f.id_firma, f.id_estudio, f.id_firma_rol, r.nombre AS rol_nombre,
       f.nombre_firmante, f.ruta_imagen, f.firmado_en, f.creado_por
FROM socio_firma f
JOIN firma_rol r ON r.id_firma_rol=f.id_firma_rol
WHERE f.id_estudio=@id
ORDER BY r.orden, f.firmado_en DESC;";
            var list = new List<SocioFirma>();
            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();
            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id", idEstudio);
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(new SocioFirma
                {
                    IdFirma = rd.GetInt64("id_firma"),
                    IdEstudio = rd.GetInt64("id_estudio"),
                    IdFirmaRol = rd.GetInt32("id_firma_rol"),
                    RolNombre = rd.GetString("rol_nombre"),
                    NombreFirmante = rd.IsDBNull("nombre_firmante") ? null : rd.GetString("nombre_firmante"),
                    RutaImagen = rd.GetString("ruta_imagen"),
                    FirmadoEn = rd.GetDateTime("firmado_en"),
                    CreadoPor = rd.IsDBNull("creado_por") ? (int?)null : rd.GetInt32("creado_por")
                });
            }
            return list;
        }

        public async Task<long> GuardarFirmaAsync(
     long idEstudio, FirmaCreate dto, Stream imagenStream, string fileName, string? contentType, int? userId)
        {
            if (imagenStream == null || imagenStream.Length == 0)
                throw new InvalidOperationException("Imagen de firma vacía.");

            var u = GetUploadsCfg(_cfg);
            var ext = GetExt(fileName);
            var permitidas = u.AllowedExt.Count > 0 ? u.AllowedExt : new HashSet<string>(new[] { "png", "jpg", "jpeg" });
            if (!permitidas.Contains(ext))
                throw new InvalidOperationException($"Extensión de firma no permitida: .{ext}");
            if (imagenStream.Length > u.MaxBytes)
                throw new InvalidOperationException("La imagen de firma excede el tamaño permitido.");

            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();
            using var tx = await cn.BeginTransactionAsync();

            var dir = BuildPhysicalDir(u, idEstudio);
            var newName = Path.GetFileName(await SaveToDiskAsync(dir, fileName, imagenStream));
            var webPath = BuildWebPath(u, idEstudio, newName);

            const string upsert = @"
INSERT INTO socio_firma (id_estudio, id_firma_rol, nombre_firmante, ruta_imagen, creado_por)
VALUES(@id,@rol,@nombre,@ruta,@user)
ON DUPLICATE KEY UPDATE
  nombre_firmante = VALUES(nombre_firmante),
  ruta_imagen     = VALUES(ruta_imagen),
  firmado_en      = CURRENT_TIMESTAMP,
  creado_por      = VALUES(creado_por);
SELECT id_firma FROM socio_firma WHERE id_estudio=@id AND id_firma_rol=@rol LIMIT 1;";

            using (var cmd = new MySqlCommand(upsert, cn, (MySqlTransaction)tx))
            {
                cmd.Parameters.AddWithValue("@id", idEstudio);
                cmd.Parameters.AddWithValue("@rol", dto.IdFirmaRol);
                cmd.Parameters.AddWithValue("@nombre", (object?)dto.NombreFirmante ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ruta", webPath);
                cmd.Parameters.AddWithValue("@user", (object?)userId ?? DBNull.Value);
                var id = Convert.ToInt64(await cmd.ExecuteScalarAsync());

                var cuenta = await GetCuentaPorEstudioAsync(cn, (MySqlTransaction)tx, idEstudio);
                await RegistrarBitacoraAsync(cn, (MySqlTransaction)tx, DateTime.Now,
                    "Estudio Firma Guardada", cuenta, userId, $"Rol:{dto.IdFirmaRol}", webPath);

                await tx.CommitAsync();
                return id;
            }
        }




        public async Task<int> EliminarFirmaAsync(long idFirma, int? userId)
        {
            using var cn = new MySqlConnection(_cs);
            await cn.OpenAsync();
            using var tx = await cn.BeginTransactionAsync();

            // Traemos estudio y ruta para log/borrado físico
            const string sel = @"SELECT id_estudio, ruta_imagen FROM socio_firma WHERE id_firma=@id;";
            long idEstudio = 0; string? ruta = null;
            using (var s = new MySqlCommand(sel, cn, (MySqlTransaction)tx))
            {
                s.Parameters.AddWithValue("@id", idFirma);
                using var rd = await s.ExecuteReaderAsync();
                if (await rd.ReadAsync())
                {
                    idEstudio = rd.GetInt64("id_estudio");
                    ruta = rd.IsDBNull("ruta_imagen") ? null : rd.GetString("ruta_imagen");
                }
            }
            if (idEstudio == 0) { await tx.RollbackAsync(); return 0; }

            const string del = @"DELETE FROM socio_firma WHERE id_firma=@id LIMIT 1;";
            using (var d = new MySqlCommand(del, cn, (MySqlTransaction)tx))
            {
                d.Parameters.AddWithValue("@id", idFirma);
                var rows = await d.ExecuteNonQueryAsync();

                var cuenta = await GetCuentaPorEstudioAsync(cn, (MySqlTransaction)tx, idEstudio);
                await RegistrarBitacoraAsync(cn, (MySqlTransaction)tx, DateTime.Now,
                    "Estudio Firma Eliminada", cuenta, userId, ruta, null);

                await tx.CommitAsync();

                // Borrado físico
                try
                {
                    if (!string.IsNullOrWhiteSpace(ruta) && ruta.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
                    {
                        var ucfg = GetUploadsCfg(_cfg);
                        var physical = Path.Combine(ucfg.BasePath, ruta.Replace("/uploads/", "").Replace("/", Path.DirectorySeparatorChar.ToString()));
                        if (File.Exists(physical)) File.Delete(physical);
                    }
                }
                catch { /* ignore */ }

                return rows;
            }
        }




    }
}
