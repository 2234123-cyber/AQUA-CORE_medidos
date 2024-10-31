using AQUA_CORE.Models.Clientes;
using AQUA_CORE.Models.Padron;
using AQUA_CORE.Models.Solicitud;
using MySqlConnector;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioVUsuario
    {
        Task CrearAsync(VUsuario VUsuario);
        Task<IEnumerable<VUsuario>> ObtenerListadoAsync();
        Task<VUsuario> ObtenerDetalleAsync(int idUsuario);
        Task ModificarAsync(VUsuario VUsuario);
        Task EliminarAsync(int idUsuario);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<VUsuario> VUsuario, string nombreEmpresa);
    }

    public class RepositorioVUsuario : IRepositorioVUsuario
    {
        private readonly string connectionString;

        public RepositorioVUsuario(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<VUsuario>> ObtenerListadoAsync()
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
                                var VUsuario = new VUsuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"] as string,
                                    IDCalle = (int)reader["IDCalle"],
                                    Nombres = reader["Nombres"] as string,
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
                                    ASressect = reader["ASressect"] as string,
                                    IDUser = reader["IDUser"] as string,
                                    numlec = (int)reader["numlec"],
                                    Numlec = (int)reader["Numlec"]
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

        public async Task<VUsuario> ObtenerDetalleAsync(int idUsuario)
        {
            VUsuario vUsuario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM VUsuario WHERE IDUsuario = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", idUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                vUsuario = new VUsuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"]?.ToString(),
                                    IDCalle = (int)reader["IDCalle"],
                                    Nombres = reader["Nombres"]?.ToString(),
                                    IDColonia = (int)reader["IDColonia"],
                                    NombreAsentamiento = reader["NombreAsentamiento"]?.ToString(),
                                    IDComunidad = (int)reader["IDComunidad"],
                                    Comunidad = reader["Comunidad"]?.ToString(),
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    Descripcion = reader["Descripcion"]?.ToString(),
                                    IDEstado = (int)reader["IDEstado"],
                                    Estado = reader["Estado"]?.ToString(),
                                    IDPais = (int)reader["IDPais"],
                                    Pais = reader["Pais"]?.ToString(),
                                    Cp = reader["Cp"]?.ToString(),
                                    numext = reader["numext"]?.ToString(),
                                    numint = reader["numint"]?.ToString(),
                                    referencias = reader["referencias"]?.ToString(),
                                    telefono = reader["telefono"]?.ToString(),
                                    TELEFONO2 = reader["TELEFONO2"]?.ToString(),
                                    email = reader["email"]?.ToString(),
                                    password = reader["password"]?.ToString(),
                                    pregsect = reader["pregsect"]?.ToString(),
                                    ASressect = reader["ASressect"]?.ToString(),
                                    IDUser = reader["IDUser"] as string,
                                    numlec = (int)reader["numlec"],
                                    Numlec = (int)reader["Numlec"]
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

        public async Task CrearAsync(VUsuario VUsuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string insertQuery = "INSERT INTO VUsuario (cuenta, NOMBRE, IDCalle, Nombres, IDColonia, NombreAsentamiento, " +
                                         "IDComunidad, Comunidad, IDMunicipio, Descripcion, IDEstado, Estado, IDPais, Pais, Cp, " +
                                         "numext, numint, referencias, telefono, TELEFONO2, email, password, pregsect, ASressect, IDUser, numlec) " +
                                         "VALUES (@cuenta, @NOMBRE, @IDCalle, @Nombres, @IDColonia, @NombreAsentamiento, " +
                                         "@IDComunidad, @Comunidad, @IDMunicipio, @Descripcion, @IDEstado, @Estado, @IDPais, @Pais, @Cp, " +
                                         "@numext, @numint, @referencias, @telefono, @TELEFONO2, @email, @password, @pregsect, @ASressect, @IDUser, @numlec)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@cuenta", VUsuario.cuenta);
                        insertCommand.Parameters.AddWithValue("@NOMBRE", VUsuario.NOMBRE);
                        insertCommand.Parameters.AddWithValue("@IDCalle", VUsuario.IDCalle);
                        insertCommand.Parameters.AddWithValue("@Nombres", VUsuario.Nombres);
                        insertCommand.Parameters.AddWithValue("@IDColonia", VUsuario.IDColonia);
                        insertCommand.Parameters.AddWithValue("@NombreAsentamiento", VUsuario.NombreAsentamiento);
                        insertCommand.Parameters.AddWithValue("@IDComunidad", VUsuario.IDComunidad);
                        insertCommand.Parameters.AddWithValue("@Comunidad", VUsuario.Comunidad);
                        insertCommand.Parameters.AddWithValue("@IDMunicipio", VUsuario.IDMunicipio);
                        insertCommand.Parameters.AddWithValue("@Descripcion", VUsuario.Descripcion);
                        insertCommand.Parameters.AddWithValue("@IDEstado", VUsuario.IDEstado);
                        insertCommand.Parameters.AddWithValue("@Estado", VUsuario.Estado);
                        insertCommand.Parameters.AddWithValue("@IDPais", VUsuario.IDPais);
                        insertCommand.Parameters.AddWithValue("@Pais", VUsuario.Pais);
                        insertCommand.Parameters.AddWithValue("@Cp", VUsuario.Cp);
                        insertCommand.Parameters.AddWithValue("@numext", VUsuario.numext);
                        insertCommand.Parameters.AddWithValue("@numint", VUsuario.numint);
                        insertCommand.Parameters.AddWithValue("@referencias", VUsuario.referencias);
                        insertCommand.Parameters.AddWithValue("@telefono", VUsuario.telefono);
                        insertCommand.Parameters.AddWithValue("@TELEFONO2", VUsuario.TELEFONO2);
                        insertCommand.Parameters.AddWithValue("@email", VUsuario.email);
                        insertCommand.Parameters.AddWithValue("@password", VUsuario.password);
                        insertCommand.Parameters.AddWithValue("@pregsect", VUsuario.pregsect);
                        insertCommand.Parameters.AddWithValue("@ASressect", VUsuario.ASressect);
                        insertCommand.Parameters.AddWithValue("@IDUser", VUsuario.IDUser);
                        insertCommand.Parameters.AddWithValue("@numlec", VUsuario.numlec);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear el usuario: {ex.Message}");
            }
        }

        public async Task ModificarAsync(VUsuario VUsuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE VUsuario SET cuenta = @cuenta, NOMBRE = @NOMBRE, IDCalle = @IDCalle, " +
                                         "Nombres = @Nombres, IDColonia = @IDColonia, NombreAsentamiento = @NombreAsentamiento, " +
                                         "IDComunidad = @IDComunidad, Comunidad = @Comunidad, IDMunicipio = @IDMunicipio, " +
                                         "Descripcion = @Descripcion, IDEstado = @IDEstado, Estado = @Estado, IDPais = @IDPais, " +
                                         "Pais = @Pais, Cp = @Cp, numext = @numext, numint = @numint, referencias = @referencias, " +
                                         "telefono = @telefono, TELEFONO2 = @TELEFONO2, email = @email, password = @password, " +
                                         "pregsect = @pregsect, ASressect = @ASressect, numlec = @numlec " +
                                         "WHERE IDUsuario = @IDUsuario";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDUsuario", VUsuario.IDUsuario);
                        updateCommand.Parameters.AddWithValue("@cuenta", VUsuario.cuenta);
                        updateCommand.Parameters.AddWithValue("@NOMBRE", VUsuario.NOMBRE);
                        updateCommand.Parameters.AddWithValue("@IDCalle", VUsuario.IDCalle);
                        updateCommand.Parameters.AddWithValue("@Nombres", VUsuario.Nombres);
                        updateCommand.Parameters.AddWithValue("@IDColonia", VUsuario.IDColonia);
                        updateCommand.Parameters.AddWithValue("@NombreAsentamiento", VUsuario.NombreAsentamiento);
                        updateCommand.Parameters.AddWithValue("@IDComunidad", VUsuario.IDComunidad);
                        updateCommand.Parameters.AddWithValue("@Comunidad", VUsuario.Comunidad);
                        updateCommand.Parameters.AddWithValue("@IDMunicipio", VUsuario.IDMunicipio);
                        updateCommand.Parameters.AddWithValue("@Descripcion", VUsuario.Descripcion);
                        updateCommand.Parameters.AddWithValue("@IDEstado", VUsuario.IDEstado);
                        updateCommand.Parameters.AddWithValue("@Estado", VUsuario.Estado);
                        updateCommand.Parameters.AddWithValue("@IDPais", VUsuario.IDPais);
                        updateCommand.Parameters.AddWithValue("@Pais", VUsuario.Pais);
                        updateCommand.Parameters.AddWithValue("@Cp", VUsuario.Cp);
                        updateCommand.Parameters.AddWithValue("@numext", VUsuario.numext);
                        updateCommand.Parameters.AddWithValue("@numint", VUsuario.numint);
                        updateCommand.Parameters.AddWithValue("@referencias", VUsuario.referencias);
                        updateCommand.Parameters.AddWithValue("@telefono", VUsuario.telefono);
                        updateCommand.Parameters.AddWithValue("@TELEFONO2", VUsuario.TELEFONO2);
                        updateCommand.Parameters.AddWithValue("@email", VUsuario.email);
                        updateCommand.Parameters.AddWithValue("@password", VUsuario.password);
                        updateCommand.Parameters.AddWithValue("@pregsect", VUsuario.pregsect);
                        updateCommand.Parameters.AddWithValue("@ASressect", VUsuario.ASressect);
                        updateCommand.Parameters.AddWithValue("@numlec", VUsuario.numlec);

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
                    string deleteQuery = "DELETE FROM VUsuario WHERE IDUsuario = @ID";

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

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<VUsuario> VUsuario, string nombreEmpresa)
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
                    foreach (var cliente in VUsuario)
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

    }
}






