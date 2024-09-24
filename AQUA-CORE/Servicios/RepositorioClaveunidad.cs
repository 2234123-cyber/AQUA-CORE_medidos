//REPOSITORIO COMUNIDAD
using AQUA_CORE.Models;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioClaveunidad
    {
        Task CrearAsync(CClaveunidad objClaveunidad);
        Task<IEnumerable<CClaveunidad>> ObtenerListado();

        Task<IEnumerable<SelectListItem>> getcombo(int id);


        Task ModificarAsync(CClaveunidad objClaveunidad);
        Task<CClaveunidad> ObtenerDetalleAsync(string idClaveunidad);
        Task EliminarAsync(string idClaveunidad);

        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CClaveunidad> claveunidad, string nombreEmpresa);

        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();

    }

    public class RepositorioClaveunidad : IRepositorioClaveunidad
    {
        private readonly string connectionString;

        public RepositorioClaveunidad(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CClaveunidad>> ObtenerListado()
        {
            List<CClaveunidad> listado = new List<CClaveunidad>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_claveunidad_sat"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CClaveunidad objClaveunidad = new CClaveunidad

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDClaveUnidad = (int)reader["IDClaveUnidad"],
                                    ClaveUnidad = (string)reader["ClaveUnidad"],
                                    Nombre = (string)reader["Nombre"],
                                    Tipo = (string)reader["Tipo"]

                                };

                                listado.Add(objClaveunidad);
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

                    string selectQuery = "SELECT * FROM c_claveunidad_sat order by "; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem();
                                bool sel = false;

                                if (reader["IDClaveUnidad"].ToString() == id.ToString())
                                {
                                    sel = true;
                                }

                                // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                option.Value = (string)reader["IDClaveUnidad"];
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



        public async Task CrearAsync(CClaveunidad objClaveunidad)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO c_claveunidad_sat (ClaveUnidad, Nombre,Tipo) VALUES (@Value2, @Value3,@Value4)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    //insertCommand.Parameters.AddWithValue("@Value1", objClaveunidad.IDClaveUnidad);
                    insertCommand.Parameters.AddWithValue("@Value2", objClaveunidad.ClaveUnidad);
                    insertCommand.Parameters.AddWithValue("@Value3", objClaveunidad.Nombre);
                    insertCommand.Parameters.AddWithValue("@Value4", objClaveunidad.Tipo);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarAsync(CClaveunidad objClaveunidad)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE c_claveunidad_sat SET ClaveUnidad = @Value2, Nombre = @Value3 , Tipo = @Value4 WHERE IDClaveUnidad = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objClaveunidad.IDClaveUnidad);
                        updateCommand.Parameters.AddWithValue("@Value2", objClaveunidad.ClaveUnidad);
                        updateCommand.Parameters.AddWithValue("@Value3", objClaveunidad.Nombre);
                        updateCommand.Parameters.AddWithValue("@Value4", objClaveunidad.Tipo);


                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<CClaveunidad> ObtenerDetalleAsync(string idClaveunidad)
        {
            CClaveunidad claveunidadDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  c_claveunidad_sat WHERE IDClaveUnidad = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", idClaveunidad);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                claveunidadDetalle = new CClaveunidad

                                {

                                    IDClaveUnidad = (int)reader["IDClaveUnidad"],
                                    ClaveUnidad = (string)reader["ClaveUnidad"],
                                    Nombre = (string)reader["Nombre"],
                                    Tipo = (string)reader["Tipo"]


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

            return claveunidadDetalle;
        }

        public async Task EliminarAsync(string idClaveunidad)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM  c_claveunidad_sat WHERE IDClaveUnidad = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", idClaveunidad);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{idClaveunidad}' no existe.");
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


        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CClaveunidad> claveunidad, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo de Clave Unidad");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:E1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Clave Unidad";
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
                    worksheet.Cells[5, 1].Value = "ID Clave Unidad";
                    worksheet.Cells[5, 2].Value = "Clave Unidad";
                    worksheet.Cells[5, 3].Value = "Nombre";
                    worksheet.Cells[5, 4].Value = "Tipo";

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
                    foreach (var unidad in claveunidad)
                    {
                        worksheet.Cells[row, 1].Value = unidad.IDClaveUnidad;
                        worksheet.Cells[row, 2].Value = unidad.ClaveUnidad;
                        worksheet.Cells[row, 3].Value = unidad.Nombre;
                        worksheet.Cells[row, 4].Value = unidad.Tipo;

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
                throw new Exception("Error al generar el catálogo Clave Unidad en Excel", ex);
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
