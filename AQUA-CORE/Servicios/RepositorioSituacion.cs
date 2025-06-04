//REPOSITORIO COMUNIDAD
using AQUA_CORE.Models;
using AQUA_CORE.ViewsModels;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioSituacion
    {
        Task CrearAsync(CSituacion objSituacion);
        Task<IEnumerable<CSituacion>> ObtenerListado();

        Task<IEnumerable<CSituacion>> ObtenerListado(string Tipo);

        Task ModificarAsync(CSituacion objSituacion);
        Task<CSituacion> ObtenerDetalleAsync(int idSituacion);
        Task<VsituacionAlgoritmo> ObtenerDetalleV(int clave);
        Task EliminarAsync(int idSituacion);
        Task<IEnumerable<VsituacionAlgoritmo>> ObtenerListadoV();
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CSituacion> situaciones, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();

    }

    public class RepositorioSituacion : IRepositorioSituacion
    {
        private readonly string connectionString;

        public RepositorioSituacion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CSituacion>> ObtenerListado()
        {
            List<CSituacion> listado = new List<CSituacion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  situacion order by letra"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CSituacion objSituacion = new CSituacion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    Clave = (int)reader["Clave"],
                                    Letra = (string)reader["Letra"],
                                    Situacion = (string)reader["Situacion"],
                                    Algoritmo = (int)reader["Algoritmo"],
                                    Tipo = (reader["Tipo"].ToString()),
                                 

                                };

                                listado.Add(objSituacion);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<CSituacion>> ObtenerListado(string Tipo)
        {
            List<CSituacion> listado = new List<CSituacion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT Clave, Letra, Situacion, Algoritmo, Tipo FROM situacion WHERE Tipo = @Tipo ORDER BY Letra"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Tipo", Tipo);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CSituacion objSituacion = new CSituacion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    Clave = (int)reader["Clave"],
                                    Letra = (string)reader["Letra"],
                                    Situacion = (string)reader["Situacion"],
                                    Algoritmo = (int)reader["Algoritmo"],
                                    Tipo = (reader["Tipo"].ToString()),
                                  


                                };

                                listado.Add(objSituacion);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
            }

            return listado;
        }



        public async Task<IEnumerable<VsituacionAlgoritmo>> ObtenerListadoV()
        {
            List<VsituacionAlgoritmo> listado = new List<VsituacionAlgoritmo>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vsituacion_algoritmo order by letra"; // Consulta a la vista

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                VsituacionAlgoritmo objVsituacion = new VsituacionAlgoritmo
                                {
                                    Clave = reader.GetInt32("Clave"),
                                    Letra = reader.GetString("Letra"),
                                    Situacion = reader.GetString("Situacion"),
                                    IDAlgoritmo = reader.GetInt32("IDAlgoritmo"),
                                    Tipo = reader.GetString("Tipo"),
                                    Algoritmo = reader.IsDBNull(reader.GetOrdinal("Algoritmo"))
                                        ? null : reader.GetString("Algoritmo"),
                                    Accion = reader.IsDBNull(reader.GetOrdinal("Accion"))
                                        ? null : reader.GetString("Accion"),
                                    NodeMeses = reader.GetInt32("NodeMeses"),
                                    IDEstadoToma = reader.GetInt32("IDEstadoToma"),
                                    EstadoToma = reader.IsDBNull(reader.GetOrdinal("EstadoToma"))
                                        ? null : reader.GetString("EstadoToma"),
                                  
                                  
                                };

                                listado.Add(objVsituacion);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al obtener el listado de vsituacion_algoritmo: {ex.Message}");
            }

            return listado;
        }

        public async Task<VsituacionAlgoritmo> ObtenerDetalleV(int clave)
        {
            VsituacionAlgoritmo detalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vsituacion_algoritmo WHERE Clave = @Clave";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Clave", clave);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                detalle = new VsituacionAlgoritmo
                                {
                                    Clave = reader.GetInt32("Clave"),
                                    Letra = reader.GetString("Letra"),
                                    Situacion = reader.GetString("Situacion"),
                                    IDAlgoritmo = reader.GetInt32("IDAlgoritmo"),
                                    Tipo = reader.GetString("Tipo"),
                                    Algoritmo = reader.IsDBNull(reader.GetOrdinal("Algoritmo"))
                                        ? null : reader.GetString("Algoritmo"),
                                    Accion = reader.IsDBNull(reader.GetOrdinal("Accion"))
                                        ? null : reader.GetString("Accion"),
                                    NodeMeses = reader.GetInt32("NodeMeses"),
                                    IDEstadoToma = reader.GetInt32("IDEstadoToma"),
                                    EstadoToma = reader.IsDBNull(reader.GetOrdinal("EstadoToma"))
                                        ? null : reader.GetString("EstadoToma"),
                                  
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al obtener el detalle de vsituacion_algoritmo con clave {clave}: {ex.Message}");
            }

            return detalle;
        }

        public async Task CrearAsync(CSituacion objsituacion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO situacion (Situacion, Letra, Algoritmo,Tipo,Accion) VALUES (@Situacion, @Letra,@Algoritmo,@Tipo, @Accion  )";
 

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    insertCommand.Parameters.AddWithValue("@Situacion", objsituacion.Situacion);
                    insertCommand.Parameters.AddWithValue("@Algoritmo", objsituacion.Algoritmo);
                    insertCommand.Parameters.AddWithValue("@Tipo", objsituacion.Tipo);
                    insertCommand.Parameters.AddWithValue("@Accion", objsituacion.Accion);
                    insertCommand.Parameters.AddWithValue("@Letra", objsituacion.Letra);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarAsync(CSituacion objComunidades)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE  situacion SET Situacion = @situacion, Algoritmo = @Algoritmo, Tipo = @Tipo, Accion= @Accion, Letra= @Letra WHERE Clave = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objComunidades.Clave);
                        updateCommand.Parameters.AddWithValue("@situacion", objComunidades.Situacion);
                        updateCommand.Parameters.AddWithValue("@Algoritmo", objComunidades.Algoritmo);
                        updateCommand.Parameters.AddWithValue("@Tipo", objComunidades.Tipo);
                        updateCommand.Parameters.AddWithValue("@Accion", objComunidades.Accion);
                        updateCommand.Parameters.AddWithValue("@Letra", objComunidades.Letra);


                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }

        public async Task<CSituacion> ObtenerDetalleAsync(int idSituacion)
        {
            CSituacion situacionDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM situacion WHERE Clave = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", idSituacion);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                situacionDetalle = new CSituacion

                                {                           
                                    Clave = (int)reader["Clave"],
                                    Letra = (string)reader["Letra"],
                                    Situacion = (string)reader["Situacion"],
                                    Algoritmo = (int)reader["Algoritmo"],
                                    Tipo =(string) reader["Tipo"].ToString(),
                                    Accion = (string)reader["Accion"].ToString()

                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de ruta: {ex.Message}");
            }

            return situacionDetalle;
        }

        public async Task EliminarAsync(int idSituacion)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM  situacion WHERE Clave = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", idSituacion);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{idSituacion}' no existe.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error al eliminar el sector: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado al eliminar el sector: {ex.Message}");
            }
        }



        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CSituacion> situaciones, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo de Situaciones");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:D1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Situaciones";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:D2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:D3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "Clave";
                    worksheet.Cells[5, 2].Value = "Situación";
                    worksheet.Cells[5, 3].Value = "Algoritmo";
                    worksheet.Cells[5, 4].Value = "Tipo";
                    worksheet.Cells[5, 5].Value = "Accion";

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:D5"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }

                    // se Rellena la hoja de trabajo con los datos de la vista de comunidades
                    int row = 6;
                    foreach (var situacion in situaciones)
                    {
                        worksheet.Cells[row, 1].Value = situacion.Letra;
                        worksheet.Cells[row, 2].Value = situacion.Situacion;
                        worksheet.Cells[row, 3].Value = situacion.Algoritmo;

                        worksheet.Cells[row, 5].Value = situacion.Accion;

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
                // Manejar excepciones
                throw new Exception("Error al generar el catálogo de Situación en Excel", ex);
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


        // Agregar una nueva función en el servicio para obtener el nombre de la empresa
        public async Task<string> ObtenerNombreEmpresaAsync()
        {
            string nombreEmpresa = null;

            try
            {
                Console.WriteLine("Intentando obtener el nombre de la empresa...");

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    Console.WriteLine("Conexión abierta.");

                    string selectQuery = "SELECT Nombre_Empresa FROM empresa ";
                    Console.WriteLine("Query SQL: " + selectQuery);

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                nombreEmpresa = reader.GetString("Nombre_Empresa");
                                Console.WriteLine("Nombre de empresa obtenido: " + nombreEmpresa);
                            }
                            else
                            {
                                Console.WriteLine("No se encontraron filas en el resultado.");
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


    }

}
