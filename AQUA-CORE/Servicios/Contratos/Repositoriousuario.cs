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
        Task CrearAsync(Usuario objUsuario);
        Task<IEnumerable<Usuario>> ObtenerListado();
        Task<IEnumerable<VUsuario>> ObtenerListadov();
        Task<Usuario> ObtenerDetalleAsync(int idUsuario);
        Task<VUsuario> ObtenerDetalleVAsync(int idUsuario);

        Task ModificarAsync(Usuario objUsuario); 
        Task PedirNom(int Id, string Nombre);
        Task EliminarAsync(int idUsuario);
        Task<IEnumerable<SelectListItem>> ObtenerComboListadoContratoAsync(int IDUsuario);
        Task<Usuario> ObtenerUsuarioPorCuenta(int id);

        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Usuario> Usuario, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
        Task<bool> Suspender(int IDUsuario);
        Task<IEnumerable<VUsuario>> ObtenerListadovxconcepto(string concepto);
        Task AsignarUbicacionAsync(Usuario objUsuario);
        Task<List<VUsuario>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal);
        Task<bool> Baja(int Id);
        Task<bool> BajaTemporal(int Id);
        Task<bool> Activar(int IDUsuario);
        Task<bool> Acti(int id, int Cuenta, string MOTIVO);
        Task Descuento(int Id, int Iddescuento);
        Task<bool> Cambiotarifa(int IDUsuario, int tarifanueva);
        Task<bool> Quitar(int id);
        Task<List<graficausuarios>> ObtenerDatosGrafica();
        Task<int> ObtenerTotalUsuarios();
        Task<List<graficausuarios>> ObtenerDatosTablaAsync();
        Task<List<VUsuario>> ObtenerUsuarioPorFecha(DateTime fechainicio, DateTime fechafinal);
        Task<List<VUsuario>> ObtenerListadoBaja(DateTime fechainicio, DateTime fechafinal);

        Task<VUsuario> ObtenerDetalleVporcuenta(int cuenta);
    }

    public class RepositorioUsuario : IRepositorioUsuario
    {
        private readonly string connectionString;

        public RepositorioUsuario(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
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

                    string updateQuery = @"UPDATE usuario SET IDEstadotoma = 54 WHERE IDUsuario = @IDUsuario";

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
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var objUsuario = new Usuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"] as string,
                                    IDCalle = (int)reader["IDCalle"],
                                    IDColonia = (int)reader["IDColonia"],
                                    IDComunidad = (int)reader["IDComunidad"],
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    IDEstado = (int)reader["IDEstado"],
                                    IDPais = (int)reader["IDPais"],
                                    IDGiro = (int)reader["IDGiro"],
                                    IDTarifa = (int)reader["IDTarifa"],
                                    Cp = reader["Cp"] as string,
                                    Numext = reader["Numext"] as string,
                                    Numint = reader["Numint"] as string,
                                    referencias = reader["referencias"] as string,
                                    Telefono = reader["Telefono"] as string,
                                    Telefono2 = reader["Telefono2"] as string,
                                    email = reader["email"] as string,
                                    password = reader["password"] as string,
                                    pregsect = reader["pregsect"] as string,
                                    ressect = reader["ressect"] as string,
                                    IDUser = reader["IDUser"] as string,
                                    numlec = (int)reader["numlec"],
                                    IDRegion = (int)reader["IDRegion"],
                                    IDRuta = (int)reader["IDRuta"],
                                    Manzana = (int)reader["Manzana"],
                                    Lote = (int)reader["Lote"],
                                    Ubicacion = reader["Ubicacion"] as string,
                                    IDMatcalle = (int)reader["IDMatcalle"],
                                    IDMatbanqueta = (int)reader["IDMatbanqueta"],
                                    IDMattoma = (int)reader["IDMattoma"],
                                    altoconsumidor = (bool)reader["altoconsumidor"],
                                    IDEstadotoma = (int)reader["IDEstadotoma"],
                                    latitud = (decimal)reader["latitud"],
                                    longitud = (decimal)reader["longitud"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    ID_Diametro = (int)reader["id_Diametro"],

                                };
                                listado.Add(objUsuario);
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
                                
                               usuario.     IDUsuario = (int)reader["IDUsuario"];
                               usuario.     cuenta = (int)reader["cuenta"];
                               usuario.     NOMBRE = reader["NOMBRE"] as string;
                               usuario.     IDCalle = (int)reader["IDCalle"];
                               usuario.     calle = reader["calle"] as string;
                               usuario.     IDColonia = (int)reader["IDColonia"];
                               usuario.     NombreAsentamiento = reader["NombreAsentamiento"] as string;
                               usuario.     IDComunidad = (int)reader["IDComunidad"];
                               usuario.     Comunidad = reader["Comunidad"] as string;
                               usuario.     IDMunicipio = (int)reader["IDMunicipio"];
                               usuario.     Descripcion = reader["Descripcion"] as string;
                               usuario.     IDEstado = (int)reader["IDEstado"];
                               usuario.     Estado = reader["Estado"] as string;
                               usuario.     IDPais = (int)reader["IDPais"];
                               usuario.     Pais = reader["Pais"] as string;
                               usuario.     Cp = reader["Cp"] as string;
                               usuario.     numext = reader["numext"] as string;
                               usuario.     numint = reader["numint"] as string;
                               usuario.     referencias = reader["referencias"] as string;
                               usuario.     telefono = reader["telefono"] as string;
                               usuario.     TELEFONO2 = reader["TELEFONO2"] as string;
                               usuario.     email = reader["email"] as string;
                               usuario.     password = reader["password"] as string;
                               usuario.     pregsect = reader["pregsect"] as string;
                               usuario.     ressect = reader["ressect"] as string;
                               usuario.     IDUser = reader["IDUser"] as string;
                               usuario.     numlec = (int)reader["numlec"];
                               usuario.     IDGiro = (int)reader["IDGiro"];
                               usuario.     Giro = reader["Giro"] as string;
                               usuario.     IDTarifa = (int)reader["IDTarifa"];
                               usuario.     Tarifa = reader["Tarifa"] as string;
                               usuario.     IDEstadotoma= (int)reader["IDEstadotoma"];
                               usuario.     EstadoToma = reader["EstadoToma"] as string;
                               usuario.     Colorestado = reader["Colorestado"] as string;
                               usuario.     Mostrar = (bool)reader["Mostrar"] ;
                               usuario.     Region = reader["Region"] as string;
                               usuario.     Ruta = reader["Ruta"] as string;
                               usuario.     Manzana = (int)reader["Manzana"];
                               usuario.     Lote = (int)reader["Lote"];
                               usuario.     Ubicacion = reader["Ubicacion"] as string;
                               usuario.     latitud = (decimal)reader["latitud"];
                               usuario.     longitud = (decimal)reader["longitud"];
                               usuario.     IDMatcalle = (int)reader["IDMatcalle"];
                               usuario.     MatCalle = reader["MatCalle"] as string;
                               usuario.     IDMatbanqueta = (int)reader["IDMatbanqueta"];
                               usuario.     Banqueta = reader["Banqueta"] as string;
                               usuario.     IDMattoma = (int)reader["IDMattoma"];
                               usuario.     Toma = reader["Toma"] as string;
                               usuario. Fecha = (DateTime)reader["Fecha"];
                                     
                                 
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
                    string selectQuery = "SELECT * FROM vusuario where Fecha>=@fechainicio and Fecha<=@fechafinal"; // Reemplaza con el nombre de tu vista o tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {

                        selectCommand.Parameters.AddWithValue("@fechainicio", fechainicio);
                        selectCommand.Parameters.AddWithValue("@fechafinal", fechafinal);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var VUsuario = new VUsuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"] as string,
                                    IDCalle = (int)reader["IDCalle"],
                                    calle = reader["calle"] as string,
                                    IDColonia = (int)reader["IDColonia"],
                                    NombreAsentamiento = reader["NombreAsentamiento"] as string,
                                    IDComunidad = (int)reader["IDComunidad"],
                                    Comunidad = reader["Comunidad"] as string,
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    Descripcion = reader["Descripcion"] as string,
                                    IDEstado = (int)reader["IDEstado"],
                                    Estado = reader["Estado"] as string,
                                    IDPais = (int)reader["IDPais"],
                                    Pais = reader["Pais"] as string,
                                    Cp = reader["Cp"] as string,
                                    numext = reader["numext"] as string,
                                    numint = reader["numint"] as string,
                                    referencias = reader["referencias"] as string,
                                    telefono = reader["telefono"] as string,
                                    TELEFONO2 = reader["TELEFONO2"] as string,
                                    email = reader["email"] as string,
                                    password = reader["password"] as string,
                                    pregsect = reader["pregsect"] as string,
                                    ressect = reader["ressect"] as string,
                                    IDUser = reader["IDUser"] as string,
                                    numlec = (int)reader["numlec"],
                                    IDGiro = (int)reader["IDGiro"],
                                    Giro = reader["Giro"] as string,
                                    IDTarifa = (int)reader["IDTarifa"],
                                    Tarifa = reader["Tarifa"] as string,
                                    IDEstadotoma = (int)reader["IDEstadotoma"],
                                    EstadoToma = reader["EstadoToma"] as string,
                                    Colorestado = reader["Colorestado"] as string,
                                    Mostrar = (bool)reader["Mostrar"],
                                    Region = reader["Region"] as string,
                                    Ruta = reader["Ruta"] as string,
                                    Manzana = (int)reader["Manzana"],
                                    Lote = (int)reader["Lote"],
                                    Ubicacion = reader["Ubicacion"] as string,
                                    latitud = (decimal)reader["latitud"],
                                    longitud = (decimal)reader["longitud"],
                                    IDMatcalle = (int)reader["IDMatcalle"],
                                    MatCalle = reader["MatCalle"] as string,
                                    IDMatbanqueta = (int)reader["IDMatbanqueta"],
                                    Banqueta = reader["Banqueta"] as string,
                                    IDMattoma = (int)reader["IDMattoma"],
                                    Toma = reader["Toma"] as string,
                                    Fecha = (DateTime)reader["Fecha"],
                                   
                                };
                                listado.Add(VUsuario);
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

        public async Task<IEnumerable<VUsuario>> ObtenerListadovxconcepto(string nombre)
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
                                var VUsuario = new VUsuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"] as string,
                                    IDCalle = (int)reader["IDCalle"],
                                    calle = reader["calle"] as string,
                                    IDColonia = (int)reader["IDColonia"],
                                    NombreAsentamiento = reader["NombreAsentamiento"] as string,
                                    IDComunidad = (int)reader["IDComunidad"],
                                    Comunidad = reader["Comunidad"] as string,
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    Descripcion = reader["Descripcion"] as string,
                                    IDEstado = (int)reader["IDEstado"],
                                    Estado = reader["Estado"] as string,
                                    IDPais = (int)reader["IDPais"],
                                    Pais = reader["Pais"] as string,
                                    Cp = reader["Cp"] as string,
                                    numext = reader["numext"] as string,
                                    numint = reader["numint"] as string,
                                    referencias = reader["referencias"] as string,
                                    telefono = reader["telefono"] as string,
                                    TELEFONO2 = reader["TELEFONO2"] as string,
                                    email = reader["email"] as string,
                                    password = reader["password"] as string,
                                    pregsect = reader["pregsect"] as string,
                                    ressect = reader["ressect"] as string,
                                    IDUser = reader["IDUser"] as string,
                                    numlec = (int)reader["numlec"],
                                    IDEstadotoma = (int)reader["IDEstadotoma"],
                                    EstadoToma = reader["EstadoToma"] as string,
                                    Colorestado = reader["Colorestado"] as string,
                                    Mostrar = (bool)reader["Mostrar"],
                                    Region = reader["Region"] as string,
                                    Ruta = reader["Ruta"] as string,
                                    Manzana = (int)reader["Manzana"],
                                    Lote = (int)reader["Lote"],
                                    Ubicacion = reader["Ubicacion"] as string,
                                    latitud = (decimal)reader["latitud"],
                                    longitud = (decimal)reader["longitud"],
                                    altoconsumidor = (bool)reader["altoconsumidor"],
                                    IDMatcalle = (int)reader["IDMatcalle"],
                                   MatCalle = reader["MatCalle"] as string,
                                    IDMatbanqueta = (int)reader["IDMatbanqueta"],
                                    Banqueta = reader["Banqueta"] as string,
                                    IDMattoma = (int)reader["IDMattoma"],
                                    Toma = reader["Toma"] as string,
                                    Fecha = (DateTime)reader["Fecha"]
                                  
                                };
                                listado.Add(VUsuario);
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


        public async Task<VUsuario> ObtenerDetalleVAsync(int idUsuario)
        {
            VUsuario usuario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM vusuario WHERE IDUsuario = @IDUsuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDUsuario", idUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            
                              {
                                 usuario = new VUsuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"] as string,
                                    IDCalle = (int)reader["IDCalle"],
                                    calle = reader["calle"] as string,
                                    IDColonia = (int)reader["IDColonia"],
                                    NombreAsentamiento = reader["NombreAsentamiento"] as string,
                                    IDComunidad = (int)reader["IDComunidad"],
                                    Comunidad = reader["Comunidad"] as string,
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    Descripcion = reader["Descripcion"] as string,
                                    IDEstado = (int)reader["IDEstado"],
                                    Estado = reader["Estado"] as string,
                                    IDPais = (int)reader["IDPais"],
                                    Pais = reader["Pais"] as string,
                                    Cp = reader["Cp"] as string,
                                    numext = reader["numext"] as string,
                                    numint = reader["numint"] as string,
                                    referencias = reader["referencias"] as string,
                                    telefono = reader["telefono"] as string,
                                    TELEFONO2 = reader["TELEFONO2"] as string,
                                    email = reader["email"] as string,
                                    password = reader["password"] as string,
                                    pregsect = reader["pregsect"] as string,
                                    ressect = reader["ressect"] as string,
                                    IDUser = reader["IDUser"] as string,
                                    numlec = (int)reader["numlec"],
                                    IDGiro = (int)reader["IDGiro"],
                                    Giro = reader["Giro"] as string,
                                    IDTarifa = (int)reader["IDTarifa"],
                                    Tarifa = reader["Tarifa"] as string,
                                    IDEstadotoma = (int)reader["IDEstadotoma"],
                                    EstadoToma = reader["EstadoToma"] as string,
                                    Colorestado = reader["Colorestado"] as string,
                                    Mostrar = (bool)reader["Mostrar"],
                                    Region = reader["Region"] as string,
                                    Ruta = reader["Ruta"] as string,
                                    Manzana = (int)reader["Manzana"],
                                    Lote = (int)reader["Lote"],
                                    Ubicacion = reader["Ubicacion"] as string,
                                    latitud = (decimal)reader["latitud"],
                                    longitud = (decimal)reader["longitud"],
                                    IDMatcalle = (int)reader["IDMatcalle"],
                                    MatCalle = reader["MAtcallle"] as string,
                                    IDMatbanqueta = (int)reader["IDMatbanqueta"],
                                    Banqueta = reader["Banqueta"] as string,
                                    IDMattoma = (int)reader["IDMattoma"],
                                    Toma = reader["Toma"] as string,
                                    Fecha = (DateTime)reader["Fecha"],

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

            return usuario;
        }

        public async Task<VUsuario> ObtenerDetalleVporcuenta(int cuenta)
        {
            VUsuario usuario = new VUsuario();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM vusuario WHERE cuenta = @cuenta";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@cuenta", cuenta);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())

                            {
                               

                                usuario.IDUsuario = (int)reader["IDUsuario"];
                                usuario.cuenta = (int)reader["cuenta"];
                                usuario.NOMBRE = reader["NOMBRE"] as string;
                                usuario.IDCalle = (int)reader["IDCalle"];
                                usuario.calle = reader["calle"] as string;
                                usuario.IDColonia = (int)reader["IDColonia"];
                                usuario.NombreAsentamiento = reader["NombreAsentamiento"] as string;
                                usuario.IDComunidad = (int)reader["IDComunidad"];
                                usuario.Comunidad = reader["Comunidad"] as string;
                                usuario.IDMunicipio = (int)reader["IDMunicipio"];
                                usuario.Descripcion = reader["Descripcion"] as string;
                                usuario.IDEstado = (int)reader["IDEstado"];
                                usuario.Estado = reader["Estado"] as string;
                                usuario.IDPais = (int)reader["IDPais"];
                                usuario.Pais = reader["Pais"] as string;
                                usuario.Cp = reader["Cp"] as string;
                                usuario.numext = reader["numext"] as string;
                                usuario.numint = reader["numint"] as string;
                                usuario.referencias = reader["referencias"] as string;
                                usuario.telefono = reader["telefono"] as string;
                                usuario.TELEFONO2 = reader["TELEFONO2"] as string;
                                usuario.email = reader["email"] as string;
                                usuario.password = reader["password"] as string;
                                usuario.pregsect = reader["pregsect"] as string;
                                usuario.ressect = reader["ressect"] as string;
                                usuario.IDUser = reader["IDUser"] as string;
                                usuario.numlec = (int)reader["numlec"];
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
                                usuario.latitud = (decimal)reader["latitud"];
                                usuario.longitud = (decimal)reader["longitud"];
                                usuario.IDMatcalle = (int)reader["IDMatcalle"];
                                usuario.MatCalle = reader["MatCalle"] as string;
                                usuario.IDMatbanqueta = (int)reader["IDMatbanqueta"];
                                usuario.Banqueta = reader["Banqueta"] as string;
                                usuario.IDMattoma = (int)reader["IDMattoma"];
                                usuario.Toma = reader["Toma"] as string;
                                usuario.Fecha = (DateTime)reader["Fecha"];
                                usuario.total = (decimal)reader["total"];
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle del usuario: {ex.Message}");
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
                    string selectQuery = "SELECT * FROM usuario WHERE IDUsuario = @IDUsuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDUsuario", idUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuario = new Usuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"] as string,
                                    IDCalle = (int)reader["IDCalle"],
                                    IDColonia = (int)reader["IDColonia"],
                                    IDComunidad = (int)reader["IDComunidad"],
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    IDEstado = (int)reader["IDEstado"],
                                    IDPais = (int)reader["IDPais"],
                                    IDGiro = (int)reader["IDGiro"],
                                    IDTarifa = (int)reader["IDTarifa"],
                                    Cp = reader["Cp"] as string,
                                    Numext = reader["Numext"] as string,
                                    Numint = reader["Numint"] as string,
                                    referencias = reader["referencias"] as string,
                                    Telefono = reader["Telefono"] as string,
                                    Telefono2 = reader["Telefono2"] as string,
                                    email = reader["email"] as string,
                                    password = reader["password"] as string,
                                    pregsect = reader["pregsect"] as string,
                                    ressect = reader["ressect"] as string,
                                    IDUser = reader["IDUser"] as string,
                                    numlec = (int)reader["numlec"],
                                    IDEstadotoma =(int) reader["IDEstadotoma"] ,
                                    IDRegion = (int)reader["IDRegion"],
                                    IDRuta = (int)reader["IDRuta"],
                                    Manzana = (int)reader["Manzana"],
                                    Lote = (int)reader["Lote"],
                                    Ubicacion = reader["Ubicacion"] as string,
                                    IDMatcalle = (int)reader["IDMatcalle"],
                                    IDMatbanqueta = (int)reader["IDMatbanqueta"],
                                    IDMattoma = (int)reader["IDMattoma"],
                                    altoconsumidor = (bool)reader["altoconsumidor"],
                                    latitud = (decimal)reader["latitud"],
                                    longitud = (decimal)reader["longitud"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    ID_Diametro = (int)reader["ID_Diametro"]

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

            return usuario;
        }



        public async Task CrearAsync(Usuario objUsuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string insertQuery = "INSERT INTO usuario (cuenta, NOMBRE, IDCalle, IDColonia, IDComunidad, IDMunicipio, IDEstado, IDPais, IDGiro, IDTarifa, Cp, Numext, Numint, referencias, Telefono, Telefono2, email, password, pregsect, ressect, IDUser, numlec, IDRegion, IDRuta, Manzana, Lote, Ubicacion, IDMatcalle, IDMatbanqueta, IDMattoma, altoconsumidor, latitud, longitud, Fecha,  ID_Diametro) " +
                                         "VALUES (@cuenta, @NOMBRE, @IDCalLe, @IDColonia, @IDComunidad, @IDMunicipio, @IDEstado, @IDPais, @IDGiro, @IDTarifa, @Cp, @Numext, @Numint, @referencias, @Telefono, @Telefono2, @email, @password, @pregsect, @ressect, @IDUser, @numlec, @IDRegion, @IDRuta, @Manzana, @Lote, @Ubicacion, @IDMatcalle, @IDMatbanqueta, @IDMattoma, @altoconsumidor, @latitud, @longitud, @Fecha, @ID_Diametro)";

                    objUsuario.Fecha = DateTime.Now;
                    string cadenafecha = objUsuario.Fecha.Year.ToString() + "/" + objUsuario.Fecha.Month.ToString() + "/" + objUsuario.Fecha.Day.ToString();


                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@cuenta", objUsuario.cuenta);
                        insertCommand.Parameters.AddWithValue("@NOMBRE", objUsuario.NOMBRE);
                        insertCommand.Parameters.AddWithValue("@IDCalLe", objUsuario.IDCalle);
                        insertCommand.Parameters.AddWithValue("@IDColonia", objUsuario.IDColonia);
                        insertCommand.Parameters.AddWithValue("@IDComunidad", objUsuario.IDComunidad);
                        insertCommand.Parameters.AddWithValue("@IDMunicipio", objUsuario.IDMunicipio);
                        insertCommand.Parameters.AddWithValue("@IDEstado", objUsuario.IDEstado);
                        insertCommand.Parameters.AddWithValue("@IDPais", objUsuario.IDPais);
                        insertCommand.Parameters.AddWithValue("@IDGiro", objUsuario.IDGiro);
                        insertCommand.Parameters.AddWithValue("@IDTarifa", objUsuario.IDTarifa);
                        insertCommand.Parameters.AddWithValue("@Cp", objUsuario.Cp);
                        insertCommand.Parameters.AddWithValue("@Numext", objUsuario.Numext);
                        insertCommand.Parameters.AddWithValue("@Numint", objUsuario.Numint);
                        insertCommand.Parameters.AddWithValue("@referencias", objUsuario.referencias);
                        insertCommand.Parameters.AddWithValue("@Telefono", objUsuario.Telefono);
                        insertCommand.Parameters.AddWithValue("@Telefono2", objUsuario.Telefono2);
                        insertCommand.Parameters.AddWithValue("@email", objUsuario.email);
                        insertCommand.Parameters.AddWithValue("@password", objUsuario.password);
                        insertCommand.Parameters.AddWithValue("@pregsect", objUsuario.pregsect);
                        insertCommand.Parameters.AddWithValue("@ressect", objUsuario.ressect);
                        insertCommand.Parameters.AddWithValue("@IDUser", objUsuario.IDUser);
                        insertCommand.Parameters.AddWithValue("@numlec", objUsuario.numlec);
                        insertCommand.Parameters.AddWithValue("@IDRegion", objUsuario.IDRegion);
                        insertCommand.Parameters.AddWithValue("@IDRuta", objUsuario.IDRuta);
                        insertCommand.Parameters.AddWithValue("@Manzana", objUsuario.Manzana);
                        insertCommand.Parameters.AddWithValue("@Lote", objUsuario.Lote);
                        insertCommand.Parameters.AddWithValue("@Ubicacion", objUsuario.Ubicacion);
                        insertCommand.Parameters.AddWithValue("@IDMatcalle", objUsuario.IDMatcalle);
                        insertCommand.Parameters.AddWithValue("@IDMatbanqueta", objUsuario.IDMatbanqueta);
                        insertCommand.Parameters.AddWithValue("@IDMattoma", objUsuario.IDMattoma);
                        insertCommand.Parameters.AddWithValue("@altoconsumidor", objUsuario.altoconsumidor);
                        insertCommand.Parameters.AddWithValue("@IDEstadotoma", 12);
                        insertCommand.Parameters.AddWithValue("@latitud", objUsuario.latitud);
                        insertCommand.Parameters.AddWithValue("@longitud", objUsuario.longitud);
                        insertCommand.Parameters.AddWithValue("@Fecha", cadenafecha);
                        insertCommand.Parameters.AddWithValue("@ID_Diametro", objUsuario.ID_Diametro);
                   
                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear el usuario: {ex.Message}");
            }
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
  
                        updateCommand.Parameters.AddWithValue("@NOMBRE",Nombre);
                       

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


        public async Task ModificarAsync(Usuario objUsuario)
        {
            try
            {
                objUsuario.Fecha = DateTime.Now;
                string cadenafecha = objUsuario.Fecha.Year.ToString() + "/" + objUsuario.Fecha.Month.ToString() + "/" + objUsuario.Fecha.Day.ToString();


                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE usuario SET cuenta = @cuenta, NOMBRE = @NOMBRE, IDCalle = @IDCalLe, IDColonia = @IDColonia, IDComunidad = @IDComunidad, " +
                                         "IDMunicipio = @IDMunicipio, IDEstado = @IDEstado, IDPais = @IDPais, IDGiro = @IDGiro, IDTarifa = @IDTarifa, Cp = @Cp, " +
                                         "Numext = @Numext, Numint = @Numint, referencias = @referencias, Telefono = @Telefono, Telefono2 = @Telefono2, " +
                                         "email = @email, password = @password, pregsect = @pregsect, ressect = @ressect, IDUser = @IDUser, numlec = @numlec, " +
                                         "IDRegion = @IDRegion, IDRuta = @IDRuta, Manzana = @Manzana, Lote = @Lote, Ubicacion = @Ubicacion,Fecha = @Fecha, " +
                                         "IDMatcalle = @IDMatcalle, IDMatbanqueta = @IDMatbanqueta, IDMattoma = @IDMattoma, latitud = @latitud, longitud = @longitud, ID_Diametro = @ID_Diametro , altoconsumidor = @altoconsumidor " +
                                         "WHERE IDUsuario = @ID";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@ID", objUsuario.IDUsuario);
                        updateCommand.Parameters.AddWithValue("@cuenta", objUsuario.cuenta);
                        updateCommand.Parameters.AddWithValue("@NOMBRE", objUsuario.NOMBRE);
                        updateCommand.Parameters.AddWithValue("@IDCalLe", objUsuario.IDCalle);
                        updateCommand.Parameters.AddWithValue("@IDColonia", objUsuario.IDColonia);
                        updateCommand.Parameters.AddWithValue("@IDComunidad", objUsuario.IDComunidad);
                        updateCommand.Parameters.AddWithValue("@IDMunicipio", objUsuario.IDMunicipio);
                        updateCommand.Parameters.AddWithValue("@IDEstado", objUsuario.IDEstado);
                        updateCommand.Parameters.AddWithValue("@IDPais", objUsuario.IDPais);
                        updateCommand.Parameters.AddWithValue("@IDGiro", objUsuario.IDGiro);
                        updateCommand.Parameters.AddWithValue("@IDTarifa", objUsuario.IDTarifa);
                        updateCommand.Parameters.AddWithValue("@Cp", objUsuario.Cp);
                        updateCommand.Parameters.AddWithValue("@Numext", objUsuario.Numext);
                        updateCommand.Parameters.AddWithValue("@Numint", objUsuario.Numint);
                        updateCommand.Parameters.AddWithValue("@referencias", objUsuario.referencias);
                        updateCommand.Parameters.AddWithValue("@Telefono", objUsuario.Telefono);
                        updateCommand.Parameters.AddWithValue("@Telefono2", objUsuario.Telefono2);
                        updateCommand.Parameters.AddWithValue("@email", objUsuario.email);
                        updateCommand.Parameters.AddWithValue("@password", objUsuario.password);
                        updateCommand.Parameters.AddWithValue("@pregsect", objUsuario.pregsect);
                        updateCommand.Parameters.AddWithValue("@ressect", objUsuario.ressect);
                        updateCommand.Parameters.AddWithValue("@IDUser", objUsuario.IDUser);
                        updateCommand.Parameters.AddWithValue("@numlec", objUsuario.numlec);
                        updateCommand.Parameters.AddWithValue("@IDRegion", objUsuario.IDRegion);
                        updateCommand.Parameters.AddWithValue("@IDRuta", objUsuario.IDRuta);
                        updateCommand.Parameters.AddWithValue("@Manzana", objUsuario.Manzana);
                        updateCommand.Parameters.AddWithValue("@Lote", objUsuario.Lote);
                        updateCommand.Parameters.AddWithValue("@Ubicacion", objUsuario.Ubicacion);
                        updateCommand.Parameters.AddWithValue("@IDMatcalle", objUsuario.IDMatcalle);
                        updateCommand.Parameters.AddWithValue("@IDMatbanqueta", objUsuario.IDMatbanqueta);
                        updateCommand.Parameters.AddWithValue("@IDMattoma", objUsuario.IDMattoma);
                        updateCommand.Parameters.AddWithValue("@altoconsumidor", objUsuario.altoconsumidor);
                        updateCommand.Parameters.AddWithValue("@IDEstadotoma", objUsuario.IDEstadotoma);
                        updateCommand.Parameters.AddWithValue("@latitud", objUsuario.latitud);
                        updateCommand.Parameters.AddWithValue("@longitud", objUsuario.longitud);
                        updateCommand.Parameters.AddWithValue("@Fecha", cadenafecha);
                        updateCommand.Parameters.AddWithValue("@ID_Diametro", objUsuario.ID_Diametro);


                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar el usuario: {ex.Message}");
            }
        }

        public async Task EliminarAsync(int idUsuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string deleteQuery = "DELETE FROM usuario WHERE IDUsuario = @IDUsuario";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ID", idUsuario);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el usuario: {ex.Message}");
            }
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerComboListadoContratoAsync(int IDUsuario)
        {
            List<SelectListItem> listado = new List<SelectListItem>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT IDUsuario, NOMBRE FROM NOMBRE";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem
                                {
                                    Value = reader["IDUsuario"].ToString(),
                                    Text = reader["NOMBRE"].ToString(),
                                    Selected = (int)reader["IDUsuario"] == IDUsuario
                                };

                                listado.Add(option);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener combo de usuario: {ex.Message}");
            }

            return listado;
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

        public async Task<Usuario> ObtenerUsuarioPorCuenta(int idUsuario)
        {
            Usuario usuario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuario WHERE IDUsuario = @IDUsuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDUsuario", idUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuario = new Usuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"]?.ToString(),
                                    IDCalle = (int)reader["IDCalle"],
                                    IDColonia = (int)reader["IDColonia"],
                                    IDComunidad = (int)reader["IDComunidad"],
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    IDEstado = (int)reader["IDEstado"],
                                    IDPais = (int)reader["IDPais"],
                                    IDGiro = (int)reader["IDGiro"],
                                    IDTarifa = (int)reader["IDTarifa"],
                                    Cp = reader["Cp"]?.ToString(),
                                    Numext = reader["Numext"]?.ToString(),
                                    Numint = reader["Numint"]?.ToString(),
                                    referencias = reader["referencias"]?.ToString(),
                                    Telefono = reader["Telefono"]?.ToString(),
                                    Telefono2 = reader["Telefono2"]?.ToString(),
                                    email = reader["email"]?.ToString(),
                                    password = reader["password"]?.ToString() ?? string.Empty,
                                    pregsect = reader["pregsect"]?.ToString(),
                                    ressect = reader["ressect"]?.ToString(),
                                    IDUser = reader["IDUser"] as string,
                                    IDEstadotoma = (int)reader["IDEstadotoma"] ,
                                    numlec = (int)reader["numlec"],
                                    IDRegion = (int)reader["IDRegion"],
                                    IDRuta = (int)reader["IDRuta"],
                                    Manzana = (int)reader["Manzana"],
                                    Lote = (int)reader["Lote"],
                                    Ubicacion = reader["Ubicacion"] as string,
                                    IDMatcalle = (int)reader["IDMatcalle"],
                                    IDMatbanqueta = (int)reader["IDMatbanqueta"],
                                    IDMattoma = (int)reader["IDMattoma"],
                                    altoconsumidor = (bool)reader["altoconsumidor"],
                                    ID_Diametro = (int)reader["ID_Diametro"]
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

            return usuario;
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Usuario> Usuario, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Clientes");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:G1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Clientes";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:G2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:G3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "ID";
                    worksheet.Cells[5, 2].Value = "Empresa";
                    worksheet.Cells[5, 3].Value = "RFC";
                    worksheet.Cells[5, 4].Value = "Calle";
                    worksheet.Cells[5, 5].Value = "Colonia";
                    worksheet.Cells[5, 6].Value = "Municipio";
                    worksheet.Cells[5, 7].Value = "CP";

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:G5"])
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
                    foreach (var cliente in Usuario)
                        //{
                        //    worksheet.Cells[row, 1].Value = cliente.IDCliente;
                        //    worksheet.Cells[row, 2].Value = cliente.Empresa;
                        //    worksheet.Cells[row, 3].Value = cliente.RFC;
                        //    worksheet.Cells[row, 4].Value = cliente.Calle;
                        //    worksheet.Cells[row, 5].Value = cliente.Colonia;
                        //    worksheet.Cells[row, 6].Value = cliente.Municipio;
                        //    worksheet.Cells[row, 7].Value = cliente.CP;

                        //    row++;
                        //}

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
                    string query = "SELECT * FROM composiciontcuota";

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

        public async Task<List<VUsuario>> ObtenerUsuarioPorFecha(DateTime fechainicio, DateTime fechafinal)
        {
            List<VUsuario> listado = new List<VUsuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Consulta SQL con filtros de fecha
                    string selectQuery = @"SELECT * FROM usuario WHERE fecha BETWEEN @fechainicio AND @fechafinal";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        // Parámetros de la consulta
                        selectCommand.Parameters.AddWithValue("@fechainicio", fechainicio);
                        selectCommand.Parameters.AddWithValue("@fechafinal", fechafinal);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var Vusuarios = new VUsuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"] as string,
                                    IDCalle = (int)reader["IDCalle"],
                                    calle = reader["calle"] as string,
                                    IDColonia = (int)reader["IDColonia"],
                                    NombreAsentamiento = reader["NombreAsentamiento"] as string,
                                    IDComunidad = (int)reader["IDComunidad"],
                                    Comunidad = reader["Comunidad"] as string,
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    Descripcion = reader["Descripcion"] as string,
                                    IDEstado = (int)reader["IDEstado"],
                                    Estado = reader["Estado"] as string,
                                    IDPais = (int)reader["IDPais"],
                                    Pais = reader["Pais"] as string,
                                    Cp = reader["Cp"] as string,
                                    numext = reader["numext"] as string,
                                    numint = reader["numint"] as string,
                                    referencias = reader["referencias"] as string,
                                    telefono = reader["telefono"] as string,
                                    TELEFONO2 = reader["TELEFONO2"] as string,
                                    email = reader["email"] as string,
                                    password = reader["password"] as string,
                                    pregsect = reader["pregsect"] as string,
                                    ressect = reader["ressect"] as string,
                                    IDUser = reader["IDUser"] as string,
                                    numlec = (int)reader["numlec"],
                                    IDGiro = (int)reader["IDGiro"],
                                    Giro = reader["Giro"] as string,
                                    IDTarifa = (int)reader["IDTarifa"],
                                    Tarifa = reader["Tarifa"] as string,
                                    IDEstadotoma = (int)reader["IDEstadotoma"],
                                    EstadoToma = reader["EstadoToma"] as string,
                                    Colorestado = reader["Colorestado"] as string,
                                    Mostrar = (bool)reader["Mostrar"],
                                    Region = reader["Region"] as string,
                                    Ruta = reader["Ruta"] as string,
                                    Manzana = (int)reader["Manzana"],
                                    Lote = (int)reader["Lote"],
                                    Ubicacion = reader["Ubicacion"] as string,
                                    latitud = (decimal)reader["latitud"],
                                    longitud = (decimal)reader["longitud"],
                                    IDMatcalle = (int)reader["IDMatcalle"],
                                    MatCalle = reader["MatCalle"] as string,
                                    IDMatbanqueta = (int)reader["IDMatbanqueta"],
                                    Banqueta = reader["Banqueta"] as string,
                                    IDMattoma = (int)reader["IDMattoma"],
                                    Toma = reader["Toma"] as string,
                                    Fecha = (DateTime)reader["Fecha"],
                                };
                                listado.Add(Vusuarios);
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

                                var VUsuario = new VUsuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"] as string,
                                    IDCalle = (int)reader["IDCalle"],
                                    calle = reader["calle"] as string,
                                    IDColonia = (int)reader["IDColonia"],
                                    NombreAsentamiento = reader["NombreAsentamiento"] as string,
                                    IDComunidad = (int)reader["IDComunidad"],
                                    Comunidad = reader["Comunidad"] as string,
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    Descripcion = reader["Descripcion"] as string,
                                    IDEstado = (int)reader["IDEstado"],
                                    Estado = reader["Estado"] as string,
                                    IDPais = (int)reader["IDPais"],
                                    Pais = reader["Pais"] as string,
                                    Cp = reader["Cp"] as string,
                                    numext = reader["numext"] as string,
                                    numint = reader["numint"] as string,
                                    referencias = reader["referencias"] as string,
                                    telefono = reader["telefono"] as string,
                                    TELEFONO2 = reader["TELEFONO2"] as string,
                                    email = reader["email"] as string,
                                    password = reader["password"] as string,
                                    pregsect = reader["pregsect"] as string,
                                    ressect = reader["ressect"] as string,
                                    IDUser = reader["IDUser"] as string,
                                    numlec = (int)reader["numlec"],
                                    IDGiro = (int)reader["IDGiro"],
                                    Giro = reader["Giro"] as string,
                                    IDTarifa = (int)reader["IDTarifa"],
                                    Tarifa = reader["Tarifa"] as string,
                                    IDEstadotoma = (int)reader["IDEstadotoma"],
                                    EstadoToma = reader["EstadoToma"] as string,
                                    Colorestado = reader["Colorestado"] as string,
                                    Mostrar = (bool)reader["Mostrar"],
                                    Region = reader["Region"] as string,
                                    Ruta = reader["Ruta"] as string,
                                    Manzana = (int)reader["Manzana"],
                                    Lote = (int)reader["Lote"],
                                    Ubicacion = reader["Ubicacion"] as string,
                                    latitud = (decimal)reader["latitud"],
                                    longitud = (decimal)reader["longitud"],
                                    IDMatcalle = (int)reader["IDMatcalle"],
                                    MatCalle = reader["MatCalle"] as string,
                                    IDMatbanqueta = (int)reader["IDMatbanqueta"],
                                    Banqueta = reader["Banqueta"] as string,
                                    IDMattoma = (int)reader["IDMattoma"],
                                    Toma = reader["Toma"] as string,
                                    Fecha = (DateTime)reader["Fecha"],

                                };
                                listado.Add(VUsuario);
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

       
    }

}

