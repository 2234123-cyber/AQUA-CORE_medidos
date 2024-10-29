//REPOSITORIO Forma de Pago
using AQUA_CORE.Models;
using AQUA_CORE.Models.Cfdi;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioFormaPago
    {
        Task CrearAsync(CFormapago objFormaPago);
        Task<IEnumerable<CFormapago>> ObtenerListado();

        Task<IEnumerable<SelectListItem>> getcombo(int id);

        Task ModificarAsync(CFormapago objFormaPago);
        Task<CFormapago> ObtenerDetalleAsync(int idFormaPago);
        Task EliminarAsync(int idFormaPago);

        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CFormapago> formapago, string nombreEmpresa);

        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();

        Task<ClsDatoString> ObtenerClaveFormaPagoAsync(string idFormaPago);

    }

    public class RepositorioFormaPago : IRepositorioFormaPago
    {
        private readonly string connectionString;

        public RepositorioFormaPago(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CFormapago>> ObtenerListado()
        {
            List<CFormapago> listado = new List<CFormapago>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  c_formapago"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CFormapago objFormaPago = new CFormapago

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    ClaveFormaPago = (string)reader["ClaveFormaPago"],
                                    Descripcion = (string)reader["Descripcion"]

                                };

                                listado.Add(objFormaPago);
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

        public async Task<IEnumerable<SelectListItem>> getcombo(int id)
        {
            List<SelectListItem> listado = new List<SelectListItem>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_formapago order by descripcion"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem();
                                bool sel = false;

                                if (reader["IDFormaPago"].ToString() == id.ToString())
                                {
                                    sel = true;
                                }

                                // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                option.Value = reader["IDFormaPago"].ToString();
                                option.Text = (string)reader["Descripcion"];
                                option.Selected = sel;



                                listado.Add(option);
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

        public async Task CrearAsync(CFormapago objFormaPago)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO  c_formapago (ClaveFormaPago, Descripcion) VALUES (@Value2, @Value3)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    insertCommand.Parameters.AddWithValue("@Value2", objFormaPago.ClaveFormaPago);
                    insertCommand.Parameters.AddWithValue("@Value3", objFormaPago.Descripcion);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarAsync(CFormapago objFormaPago)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE  c_formapago SET ClaveFormaPago = @Value2, Descripcion = @Value3 WHERE IDFormaPago = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objFormaPago.IDFormaPago);
                        updateCommand.Parameters.AddWithValue("@Value2", objFormaPago.ClaveFormaPago);
                        updateCommand.Parameters.AddWithValue("@Value3", objFormaPago.Descripcion);



                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<CFormapago> ObtenerDetalleAsync(int idFormaPago)
        {
            CFormapago formapagoDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  c_formapago WHERE IDFormaPago = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", idFormaPago);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                formapagoDetalle = new CFormapago

                                {

                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    ClaveFormaPago = (string)reader["ClaveFormaPago"],
                                    Descripcion = (string)reader["Descripcion"]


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

            return formapagoDetalle;
        }


        public async Task EliminarAsync(int idFormaPago)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM  c_formapago WHERE IDFormaPago = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", idFormaPago);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{idFormaPago}' no existe.");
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


        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CFormapago> formapago, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Forma de Pago");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:E1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Forma de Pago";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:E2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:E3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "ID Forma de Pago";
                    worksheet.Cells[5, 2].Value = "Clave Forma de Pago";
                    worksheet.Cells[5, 3].Value = "Descripción";

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:C5"])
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
                    foreach (var formaspago in formapago)
                    {
                        worksheet.Cells[row, 1].Value = formaspago.IDFormaPago;
                        worksheet.Cells[row, 2].Value = formaspago.ClaveFormaPago;
                        worksheet.Cells[row, 3].Value = formaspago.Descripcion;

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
                throw new Exception("Error al generar el catálogo de comunidades en Excel", ex);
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


        public async Task<ClsDatoString> ObtenerClaveFormaPagoAsync(string idFormaPago)
        {
            ClsDatoString claveMetodoPago = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Consulta SQL para obtener la clave del método de pago
                    string selectQuery = "SELECT ClaveFormaPago AS Dato FROM c_formapago WHERE IDFormaPago = @IDFormaPago";

                    using (MySqlCommand selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        // Parámetro para evitar SQL Injection
                        selectCommand.Parameters.AddWithValue("@IDFormaPago", idFormaPago);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                // Asignar el valor a la clase ClsDatoString
                                claveMetodoPago = new ClsDatoString
                                {
                                    Dato = reader["Dato"] as string
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener clave del método de pago: {ex.Message}");
            }

            return claveMetodoPago;
        }


    }

}
