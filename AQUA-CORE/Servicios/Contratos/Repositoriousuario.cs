using MySqlConnector;
using AQUA_CORE.Models.Padron;
using Microsoft.AspNetCore.Mvc.Rendering;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using AQUA_CORE.Models;
using AQUA_CORE.ViewsModels;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioUsuario
    {
            Task<bool> Suspender(int IDUsuario);
            Task<bool> Activar(int IDUsuario);
            Task<bool> Quitar(int id);
            Task<bool> BajaTemporal(int Id);
            Task<bool> Baja(int Id);
            Task<bool> Acti(int id, int Cuenta, string MOTIVO);
            Task<bool> Cambiotarifa(int IDUsuario, int tarifanueva);
            Task<bool> EliminarUsuario(int idUsuario);

            Task<Usuario> ObtenerUsuarioPorId(int idUsuario);

          Task<Usuario> ObtenerDetalleAsync(int idUsuario);

          Task<Usuario> CrearUsuario(Usuario usuario);
            Task<Usuario> ActualizarUsuario(Usuario usuario);

            Task<IEnumerable<Usuario>> ObtenerListado();
            Task<IEnumerable<VUsuario>> ObtenerListadov();
            Task<IEnumerable<VUsuario>> ObtenerListadovxnombre(string nombre);
            Task<List<VUsuario>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal);
         
            Task<List<VUsuario>> ObtenerListadoBaja(DateTime fechainicio, DateTime fechafinal);

            Task PedirNom(int Id, string Nombre);
            Task CambiodeTarifa(int Id, string Tarifaactual, string TarifaNueva);
            Task Descuento(int Id, int Iddescuento);
            Task cammedidor(int Id, string numeromedidor, string marcamedidor);
            Task AsignarUbicacionAsync(Usuario objUsuario);

            Task<byte[]> ObtenerLogotipoEmpresaAsync();
            Task<string> ObtenerNombreEmpresaAsync();

            Task<int> ObtenerTotalUsuarios();
            Task<List<graficausuarios>> ObtenerDatosGrafica();
            Task<List<graficausuarios>> ObtenerDatosTablaAsync();
        Task InsertarPagoAsync(pago_en_linea pago);
        Task<VUsuario> ObtenerDetalleVAsync(int idUsuario);
        Task<VUsuario> ObtenerDetalleVporcuentaAsync(int cuenta);
        Task<pago_en_linea> ObtenerDetallePL(int cuenta);
        Task EliminarTodosPagosAsync();
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<VUsuario> listaUsuarios, string nombreEmpresa);
        }
    



public class RepositorioUsuario : IRepositorioUsuario
    {
        private readonly string connectionString;

        public RepositorioUsuario(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task EliminarTodosPagosAsync()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string deleteQuery = "DELETE FROM pago_en_linea";

                    using (var command = new MySqlCommand(deleteQuery, connection))
                    {
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar registros de pago_en_linea: {ex.Message}");
                throw;
            }
        }

        public async Task InsertarPagoAsync(pago_en_linea pago)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = @"INSERT INTO pago_en_linea (cuenta, nombre, direccion, total) 
                                       VALUES (@cuenta, @nombre, @direccion, @total)";

                    using (var command = new MySqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@cuenta", pago.cuenta);
                        command.Parameters.AddWithValue("@nombre", pago.nombre);
                        command.Parameters.AddWithValue("@direccion", pago.direccion);
                        command.Parameters.AddWithValue("@total", pago.total);
                        
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al insertar el pago: {ex.Message}");
                throw;
            }
        }


        public async Task<bool> Suspender(int IDUsuario)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE usuario SET IDEstadotoma = 53 WHERE IDUsuario = @IDUsuario";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDUsuario", IDUsuario);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }

                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }

        public async Task<bool> Activar(int IDUsuario)
                  {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE usuario SET IDEstadotoma = 1 WHERE IDUsuario = @IDUsuario";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDUsuario", IDUsuario);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }

        public async Task<IEnumerable<Usuario>> ObtenerListado()
        {
            List<Usuario> listado = new List<Usuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var objUsuario = new Usuario
                            {
                                IDUsuario = reader.GetInt32("IDUsuario"),
                                Cuenta = reader.GetInt32("cuenta"),
                                Nombre = reader.IsDBNull(reader.GetOrdinal("NOMBRE")) ? null : reader.GetString("NOMBRE"),
                                IDCalle = reader.GetInt32("IDCalle"),
                                IDColonia = reader.GetInt32("IDColonia"),
                                IDComunidad = reader.GetInt32("IDComunidad"),
                                IDMunicipio = reader.GetInt32("IDMunicipio"),
                                IDEstado = reader.GetInt32("IDEstado"),
                                IDPais = reader.GetInt32("IDPais"),
                                IDGiro = reader.GetInt32("IDGiro"),
                                IDTarifa = reader.GetInt32("IDTarifa"),
                                Cp = reader.IsDBNull(reader.GetOrdinal("Cp")) ? null : reader.GetString("Cp"),
                                Numext = reader.IsDBNull(reader.GetOrdinal("Numext")) ? null : reader.GetString("Numext"),
                                Numint = reader.IsDBNull(reader.GetOrdinal("Numint")) ? null : reader.GetString("Numint"),
                                Referencias = reader.IsDBNull(reader.GetOrdinal("referencias")) ? null : reader.GetString("referencias"),
                                Telefono = reader.IsDBNull(reader.GetOrdinal("Telefono")) ? null : reader.GetString("Telefono"),
                                Telefono2 = reader.IsDBNull(reader.GetOrdinal("Telefono2")) ? null : reader.GetString("Telefono2"),
                                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
                                Password = reader.IsDBNull(reader.GetOrdinal("password")) ? null : reader.GetString("password"),
                                Pregsect = reader.IsDBNull(reader.GetOrdinal("pregsect")) ? null : reader.GetString("pregsect"),
                                Ressect = reader.IsDBNull(reader.GetOrdinal("ressect")) ? null : reader.GetString("ressect"),
                                IDUser = reader.IsDBNull(reader.GetOrdinal("IDUser")) ? null : reader.GetString("IDUser"),
                                Numlec = reader.GetInt32("numlec"),
                                IDRegion = reader.GetInt32("IDRegion"),
                                IDRuta = reader.GetInt32("IDRuta"),
                                Manzana = reader.GetInt32("Manzana"),
                                Lote = reader.GetInt32("Lote"),
                                Ubicacion = reader.IsDBNull(reader.GetOrdinal("Ubicacion")) ? null : reader.GetString("Ubicacion"),
                                IDMatcalle = reader.GetInt32("IDMatcalle"),
                                IDMatbanqueta = reader.GetInt32("IDMatbanqueta"),
                                IDMattoma = reader.GetInt32("IDMattoma"),
                                AltoConsumidor = reader.GetBoolean("altoconsumidor"),
                                IDEstadotoma = reader.GetInt32("IDEstadotoma"),
                                Latitud = reader.GetDecimal("latitud"),
                                Longitud = reader.GetDecimal("longitud"),
                                Fecha = reader.GetDateTime("Fecha"),
                                FechaAlta = reader.GetDateTime("FechaAlta"),
                                IDUsuMed = reader.IsDBNull(reader.GetOrdinal("IDUsuMed")) ? null : reader.GetString("IDUsuMed"),
                                EstadoMedidor = reader.IsDBNull(reader.GetOrdinal("EstadoMedidor")) ? null : reader.GetString("EstadoMedidor"),
                                ID_Diametro = reader.GetInt32("ID_Diametro"),
                                IDTipoUsuario = reader.GetInt32("IDTipoUsuario"),
                                IDTipoContrato = reader.GetInt32("IDTipoContrato"),
                                IDEstadoPredio = reader.GetInt32("IDEstadoPredio"),
                                IDDescuento = reader.GetInt32("IDDescuento"),
                                IDFormaServicio = reader.GetInt32("IDFormaServicio"),
                                NoPeriodo = reader.GetInt32("NoPeriodo"),
                                Consumo = reader.GetInt32("Consumo"),
                                Rezago = reader.GetDecimal("Rezago"),
                                Alcantarillado = reader.GetDecimal("Alcantarillado"),
                                RezagoAlcantarillado = reader.GetDecimal("RezagoAlcantarillado"),
                                Saneamiento = reader.GetDecimal("Saneamiento"),
                                RezagoSaneamiento = reader.GetDecimal("RezagoSaneamiento"),
                                Otros = reader.GetDecimal("Otros"),
                                IVA = reader.GetDecimal("IVA"),
                                Total = reader.GetDecimal("Total"),
                                Periodo = reader.IsDBNull(reader.GetOrdinal("Periodo")) ? null : reader.GetString("Periodo")
                            };

                            listado.Add(objUsuario);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de usuarios: {ex.Message}");
            }

            return listado;
        }



        public async Task<IEnumerable<VUsuario>> ObtenerListadov()
        {
            List<VUsuario> listado = new List<VUsuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM vusuario limit 100"; // Reemplaza con el nombre de tu vista o tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                VUsuario usuario = new VUsuario();

                                usuario.IDUsuario = (int)reader["IDUsuario"];
                                usuario.Cuenta = (int)reader["cuenta"];
                                usuario.Nombre = reader["NOMBRE"] as string;
                                usuario.IDCalle = (int)reader["IDCalle"];
                                usuario.Calle = reader["calle"] as string;
                                usuario.IDColonia = (int)reader["IDColonia"];
                                usuario.NombreAsentamiento = reader["NombreAsentamiento"] as string;
                                usuario.IDComunidad = (int)reader["IDComunidad"];
                                usuario.Comunidad = reader["Comunidad"] as string;
                                usuario.IDMunicipio = (int)reader["IDMunicipio"];
                                usuario.Municipio = reader["Municipio"] as string;
                                usuario.IDEstado = (int)reader["IDEstado"];
                                usuario.Estado = reader["Estado"] as string;
                                usuario.IDPais = (int)reader["IDPais"];
                                usuario.Pais = reader["Pais"] as string;
                                usuario.Cp = reader["Cp"] as string;
                                usuario.NumExt = reader["numext"] as string;
                                usuario.NumInt = reader["numint"] as string;
                                usuario.Referencias = reader["referencias"] as string;
                                usuario.Telefono = reader["telefono"] as string;
                                usuario.Telefono2 = reader["TELEFONO2"] as string;
                                usuario.Email = reader["email"] as string;
                                usuario.Password = reader["password"] as string;
                                usuario.Pregsect = reader["pregsect"] as string;
                                usuario.Ressect = reader["ressect"] as string;
                                usuario.IDUser = reader["IDUser"] as string;
                                usuario.Numlec = (int)reader["numlec"];
                                usuario.IDGiro = (int)reader["IDGiro"];
                                usuario.Giro = reader["Giro"] as string;
                                usuario.IDTarifa = (int)reader["IDTarifa"];
                                usuario.Tarifa = reader["Tarifa"] as string;
                                usuario.IDEstadotoma = (int)reader["IDEstadotoma"];
                                usuario.EstadoToma = reader["EstadoToma"] as string;
                                usuario.Colorestado = reader["Colorestado"] as string;
                                usuario.Mostrar = (bool)reader["Mostrar"];
                                usuario.Region = reader["Region"] as string;
                                usuario.Ruta = reader["Ruta"] as string;
                                usuario.Manzana = (int)reader["Manzana"];
                                usuario.Lote = (int)reader["Lote"];
                                usuario.Ubicacion = reader["Ubicacion"] as string;
                                usuario.Latitud = (decimal)reader["latitud"];
                                usuario.Longitud = (decimal)reader["longitud"];
                                usuario.IDMatcalle = (int)reader["IDMatcalle"];
                                usuario.MatCalle = reader["MatCalle"] as string;
                                usuario.IDMatbanqueta = (int)reader["IDMatbanqueta"];
                                usuario.Banqueta = reader["Banqueta"] as string;
                                usuario.IDMattoma = (int)reader["IDMattoma"];
                                usuario.Toma = reader["Toma"] as string;
                                usuario.Fecha = (DateTime)reader["Fecha"];
                                usuario.Total = (decimal)reader["total"];


                                listado.Add(usuario);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return listado;
        }

        public async Task<List<VUsuario>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal)
        {
            List<VUsuario> listado = new List<VUsuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM vusuario where FechaAlta>=@fechainicio and Fecha<=@fechafinal"; // Reemplaza con el nombre de tu vista o tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {

                        selectCommand.Parameters.AddWithValue("@fechainicio", fechainicio);
                        selectCommand.Parameters.AddWithValue("@fechafinal", fechafinal);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {

                                VUsuario usuario = new VUsuario();

                                usuario.IDUsuario = (int)reader["IDUsuario"];
                                usuario.Cuenta = (int)reader["cuenta"];
                                usuario.Nombre = reader["NOMBRE"] as string;
                                usuario.IDCalle = (int)reader["IDCalle"];
                                usuario.Calle = reader["calle"] as string;
                                usuario.IDColonia = (int)reader["IDColonia"];
                                usuario.NombreAsentamiento = reader["NombreAsentamiento"] as string;
                                usuario.IDComunidad = (int)reader["IDComunidad"];
                                usuario.Comunidad = reader["Comunidad"] as string;
                                usuario.IDMunicipio = (int)reader["IDMunicipio"];
                                usuario.Municipio = reader["Municipio"] as string;
                                usuario.IDEstado = (int)reader["IDEstado"];
                                usuario.Estado = reader["Estado"] as string;
                                usuario.IDPais = (int)reader["IDPais"];
                                usuario.Pais = reader["Pais"] as string;
                                usuario.Cp = reader["Cp"] as string;
                                usuario.NumExt = reader["numext"] as string;
                                usuario.NumInt = reader["numint"] as string;
                                usuario.Referencias = reader["referencias"] as string;
                                usuario.Telefono = reader["telefono"] as string;
                                usuario.Telefono2 = reader["TELEFONO2"] as string;
                                usuario.Email = reader["email"] as string;
                                usuario.Password = reader["password"] as string;
                                usuario.Pregsect = reader["pregsect"] as string;
                                usuario.Ressect = reader["ressect"] as string;
                                usuario.IDUser = reader["IDUser"] as string;
                                usuario.Numlec = (int)reader["numlec"];
                                usuario.IDGiro = (int)reader["IDGiro"];
                                usuario.Giro = reader["Giro"] as string;
                                usuario.IDTarifa = (int)reader["IDTarifa"];
                                usuario.Tarifa = reader["Tarifa"] as string;
                                usuario.IDEstadotoma = (int)reader["IDEstadotoma"];
                                usuario.EstadoToma = reader["EstadoToma"] as string;
                                usuario.Colorestado = reader["Colorestado"] as string;
                                usuario.Mostrar = (bool)reader["Mostrar"];
                                usuario.Region = reader["Region"] as string;
                                usuario.Ruta = reader["Ruta"] as string;
                                usuario.Manzana = (int)reader["Manzana"];
                                usuario.Lote = (int)reader["Lote"];
                                usuario.Ubicacion = reader["Ubicacion"] as string;
                                usuario.Latitud = (decimal)reader["latitud"];
                                usuario.Longitud = (decimal)reader["longitud"];
                                usuario.IDMatcalle = (int)reader["IDMatcalle"];
                                usuario.MatCalle = reader["MatCalle"] as string;
                                usuario.IDMatbanqueta = (int)reader["IDMatbanqueta"];
                                usuario.Banqueta = reader["Banqueta"] as string;
                                usuario.IDMattoma = (int)reader["IDMattoma"];
                                usuario.Toma = reader["Toma"] as string;
                                usuario.Fecha = (DateTime)reader["Fecha"];
                                usuario.Total = (decimal)reader["total"];


                                listado.Add(usuario);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de usuarios: {ex.Message}");
            }



            return listado;
        }

        public async Task<IEnumerable<VUsuario>> ObtenerListadovxnombre(string nombre)
        {
            List<VUsuario> listado = new List<VUsuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM vusuario where NOMBRE like @nombre order by NOMBRE"; // Reemplaza con el nombre de tu vista o tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {

                        selectCommand.Parameters.AddWithValue("@nombre", "%" + nombre + "%");
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {

                                VUsuario usuario = new VUsuario();

                                usuario.IDUsuario = (int)reader["IDUsuario"];
                                usuario.Cuenta = (int)reader["cuenta"];
                                usuario.Nombre = reader["NOMBRE"] as string;
                                usuario.IDCalle = (int)reader["IDCalle"];
                                usuario.Calle = reader["calle"] as string;
                                usuario.IDColonia = (int)reader["IDColonia"];
                                usuario.NombreAsentamiento = reader["NombreAsentamiento"] as string;
                                usuario.IDComunidad = (int)reader["IDComunidad"];
                                usuario.Comunidad = reader["Comunidad"] as string;
                                usuario.IDMunicipio = (int)reader["IDMunicipio"];
                                usuario.Municipio = reader["Municipio"] as string;
                                usuario.IDEstado = (int)reader["IDEstado"];
                                usuario.Estado = reader["Estado"] as string;
                                usuario.IDPais = (int)reader["IDPais"];
                                usuario.Pais = reader["Pais"] as string;
                                usuario.Cp = reader["Cp"] as string;
                                usuario.NumExt = reader["numext"] as string;
                                usuario.NumInt = reader["numint"] as string;
                                usuario.Referencias = reader["referencias"] as string;
                                usuario.Telefono = reader["telefono"] as string;
                                usuario.Telefono2 = reader["TELEFONO2"] as string;
                                usuario.Email = reader["email"] as string;
                                usuario.Password = reader["password"] as string;
                                usuario.Pregsect = reader["pregsect"] as string;
                                usuario.Ressect = reader["ressect"] as string;
                                usuario.IDUser = reader["IDUser"] as string;
                                usuario.Numlec = (int)reader["numlec"];
                                usuario.IDGiro = (int)reader["IDGiro"];
                                usuario.Giro = reader["Giro"] as string;
                                usuario.IDTarifa = (int)reader["IDTarifa"];
                                usuario.Tarifa = reader["Tarifa"] as string;
                                usuario.IDEstadotoma = (int)reader["IDEstadotoma"];
                                usuario.EstadoToma = reader["EstadoToma"] as string;
                                usuario.Colorestado = reader["Colorestado"] as string;
                                usuario.Mostrar = (bool)reader["Mostrar"];
                                usuario.Region = reader["Region"] as string;
                                usuario.Ruta = reader["Ruta"] as string;
                                usuario.Manzana = (int)reader["Manzana"];
                                usuario.Lote = (int)reader["Lote"];
                                usuario.Ubicacion = reader["Ubicacion"] as string;
                                usuario.Latitud = (decimal)reader["latitud"];
                                usuario.Longitud = (decimal)reader["longitud"];
                                usuario.IDMatcalle = (int)reader["IDMatcalle"];
                                usuario.MatCalle = reader["MatCalle"] as string;
                                usuario.IDMatbanqueta = (int)reader["IDMatbanqueta"];
                                usuario.Banqueta = reader["Banqueta"] as string;
                                usuario.IDMattoma = (int)reader["IDMattoma"];
                                usuario.Toma = reader["Toma"] as string;
                                usuario.Fecha = (DateTime)reader["Fecha"];
                                usuario.Total = (decimal)reader["total"];


                                listado.Add(usuario);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de usuarios: {ex.Message}");
            }

            return listado;
        }



        public async Task<Usuario> ObtenerUsuarioPorId(int idUsuario)
        {
            Usuario usuario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = @"
                SELECT 
                    usuario.IDUsuario,
                    usuario.Cuenta,
                    usuario.Nombre,
                    usuario.IDCalle,
                    usuario.IDColonia,
                    usuario.IDComunidad,
                    usuario.IDMunicipio,
                    usuario.IDEstado,
                    usuario.IDPais,
                    usuario.Cp,
                    usuario.Numext,
                    usuario.Numint,
                    usuario.Referencias,
                    usuario.Telefono,
                    usuario.Telefono2,
                    usuario.Email,
                    usuario.Password,
                    usuario.Pregsect,
                    usuario.Ressect,
                    usuario.IDTipoUsuario,
                    usuario.Numlec,
                    usuario.IDRegion,
                    usuario.IDRuta,
                    usuario.Manzana,
                    usuario.Lote,
                    usuario.Ubicacion,
                    usuario.IDMatcalle,
                    usuario.IDMatbanqueta,
                    usuario.IDMattoma,
                    usuario.AltoConsumidor,
                    usuario.IDEstadotoma,
                    usuario.Latitud,
                    usuario.Longitud,
                    usuario.Fecha,
                    usuario.IDUsuMed,
                    usuario.EstadoMedidor,
                    usuario.ID_Diametro,
                    usuario.IDDescuento,
                    usuario.Total
                FROM certif24_core.usuario
                WHERE usuario.IDUsuario = @IdUsuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IdUsuario", idUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuario = new Usuario
                                {
                                    IDUsuario = reader.GetInt32("IDUsuario"),
                                    Cuenta = reader.GetInt32("Cuenta"),
                                    Nombre = reader.GetString("Nombre"),
                                    IDCalle = reader.GetInt32("IDCalle"),
                                    IDColonia = reader.GetInt32("IDColonia"),
                                    IDComunidad = reader.GetInt32("IDComunidad"),
                                    IDMunicipio = reader.GetInt32("IDMunicipio"),
                                    IDEstado = reader.GetInt32("IDEstado"),
                                    IDPais = reader.GetInt32("IDPais"),
                                    Cp = reader.IsDBNull(reader.GetOrdinal("Cp")) ? null : reader.GetString("Cp"),
                                    Numext = reader.IsDBNull(reader.GetOrdinal("Numext")) ? null : reader.GetString("Numext"),
                                    Numint = reader.IsDBNull(reader.GetOrdinal("Numint")) ? null : reader.GetString("Numint"),
                                    Referencias = reader.IsDBNull(reader.GetOrdinal("Referencias")) ? null : reader.GetString("Referencias"),
                                    Telefono = reader.IsDBNull(reader.GetOrdinal("Telefono")) ? null : reader.GetString("Telefono"),
                                    Telefono2 = reader.IsDBNull(reader.GetOrdinal("Telefono2")) ? null : reader.GetString("Telefono2"),
                                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString("Email"),
                                    Password = reader.IsDBNull(reader.GetOrdinal("Password")) ? null : reader.GetString("Password"),
                                    Pregsect = reader.IsDBNull(reader.GetOrdinal("Pregsect")) ? null : reader.GetString("Pregsect"),
                                    Ressect = reader.IsDBNull(reader.GetOrdinal("Ressect")) ? null : reader.GetString("Ressect"),
                                    IDTipoUsuario = reader.GetInt32("IDTipoUsuario"),
                                    Numlec = reader.GetInt32("Numlec"),
                                    IDRegion = reader.GetInt32("IDRegion"),
                                    IDRuta = reader.GetInt32("IDRuta"),
                                    Manzana = reader.GetInt32("Manzana"),
                                    Lote = reader.GetInt32("Lote"),
                                    Ubicacion = reader.IsDBNull(reader.GetOrdinal("Ubicacion")) ? null : reader.GetString("Ubicacion"),
                                    IDMatcalle = reader.GetInt32("IDMatcalle"),
                                    IDMatbanqueta = reader.GetInt32("IDMatbanqueta"),
                                    IDMattoma = reader.GetInt32("IDMattoma"),
                                    AltoConsumidor = reader.GetBoolean("AltoConsumidor"),
                                    IDEstadotoma = reader.GetInt32("IDEstadotoma"),
                                    Latitud = reader.GetDecimal("Latitud"),
                                    Longitud = reader.GetDecimal("Longitud"),
                                    Fecha = reader.GetDateTime("Fecha"),
                                    IDUsuMed = reader.IsDBNull(reader.GetOrdinal("IDUsuMed")) ? null : reader.GetString("IDUsuMed"),
                                    EstadoMedidor = reader.IsDBNull(reader.GetOrdinal("EstadoMedidor")) ? null : reader.GetString("EstadoMedidor"),
                                    ID_Diametro = reader.GetInt32("ID_Diametro"),
                                    IDDescuento = reader.GetInt32("IDDescuento"),
                                    Total = reader.GetDecimal("Total")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener usuario por ID: {ex.Message}");
            }

            return usuario;
        }


        public async Task<Usuario> ObtenerDetalleAsync(int idUsuario)
        {
            Usuario usuario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = @"
                SELECT 
                    usuario.IDUsuario,
                    usuario.Cuenta,
                    usuario.Nombre,
                    usuario.IDCalle,
                    usuario.IDColonia,
                    usuario.IDComunidad,
                    usuario.IDMunicipio,
                    usuario.IDEstado,
                    usuario.IDPais,
                    usuario.IDTarifa,
                    usuario.Cp,
                    usuario.Numext,
                    usuario.Numint,
                    usuario.Referencias,
                    usuario.Telefono,
                    usuario.Telefono2,
                    usuario.Email,
                    usuario.Password,
                    usuario.Pregsect,
                    usuario.Ressect,
                    usuario.IDTipoUsuario,
                    usuario.Numlec,
                    usuario.IDRegion,
                    usuario.IDRuta,
                    usuario.Manzana,
                    usuario.Lote,
                    usuario.Ubicacion,
                    usuario.IDMatcalle,
                    usuario.IDMatbanqueta,
                    usuario.IDMattoma,
                    usuario.AltoConsumidor,
                    usuario.IDEstadotoma,
                    usuario.Latitud,
                    usuario.Longitud,
                    usuario.Fecha,
                    usuario.IDUsuMed,
                    usuario.EstadoMedidor,
                    usuario.ID_Diametro,
                    usuario.IDDescuento,
                    usuario.Total
                FROM  usuario
                WHERE usuario.IDUsuario = @IdUsuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IdUsuario", idUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuario = new Usuario
                                {
                                    IDUsuario = reader.GetInt32("IDUsuario"),
                                    Cuenta = reader.GetInt32("Cuenta"),
                                    Nombre = reader.GetString("Nombre"),
                                    IDCalle = reader.GetInt32("IDCalle"),
                                    IDColonia = reader.GetInt32("IDColonia"),
                                    IDComunidad = reader.GetInt32("IDComunidad"),
                                    IDMunicipio = reader.GetInt32("IDMunicipio"),
                                    IDEstado = reader.GetInt32("IDEstado"),
                                    IDPais = reader.GetInt32("IDPais"),
                                    IDTarifa = reader.GetInt32("IDTarifa"),
                                    Cp = reader.IsDBNull(reader.GetOrdinal("Cp")) ? null : reader.GetString("Cp"),
                                    Numext = reader.IsDBNull(reader.GetOrdinal("Numext")) ? null : reader.GetString("Numext"),
                                    Numint = reader.IsDBNull(reader.GetOrdinal("Numint")) ? null : reader.GetString("Numint"),
                                    Referencias = reader.IsDBNull(reader.GetOrdinal("Referencias")) ? null : reader.GetString("Referencias"),
                                    Telefono = reader.IsDBNull(reader.GetOrdinal("Telefono")) ? null : reader.GetString("Telefono"),
                                    Telefono2 = reader.IsDBNull(reader.GetOrdinal("Telefono2")) ? null : reader.GetString("Telefono2"),
                                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString("Email"),
                                    Password = reader.IsDBNull(reader.GetOrdinal("Password")) ? null : reader.GetString("Password"),
                                    Pregsect = reader.IsDBNull(reader.GetOrdinal("Pregsect")) ? null : reader.GetString("Pregsect"),
                                    Ressect = reader.IsDBNull(reader.GetOrdinal("Ressect")) ? null : reader.GetString("Ressect"),
                                    IDTipoUsuario = reader.GetInt32("IDTipoUsuario"),
                                    Numlec = reader.GetInt32("Numlec"),
                                    IDRegion = reader.GetInt32("IDRegion"),
                                    IDRuta = reader.GetInt32("IDRuta"),
                                    Manzana = reader.GetInt32("Manzana"),
                                    Lote = reader.GetInt32("Lote"),
                                    Ubicacion = reader.IsDBNull(reader.GetOrdinal("Ubicacion")) ? null : reader.GetString("Ubicacion"),
                                    IDMatcalle = reader.GetInt32("IDMatcalle"),
                                    IDMatbanqueta = reader.GetInt32("IDMatbanqueta"),
                                    IDMattoma = reader.GetInt32("IDMattoma"),
                                    AltoConsumidor = reader.GetBoolean("AltoConsumidor"),
                                    IDEstadotoma = reader.GetInt32("IDEstadotoma"),
                                    Latitud = reader.GetDecimal("Latitud"),
                                    Longitud = reader.GetDecimal("Longitud"),
                                    Fecha = reader.GetDateTime("Fecha"),
                                    IDUsuMed = reader.IsDBNull(reader.GetOrdinal("IDUsuMed")) ? null : reader.GetString("IDUsuMed"),
                                    EstadoMedidor = reader.IsDBNull(reader.GetOrdinal("EstadoMedidor")) ? null : reader.GetString("EstadoMedidor"),
                                    ID_Diametro = reader.GetInt32("ID_Diametro"),
                                    IDDescuento = reader.GetInt32("IDDescuento"),
                                    Total = reader.GetDecimal("Total")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener usuario por ID: {ex.Message}");
            }

            return usuario;
        }


        public async Task PedirNom(int Id, string Nombre)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE usuario SET  NOMBRE = @NOMBRE " +
                                         "WHERE IDUsuario = @ID";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@ID", Id);

                        updateCommand.Parameters.AddWithValue("@NOMBRE", Nombre);


                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar el usuario: {ex.Message}");
            }
        }

        public async Task CambiodeTarifa(int Id, string Tarifaactual, string TarifaNueva)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {

                    await connection.OpenAsync();


                    string updateQuery = "UPDATE usuario SET Tarifa = @TarifaNueva " +
                                         "WHERE IDUsuario = @ID AND Tarifa = @Tarifaactual";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@ID", Id);
                        updateCommand.Parameters.AddWithValue("@TarifaNueva", TarifaNueva);
                        updateCommand.Parameters.AddWithValue("@Tarifaactual", Tarifaactual);


                        int rowsAffected = await updateCommand.ExecuteNonQueryAsync();


                        if (rowsAffected == 0)
                        {
                            Console.WriteLine("No se encontró un usuario con la tarifa actual especificada.");
                        }
                        else
                        {
                            Console.WriteLine("La tarifa fue actualizada correctamente.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar la tarifa: {ex.Message}");
            }
        }

        public async Task Descuento(int Id, int Iddescuento)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {

                    await connection.OpenAsync();


                    string updateQuery = "UPDATE usuario SET Iddescuento = @Iddescuento " +
                                         "WHERE IDUsuario = @ID ";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@ID", Id);
                        updateCommand.Parameters.AddWithValue("@Iddescuento", Iddescuento);


                        int rowsAffected = await updateCommand.ExecuteNonQueryAsync();


                        if (rowsAffected == 0)
                        {
                            Console.WriteLine("No se encontró un usuario con la tarifa actual especificada.");
                        }
                        else
                        {
                            Console.WriteLine("La tarifa fue actualizada correctamente.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar la tarifa: {ex.Message}");
            }

        }


        public async Task<bool> Quitar(int id)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE usuario SET IDEstadotoma = 5 WHERE IDUsuario = @IDUsuario";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDUsuario", id);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }



        public async Task cammedidor(int Id, string numeromedidor, string marcamedidor)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE usuario SET  numeromedidor = @NOMBRE " +
                                         "WHERE IDUsuario = @ID";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@ID", Id);

                        updateCommand.Parameters.AddWithValue("@NOMBRE", numeromedidor);

                        updateCommand.Parameters.AddWithValue("@marca", marcamedidor);


                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar el usuario: {ex.Message}");
            }
        }


        public async Task AsignarUbicacionAsync(Usuario objUsuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE usuario SET IDRegion = @IDRegion, IDRuta = @IDRuta, Manzana = @Manzana, Lote = @Lote, Ubicacion = @Ubicacion  WHERE IDUsuario = @IDUsuario";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDUsuario", objUsuario.IDUsuario);
                        updateCommand.Parameters.AddWithValue("@IDRegion", objUsuario.IDRegion);
                        updateCommand.Parameters.AddWithValue("@IDRuta", objUsuario.IDRuta);
                        updateCommand.Parameters.AddWithValue("@Manzana", objUsuario.Manzana);
                        updateCommand.Parameters.AddWithValue("@Lote", objUsuario.Lote);
                        updateCommand.Parameters.AddWithValue("@Ubicacion", objUsuario.Ubicacion);



                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar el usuario: {ex.Message}");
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



        public async Task<bool> BajaTemporal(int Id)
        {

            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE usuario SET IDEstadotoma = 2 WHERE IDUsuario = @IDUsuario";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDUsuario", Id);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }


        public async Task<bool> Baja(int Id)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE usuario SET IDEstadotoma = 7 WHERE IDUsuario = @IDUsuario";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDUsuario", Id);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }


        public async Task<bool> Acti(int id, int Cuenta, string MOTIVO)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE usuario SET IDEstadotoma = 1 WHERE IDUsuario = @IDUsuario";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDUsuario", id);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }

        public async Task<bool> Cambiotarifa(int IDUsuario, int tarifanueva)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE usuario SET IDTarifa = @tarifa WHERE IDUsuario = @IDUsuario";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDUsuario", IDUsuario);
                        updateCommand.Parameters.AddWithValue("@tarifa", tarifanueva);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }

        public async Task<List<graficausuarios>> ObtenerDatosGrafica()
        {

            List<graficausuarios> listado = new List<graficausuarios>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM composiciontcuota";


                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                graficausuarios usuario = new graficausuarios
                                {


                                    Descripcion = reader["Descripcion"] as string,
                                    CUOTA = reader["CUOTA"] as string,
                                    cuantos = Convert.ToInt32(reader["cuantos"])



                                };

                                listado.Add(usuario);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado: {ex.Message}");
            }

            return listado;
        }

        public async Task<int> ObtenerTotalUsuarios()
        {
            int total = 0;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT COUNT(*) FROM usuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        total = Convert.ToInt32(await selectCommand.ExecuteScalarAsync());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el total de usuarios: {ex.Message}");
            }

            return total;
        }

        public async Task<List<graficausuarios>> ObtenerDatosTablaAsync()
        {
            var datosTabla = new List<graficausuarios>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM vcomposiciontcuota";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var dato = new graficausuarios
                                {
                                    Descripcion = reader["Descripcion"] as string,
                                    CUOTA = reader["CUOTA"] as string,
                                    cuantos = (long)reader["cuantos"]
                                };

                                datosTabla.Add(dato);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener los datos de la tabla: {ex.Message}");
            }

            return datosTabla;
        }

        public async Task<List<VUsuario>> ObtenerListadoBaja(DateTime fechainicio, DateTime fechafinal)
        {

            List<VUsuario> listado = new List<VUsuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "select usuario.* from usuario inner join bitacora on usuario.cuenta = bitacora.cuenta and  bitacora.concepto like '%ahora: baja%'  and bitacora.fecha between @fechainicio and @fechafinal order by bitacora.fecha desc";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@fechainicio", fechainicio);
                        selectCommand.Parameters.AddWithValue("@fechafinal", fechafinal);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {


                                VUsuario usuario = new VUsuario();

                                usuario.IDUsuario = (int)reader["IDUsuario"];
                                usuario.Cuenta = (int)reader["cuenta"];
                                usuario.Nombre = reader["NOMBRE"] as string;
                                usuario.IDCalle = (int)reader["IDCalle"];
                                usuario.Calle = reader["calle"] as string;
                                usuario.IDColonia = (int)reader["IDColonia"];
                                usuario.NombreAsentamiento = reader["NombreAsentamiento"] as string;
                                usuario.IDComunidad = (int)reader["IDComunidad"];
                                usuario.Comunidad = reader["Comunidad"] as string;
                                usuario.IDMunicipio = (int)reader["IDMunicipio"];
                                usuario.Municipio = reader["Municipio"] as string;
                                usuario.IDEstado = (int)reader["IDEstado"];
                                usuario.Estado = reader["Estado"] as string;
                                usuario.IDPais = (int)reader["IDPais"];
                                usuario.Pais = reader["Pais"] as string;
                                usuario.Cp = reader["Cp"] as string;
                                usuario.NumExt = reader["numext"] as string;
                                usuario.NumInt = reader["numint"] as string;
                                usuario.Referencias = reader["referencias"] as string;
                                usuario.Telefono = reader["telefono"] as string;
                                usuario.Telefono2 = reader["TELEFONO2"] as string;
                                usuario.Email = reader["email"] as string;
                                usuario.Password = reader["password"] as string;
                                usuario.Pregsect = reader["pregsect"] as string;
                                usuario.Ressect = reader["ressect"] as string;
                                usuario.IDUser = reader["IDUser"] as string;
                                usuario.Numlec = (int)reader["numlec"];
                                usuario.IDGiro = (int)reader["IDGiro"];
                                usuario.Giro = reader["Giro"] as string;
                                usuario.IDTarifa = (int)reader["IDTarifa"];
                                usuario.Tarifa = reader["Tarifa"] as string;
                                usuario.IDEstadotoma = (int)reader["IDEstadotoma"];
                                usuario.EstadoToma = reader["EstadoToma"] as string;
                                usuario.Colorestado = reader["Colorestado"] as string;
                                usuario.Mostrar = (bool)reader["Mostrar"];
                                usuario.Region = reader["Region"] as string;
                                usuario.Ruta = reader["Ruta"] as string;
                                usuario.Manzana = (int)reader["Manzana"];
                                usuario.Lote = (int)reader["Lote"];
                                usuario.Ubicacion = reader["Ubicacion"] as string;
                                usuario.Latitud = (decimal)reader["latitud"];
                                usuario.Longitud = (decimal)reader["longitud"];
                                usuario.IDMatcalle = (int)reader["IDMatcalle"];
                                usuario.MatCalle = reader["MatCalle"] as string;
                                usuario.IDMatbanqueta = (int)reader["IDMatbanqueta"];
                                usuario.Banqueta = reader["Banqueta"] as string;
                                usuario.IDMattoma = (int)reader["IDMattoma"];
                                usuario.Toma = reader["Toma"] as string;
                                usuario.Fecha = (DateTime)reader["Fecha"];
                                usuario.Total = (decimal)reader["total"];
                            
                                listado.Add(usuario);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de usuarios: {ex.Message}");
            }



            return listado;
        }




        public async Task<Usuario> CrearUsuario(Usuario usuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = @"
                INSERT INTO usuario (Cuenta, Nombre, IDCalle, IDColonia, IDComunidad, IDMunicipio, IDEstado, IDPais, Cp, 
                                    Numext, Numint, Referencias, Telefono, Telefono2, Email, Password, Pregsect, Ressect, 
                                    IDTipoUsuario, Numlec, IDRegion, IDRuta, Manzana, Lote, Ubicacion, IDMatcalle, IDMatbanqueta, 
                                    IDMattoma, AltoConsumidor, IDEstadotoma, Latitud, Longitud, Fecha, IDUsuMed, EstadoMedidor, 
                                    ID_Diametro, IDDescuento, Total) 
                VALUES (@Cuenta, @Nombre, @IDCalle, @IDColonia, @IDComunidad, @IDMunicipio, @IDEstado, @IDPais, @Cp, 
                        @Numext, @Numint, @Referencias, @Telefono, @Telefono2, @Email, @Password, @Pregsect, @Ressect, 
                        @IDTipoUsuario, @Numlec, @IDRegion, @IDRuta, @Manzana, @Lote, @Ubicacion, @IDMatcalle, @IDMatbanqueta, 
                        @IDMattoma, @AltoConsumidor, @IDEstadotoma, @Latitud, @Longitud, @Fecha, @IDUsuMed, @EstadoMedidor, 
                        @ID_Diametro, @IDDescuento, @Total)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Cuenta", usuario.Cuenta);
                        insertCommand.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                        insertCommand.Parameters.AddWithValue("@IDCalle", usuario.IDCalle);
                        insertCommand.Parameters.AddWithValue("@IDColonia", usuario.IDColonia);
                        insertCommand.Parameters.AddWithValue("@IDComunidad", usuario.IDComunidad);
                        insertCommand.Parameters.AddWithValue("@IDMunicipio", usuario.IDMunicipio);
                        insertCommand.Parameters.AddWithValue("@IDEstado", usuario.IDEstado);
                        insertCommand.Parameters.AddWithValue("@IDPais", usuario.IDPais);
                        insertCommand.Parameters.AddWithValue("@Cp", usuario.Cp ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Numext", usuario.Numext ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Numint", usuario.Numint ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Referencias", usuario.Referencias ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Telefono", usuario.Telefono ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Telefono2", usuario.Telefono2 ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Email", usuario.Email ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Password", usuario.Password ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Pregsect", usuario.Pregsect ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Ressect", usuario.Ressect ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@IDTipoUsuario", usuario.IDTipoUsuario);
                        insertCommand.Parameters.AddWithValue("@Numlec", usuario.Numlec);
                        insertCommand.Parameters.AddWithValue("@IDRegion", usuario.IDRegion);
                        insertCommand.Parameters.AddWithValue("@IDRuta", usuario.IDRuta);
                        insertCommand.Parameters.AddWithValue("@Manzana", usuario.Manzana);
                        insertCommand.Parameters.AddWithValue("@Lote", usuario.Lote);
                        insertCommand.Parameters.AddWithValue("@Ubicacion", usuario.Ubicacion ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@IDMatcalle", usuario.IDMatcalle);
                        insertCommand.Parameters.AddWithValue("@IDMatbanqueta", usuario.IDMatbanqueta);
                        insertCommand.Parameters.AddWithValue("@IDMattoma", usuario.IDMattoma);
                        insertCommand.Parameters.AddWithValue("@AltoConsumidor", usuario.AltoConsumidor);
                        insertCommand.Parameters.AddWithValue("@IDEstadotoma", usuario.IDEstadotoma);
                        insertCommand.Parameters.AddWithValue("@Latitud", usuario.Latitud);
                        insertCommand.Parameters.AddWithValue("@Longitud", usuario.Longitud);
                        insertCommand.Parameters.AddWithValue("@Fecha", usuario.Fecha);
                        insertCommand.Parameters.AddWithValue("@IDUsuMed", usuario.IDUsuMed ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@EstadoMedidor", usuario.EstadoMedidor ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@ID_Diametro", usuario.ID_Diametro);
                        insertCommand.Parameters.AddWithValue("@IDDescuento", usuario.IDDescuento);
                        insertCommand.Parameters.AddWithValue("@Total", 0);

                        await insertCommand.ExecuteNonQueryAsync();

                        usuario.IDUsuario = Convert.ToInt32(insertCommand.LastInsertedId); // Obtener el ID generado
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear usuario: {ex.Message}");
            }

            return usuario;
        }


        public async Task<Usuario> ActualizarUsuario(Usuario usuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"
                UPDATE usuario 
                SET Cuenta = @Cuenta, Nombre = @Nombre, IDCalle = @IDCalle, IDColonia = @IDColonia, 
                    IDComunidad = @IDComunidad, IDMunicipio = @IDMunicipio, IDEstado = @IDEstado, IDPais = @IDPais, 
                    Cp = @Cp, Numext = @Numext, Numint = @Numint, Referencias = @Referencias, Telefono = @Telefono, 
                    Telefono2 = @Telefono2, Email = @Email, Password = @Password, Pregsect = @Pregsect, Ressect = @Ressect, 
                    IDTipoUsuario = @IDTipoUsuario, Numlec = @Numlec, IDRegion = @IDRegion, IDRuta = @IDRuta, Manzana = @Manzana, 
                    Lote = @Lote, Ubicacion = @Ubicacion, IDMatcalle = @IDMatcalle, IDMatbanqueta = @IDMatbanqueta, 
                    IDMattoma = @IDMattoma, AltoConsumidor = @AltoConsumidor, IDEstadotoma = @IDEstadotoma, 
                    Latitud = @Latitud, Longitud = @Longitud, Fecha = @Fecha, IDUsuMed = @IDUsuMed, EstadoMedidor = @EstadoMedidor, 
                    ID_Diametro = @ID_Diametro, IDDescuento = @IDDescuento, Total = @Total
                WHERE IDUsuario = @IDUsuario";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Cuenta", usuario.Cuenta);
                        updateCommand.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                        updateCommand.Parameters.AddWithValue("@IDCalle", usuario.IDCalle);
                        updateCommand.Parameters.AddWithValue("@IDColonia", usuario.IDColonia);
                        updateCommand.Parameters.AddWithValue("@IDComunidad", usuario.IDComunidad);
                        updateCommand.Parameters.AddWithValue("@IDMunicipio", usuario.IDMunicipio);
                        updateCommand.Parameters.AddWithValue("@IDEstado", usuario.IDEstado);
                        updateCommand.Parameters.AddWithValue("@IDPais", usuario.IDPais);
                        updateCommand.Parameters.AddWithValue("@Cp", usuario.Cp ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@Numext", usuario.Numext ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@Numint", usuario.Numint ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@Referencias", usuario.Referencias ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@Telefono", usuario.Telefono ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@Telefono2", usuario.Telefono2 ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@Email", usuario.Email ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@Password", usuario.Password ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@Pregsect", usuario.Pregsect ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@Ressect", usuario.Ressect ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@IDTipoUsuario", usuario.IDTipoUsuario);
                        updateCommand.Parameters.AddWithValue("@Numlec", usuario.Numlec);
                        updateCommand.Parameters.AddWithValue("@IDRegion", usuario.IDRegion);
                        updateCommand.Parameters.AddWithValue("@IDRuta", usuario.IDRuta);
                        updateCommand.Parameters.AddWithValue("@Manzana", usuario.Manzana);
                        updateCommand.Parameters.AddWithValue("@Lote", usuario.Lote);
                        updateCommand.Parameters.AddWithValue("@Ubicacion", usuario.Ubicacion ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@IDMatcalle", usuario.IDMatcalle);
                        updateCommand.Parameters.AddWithValue("@IDMatbanqueta", usuario.IDMatbanqueta);
                        updateCommand.Parameters.AddWithValue("@IDMattoma", usuario.IDMattoma);
                        updateCommand.Parameters.AddWithValue("@AltoConsumidor", usuario.AltoConsumidor);
                        updateCommand.Parameters.AddWithValue("@IDEstadotoma", usuario.IDEstadotoma);
                        updateCommand.Parameters.AddWithValue("@Latitud", usuario.Latitud);
                        updateCommand.Parameters.AddWithValue("@Longitud", usuario.Longitud);
                        updateCommand.Parameters.AddWithValue("@Fecha", usuario.Fecha);
                        updateCommand.Parameters.AddWithValue("@IDUsuMed", usuario.IDUsuMed ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@EstadoMedidor", usuario.EstadoMedidor ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@ID_Diametro", usuario.ID_Diametro);
                        updateCommand.Parameters.AddWithValue("@IDDescuento", usuario.IDDescuento);
                        updateCommand.Parameters.AddWithValue("@Total", usuario.Total);
                        updateCommand.Parameters.AddWithValue("@IDUsuario", usuario.IDUsuario); // Clave primaria

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar usuario: {ex.Message}");
            }

            return usuario;
        }


        
        public async Task<bool> EliminarUsuario(int idUsuario)
        {
            bool eliminado = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM Usuario WHERE Idusuario = @IdUsuario";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@IdUsuario", idUsuario);
                        var result = await deleteCommand.ExecuteNonQueryAsync();
                        eliminado = result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar usuario: {ex.Message}");
            }

            return eliminado;
        }



         public async Task<VUsuario> ObtenerDetalleVAsync(int idUsuario)
        {
            VUsuario vUsuario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = @"
                SELECT 
                    IDUsuario, Cuenta, Nombre, IDCalle, IDColonia, NombreAsentamiento, IDComunidad, Comunidad,
                    IDMunicipio, Municipio, IDEstado, Estado, IDPais, Pais, Cp, Numext, Numint, Referencias,
                    Telefono, Telefono2, Email, Password, Pregsect, Ressect, IDUser, Numlec, Total
                FROM vusuario
                WHERE IDUsuario = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", idUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                vUsuario = new VUsuario
                                {
                                    IDUsuario = reader.GetInt32("IDUsuario"),
                                    Cuenta = reader.GetInt32("Cuenta"),
                                    Nombre = reader.IsDBNull(reader.GetOrdinal("Nombre")) ? null : reader.GetString("Nombre"),
                                    IDCalle = reader.GetInt32("IDCalle"),
                                    IDColonia = reader.GetInt32("IDColonia"),
                                    NombreAsentamiento = reader.IsDBNull(reader.GetOrdinal("NombreAsentamiento")) ? null : reader.GetString("NombreAsentamiento"),
                                    IDComunidad = reader.GetInt32("IDComunidad"),
                                    Comunidad = reader.IsDBNull(reader.GetOrdinal("Comunidad")) ? null : reader.GetString("Comunidad"),
                                    IDMunicipio = reader.GetInt32("IDMunicipio"),
                                    Municipio = reader.IsDBNull(reader.GetOrdinal("Municipio")) ? null : reader.GetString("Municipio"),
                                    IDEstado = reader.GetInt32("IDEstado"),
                                    Estado = reader.IsDBNull(reader.GetOrdinal("Estado")) ? null : reader.GetString("Estado"),
                                    IDPais = reader.GetInt32("IDPais"),
                                    Pais = reader.IsDBNull(reader.GetOrdinal("Pais")) ? null : reader.GetString("Pais"),
                                    Cp = reader.IsDBNull(reader.GetOrdinal("Cp")) ? null : reader.GetString("Cp"),
                                    NumExt = reader.IsDBNull(reader.GetOrdinal("Numext")) ? null : reader.GetString("Numext"),
                                    NumInt = reader.IsDBNull(reader.GetOrdinal("Numint")) ? null : reader.GetString("Numint"),
                                    Referencias = reader.IsDBNull(reader.GetOrdinal("Referencias")) ? null : reader.GetString("Referencias"),
                                    Telefono = reader.IsDBNull(reader.GetOrdinal("Telefono")) ? null : reader.GetString("Telefono"),
                                    Telefono2 = reader.IsDBNull(reader.GetOrdinal("Telefono2")) ? null : reader.GetString("Telefono2"),
                                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString("Email"),
                                    Password = reader.IsDBNull(reader.GetOrdinal("Password")) ? null : reader.GetString("Password"),
                                    Pregsect = reader.IsDBNull(reader.GetOrdinal("Pregsect")) ? null : reader.GetString("Pregsect"),
                                    Ressect = reader.IsDBNull(reader.GetOrdinal("Ressect")) ? null : reader.GetString("Ressect"),
                                    IDUser = reader.IsDBNull(reader.GetOrdinal("IDUser")) ? null : reader.GetString("IDUser"),
                                    Numlec = reader.GetInt32("Numlec"),
                                    Total = reader.GetDecimal("Total")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle del usuario: {ex.Message}");
            }

            return vUsuario;
        }

        public async Task<VUsuario> ObtenerDetalleVporcuentaAsync(int cuenta)
        {
            VUsuario vUsuario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = @"
                SELECT 
                    IDUsuario, Cuenta, Nombre, IDCalle, IDColonia, NombreAsentamiento, IDComunidad, Comunidad,
                    IDMunicipio, Municipio, IDEstado, Estado, IDPais, Pais, Cp, Numext, Numint, Referencias,
                    Telefono, Telefono2, Email, Password, Pregsect, Ressect, IDUser, Numlec, 
                    IDRegion, Region, IDRuta, Ruta, IDMatcalle, MatCalle, IDMatbanqueta, Banqueta, 
                    IDMattoma, Toma, IDEstadotoma, EstadoToma, Colorestado, Mostrar, Total
                FROM vusuario
                WHERE Cuenta = @Cuenta";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Cuenta", cuenta);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                vUsuario = new VUsuario
                                {
                                    IDUsuario = reader.GetInt32("IDUsuario"),
                                    Cuenta = reader.GetInt32("Cuenta"),
                                    Nombre = reader.IsDBNull(reader.GetOrdinal("Nombre")) ? null : reader.GetString("Nombre"),
                                    IDCalle = reader.GetInt32("IDCalle"),
                                    IDColonia = reader.GetInt32("IDColonia"),
                                    NombreAsentamiento = reader.IsDBNull(reader.GetOrdinal("NombreAsentamiento")) ? null : reader.GetString("NombreAsentamiento"),
                                    IDComunidad = reader.GetInt32("IDComunidad"),
                                    Comunidad = reader.IsDBNull(reader.GetOrdinal("Comunidad")) ? null : reader.GetString("Comunidad"),
                                    IDMunicipio = reader.GetInt32("IDMunicipio"),
                                    Municipio = reader.IsDBNull(reader.GetOrdinal("Municipio")) ? null : reader.GetString("Municipio"),
                                    IDEstado = reader.GetInt32("IDEstado"),
                                    Estado = reader.IsDBNull(reader.GetOrdinal("Estado")) ? null : reader.GetString("Estado"),
                                    IDPais = reader.GetInt32("IDPais"),
                                    Pais = reader.IsDBNull(reader.GetOrdinal("Pais")) ? null : reader.GetString("Pais"),
                                    Cp = reader.IsDBNull(reader.GetOrdinal("Cp")) ? null : reader.GetString("Cp"),
                                    NumExt = reader.IsDBNull(reader.GetOrdinal("Numext")) ? null : reader.GetString("Numext"),
                                    NumInt = reader.IsDBNull(reader.GetOrdinal("Numint")) ? null : reader.GetString("Numint"),
                                    Referencias = reader.IsDBNull(reader.GetOrdinal("Referencias")) ? null : reader.GetString("Referencias"),
                                    Telefono = reader.IsDBNull(reader.GetOrdinal("Telefono")) ? null : reader.GetString("Telefono"),
                                    Telefono2 = reader.IsDBNull(reader.GetOrdinal("Telefono2")) ? null : reader.GetString("Telefono2"),
                                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString("Email"),
                                    Password = reader.IsDBNull(reader.GetOrdinal("Password")) ? null : reader.GetString("Password"),
                                    Pregsect = reader.IsDBNull(reader.GetOrdinal("Pregsect")) ? null : reader.GetString("Pregsect"),
                                    Ressect = reader.IsDBNull(reader.GetOrdinal("Ressect")) ? null : reader.GetString("Ressect"),
                                    IDUser = reader.IsDBNull(reader.GetOrdinal("IDUser")) ? null : reader.GetString("IDUser"),
                                    Numlec = reader.GetInt32("Numlec"),
                                    IDRegion = reader.GetInt32("IDRegion"),
                                    Region = reader.IsDBNull(reader.GetOrdinal("Region")) ? null : reader.GetString("Region"),
                                    IDRuta = reader.GetInt32("IDRuta"),
                                    Ruta = reader.IsDBNull(reader.GetOrdinal("Ruta")) ? null : reader.GetString("Ruta"),
                                    IDMatcalle = reader.GetInt32("IDMatcalle"),
                                    MatCalle = reader.IsDBNull(reader.GetOrdinal("MatCalle")) ? null : reader.GetString("MatCalle"),
                                    IDMatbanqueta = reader.GetInt32("IDMatbanqueta"),
                                    Banqueta = reader.IsDBNull(reader.GetOrdinal("Banqueta")) ? null : reader.GetString("Banqueta"),
                                    IDMattoma = reader.GetInt32("IDMattoma"),
                                    Toma = reader.IsDBNull(reader.GetOrdinal("Toma")) ? null : reader.GetString("Toma"),
                                    IDEstadotoma = reader.GetInt32("IDEstadotoma"),
                                    EstadoToma = reader.IsDBNull(reader.GetOrdinal("EstadoToma")) ? null : reader.GetString("EstadoToma"),
                                    Colorestado = reader.IsDBNull(reader.GetOrdinal("Colorestado")) ? null : reader.GetString("Colorestado"),
                                    Mostrar = reader.GetBoolean("Mostrar"),
                                    Total = reader.GetDecimal("Total")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle del usuario: {ex.Message}");
            }

            return vUsuario;
        }

        public async Task<IEnumerable<Usuario>> ObtenerUsuariosPorRegionYRutaAsync(string IDRegion, int IDRuta)
        {
            var resultado = new List<Usuario>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string query = @"
        SELECT * 
        FROM usuario 
        WHERE IDRegion = @IDRegion AND IDRuta = @IDRuta
        ORDER BY Nombre;";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@IDRegion", IDRegion);
            command.Parameters.AddWithValue("@IDRuta", IDRuta);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                resultado.Add(new Usuario
                {
                    IDRegion = reader.GetInt32("IDRegion"),
                    IDRuta = reader.GetInt32("IDRuta"),
                    Nombre = reader.GetString("Nombre"), // O cualquier otro campo que necesites
                });
            }

            return resultado;
        }
        public async Task<pago_en_linea> ObtenerDetallePL(int cuenta)
        {
            pago_en_linea vUsuario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = @"
                SELECT 
                    * FROM pago_en_linea
                WHERE cuenta = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", cuenta);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                vUsuario = new pago_en_linea
                                {
                                    id = reader.GetInt32("id"),
                                    cuenta = reader.GetString("cuenta"),
                                    nombre = reader.GetString("Nombre"),
                                    direccion = reader.GetString("direccion"),
                                    total = reader.GetDecimal("total")

                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle del usuario: {ex.Message}");
            }

            return vUsuario;
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<VUsuario> listaUsuarios, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Clientes");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:Z1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Clientes";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:Z2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:Z3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    string[] headers = new string[]
                    {
                "ID Usuario", "Cuenta", "Nombre", "Calle", "Colonia", "Municipio", "Estado", "País", "Código Postal",
                "Número Ext.", "Número Int.", "Referencias", "Teléfono", "Teléfono 2", "Email", "Región", "Ruta",
                "Giro", "Tarifa", "Latitud", "Longitud", "Ubicación", "Manzana", "Lote", "Estado Toma", "Material Calle",
                "Material Banqueta", "Material Toma", "Color Estado", "Mostrar", "Total"
                    };

                    for (int i = 0; i < headers.Length; i++)
                    {
                        worksheet.Cells[5, i + 1].Value = headers[i];
                    }

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells[$"A5:{(char)('A' + headers.Length - 1)}5"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }

                    // Rellenar la hoja de trabajo con los datos de los clientes
                    int row = 6;
                    foreach (var usuario in listaUsuarios)
                    {
                        worksheet.Cells[row, 1].Value = usuario.IDUsuario;
                        worksheet.Cells[row, 2].Value = usuario.Cuenta;
                        worksheet.Cells[row, 3].Value = usuario.Nombre;
                        worksheet.Cells[row, 4].Value = usuario.Calle;
                        worksheet.Cells[row, 5].Value = usuario.NombreAsentamiento;
                        worksheet.Cells[row, 6].Value = usuario.Municipio;
                        worksheet.Cells[row, 7].Value = usuario.Estado;
                        worksheet.Cells[row, 8].Value = usuario.Pais;
                        worksheet.Cells[row, 9].Value = usuario.Cp;
                        worksheet.Cells[row, 10].Value = usuario.NumExt;
                        worksheet.Cells[row, 11].Value = usuario.NumInt;
                        worksheet.Cells[row, 12].Value = usuario.Referencias;
                        worksheet.Cells[row, 13].Value = usuario.Telefono;
                        worksheet.Cells[row, 14].Value = usuario.Telefono2;
                        worksheet.Cells[row, 15].Value = usuario.Email;
                        worksheet.Cells[row, 16].Value = usuario.Region;
                        worksheet.Cells[row, 17].Value = usuario.Ruta;
                        worksheet.Cells[row, 18].Value = usuario.Giro;
                        worksheet.Cells[row, 19].Value = usuario.Tarifa;
                        worksheet.Cells[row, 20].Value = usuario.Latitud;
                        worksheet.Cells[row, 21].Value = usuario.Longitud;
                        worksheet.Cells[row, 22].Value = usuario.Ubicacion;
                        worksheet.Cells[row, 23].Value = usuario.Manzana;
                        worksheet.Cells[row, 24].Value = usuario.Lote;
                        worksheet.Cells[row, 25].Value = usuario.EstadoToma;
                        worksheet.Cells[row, 26].Value = usuario.MatCalle;
                        worksheet.Cells[row, 27].Value = usuario.Banqueta;
                        worksheet.Cells[row, 28].Value = usuario.Toma;
                        worksheet.Cells[row, 29].Value = usuario.Colorestado;
                        worksheet.Cells[row, 30].Value = usuario.Mostrar;
                        worksheet.Cells[row, 31].Value = usuario.Total;

                        row++;
                    }

                    // Ajustar el tamaño de las columnas
                    worksheet.Cells.AutoFitColumns();

                    // Guardar el paquete Excel en un flujo de memoria
                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    return stream;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar el catálogo de clientes en Excel", ex);
            }
        }
        public async Task<IEnumerable<Usuario>> ObtenerUsuariosPorRegionYRutaAsync(string IDRegion, int IDRuta)
        {
            var resultado = new List<Usuario>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string query = @"
                SELECT * 
                FROM usuario 
                WHERE IDRegion = @IDRegion AND IDRuta = @IDRuta
                ORDER BY Nombre;";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@IDRegion", IDRegion);
            command.Parameters.AddWithValue("@IDRuta", IDRuta);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                resultado.Add(new Usuario
                {
                    IDRegion = reader.GetInt32("IDRegion"),
                    IDRuta = reader.GetInt32("IDRuta"),
                    Nombre = reader.GetString("Nombre"),
                    // O cualquier otro campo que necesites
                });
            }

            return resultado;
        }

    }

    }

