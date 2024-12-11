using AQUA_CORE.Models;
using AQUA_CORE.Models.Comercial;
using MySql.Data.MySqlClient;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using Document = iText.Layout.Document;

namespace AQUA_CORE.Servicios.Comercial 
{

    public interface IRepositorioOtrosCobros
    {
        Task CrearAsync(OtrosCobros objcobros);
        Task EliminarAsync(int ID);
        Task ModificarAsync(OtrosCobros objcobros);
        Task<IEnumerable<OtrosCobros>> ObtenerListado();
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<OtrosCobros> otoscobros, string nombreEmpresa);

        Task<OtrosCobros> ObtenerDetalleAsync(int ID);
    }
    public class RepositorioOtrosCobros : IRepositorioOtrosCobros
    {

        private readonly string connectionString;

        public RepositorioOtrosCobros(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<OtrosCobros>> ObtenerListado()
        {
            List<OtrosCobros> listado = new List<OtrosCobros>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM OtrosCobros"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                OtrosCobros objcobros = new OtrosCobros

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    ID = (int)reader["ID"],
                                    IDUsuario = (int)reader["IDUsuario"],
                                    IDconcepto = (int)reader["IDconcepto"],
                                    Tieneiva = (bool)reader["Tieneiva"],
                                    Subtotal = (decimal)reader["Subtotal"],
                                    Total = (decimal)reader["Total"],
                                    Subtotalresta = (decimal)reader["Subtotalresta"],
                                    Totalresta = (decimal)reader["Totalresta"],
                                    


                                };

                                listado.Add(objcobros);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al obtener listado: {ex.Message}");
            }

            return listado;
        }


        public async Task CrearAsync(OtrosCobros objcobros)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Agregar comas para separar los valores en la consulta
                string insertQuery = "INSERT INTO otrosCobros (IDUsuario, IDconcepto, Tieneiva, Subtotal, Total, Subtotalresta, Totalresta) " +
                                     "VALUES (@IDUsuario, @IDconcepto, @Tieneiva, @Subtotal, @Total, @Subtotalresta, @Totalresta)";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    // Asignar valores a los parámetros
                    
                    insertCommand.Parameters.AddWithValue("@IDUsuario", objcobros.IDUsuario);
                    insertCommand.Parameters.AddWithValue("@IDconcepto", objcobros.IDconcepto);
                    insertCommand.Parameters.AddWithValue("@Tieneiva", objcobros.Tieneiva);
                    insertCommand.Parameters.AddWithValue("@Subtotal", objcobros.Subtotal);
                    insertCommand.Parameters.AddWithValue("@Total", objcobros.Total);
                    insertCommand.Parameters.AddWithValue("@Subtotalresta", objcobros.Subtotalresta);
                    insertCommand.Parameters.AddWithValue("@Totalresta", objcobros.Totalresta);

                    // Ejecutar el comando
                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }



        public async Task ModificarAsync(OtrosCobros objcobros)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE otrosCobros SET IDUsuario = @IDUsuario, IDconcepto  = @IDconcepto, Tieneiva = @Tieneiva, Subtotal = @Subtotal, Total = @Total, Subtotalresta = @Subtotalresta, Totalresta = @Totalresta WHERE ID = @ID";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@ID", objcobros.ID);
                        updateCommand.Parameters.AddWithValue("@IDUsuario", objcobros.IDUsuario);
                        updateCommand.Parameters.AddWithValue("@IDconcepto", objcobros.IDconcepto);
                        updateCommand.Parameters.AddWithValue("@Tieneiva", objcobros.Tieneiva);
                        updateCommand.Parameters.AddWithValue("@Subtotal", objcobros.Subtotal);
                        updateCommand.Parameters.AddWithValue("@Total", objcobros.Total);
                        updateCommand.Parameters.AddWithValue("@Subtotalresta", objcobros.Subtotalresta);
                        updateCommand.Parameters.AddWithValue("@Totalresta", objcobros.Totalresta);





                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar el registro: {ex.Message}");
            }
        }


        public async Task<OtrosCobros> ObtenerDetalleAsync(int ID)
        {
            OtrosCobros paisDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM otrosCobros WHERE IDUsuario = @IDUsuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDUsuario", ID);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                paisDetalle = new OtrosCobros

                                {
                                    ID = (int)reader["ID"],
                                    IDUsuario = (int)reader["IDUsuario"],
                                    IDconcepto = (int)reader["IDconcepto"],
                                    Tieneiva = (bool)reader["Tieneiva"],
                                    Subtotal = (decimal)reader["Subtotal"],
                                    Total = (decimal)reader["Total"],
                                    Subtotalresta = (decimal)reader["Subtotalresta"],
                                    Totalresta = (decimal)reader["Totalresta"]
                                    
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener los detalles: {ex.Message}");
            }

            return paisDetalle;
        }


        public async Task EliminarAsync(int ID)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM OtrosCobros WHERE IDPais = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", ID);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{ID}' no existe.");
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


        ////////////////////////////
        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<OtrosCobros> otoscobros, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo de OtrosCobros ");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:D1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Paises";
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
                    worksheet.Cells[5, 1].Value = "IDUsuario";
                    worksheet.Cells[5, 2].Value = "IDconcepto";
                    worksheet.Cells[5, 3].Value = "Tieneiva";
                    worksheet.Cells[5, 4].Value = "Subtotal";
                    worksheet.Cells[5, 5].Value = "Total";
                    worksheet.Cells[5, 6].Value = "Subtotalresta";
                    worksheet.Cells[5, 7].Value = "Totalresta";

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
                    foreach (var algo in otoscobros)
                    {
                        worksheet.Cells[row, 1].Value = algo.IDUsuario;
                        worksheet.Cells[row, 2].Value = algo.IDconcepto;
                        worksheet.Cells[row, 1].Value = algo.Tieneiva;
                        worksheet.Cells[row, 3].Value = algo.Subtotal;
                        worksheet.Cells[row, 4].Value = algo.Total;
                        worksheet.Cells[row, 5].Value = algo.Subtotalresta;
                        worksheet.Cells[row, 6].Value = algo.Totalresta;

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
                throw new Exception("Error al generar el catálogo de Algoritmo en Excel", ex);
            }
        }


    }
}
