using AQUA_CORE.Models;
using MySqlConnector;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioRutas
    {
        Task CrearAsync(Rutas objRutas);
        Task<IEnumerable<Rutas>> ObtenerListado();

        Task<IEnumerable<SelectListItem>> getcombo(int id);
        Task<IEnumerable<vrutas>> ObtenerListadoV();
        Task ModificarAsync(Rutas objRutas);
        Task<Rutas> ObtenerDetalleAsync(int idRutas);

        Task EliminarAsync(int id);

        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<vrutas> rutas, string nombreEmpresa);

        Task<byte[]> ObtenerLogotipoEmpresaAsync(); // Agregar este método a la interfaz
        Task<string> ObtenerNombreEmpresaAsync();

        Task<IEnumerable<vrutas>> ObtenerRutaPorRegionAsync(string rutas);

    }


    public class RepositorioRutas : IRepositorioRutas
    {
        private readonly string connectionString;

        public RepositorioRutas(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        //Método ObtenerListado
        public async Task<IEnumerable<Rutas>> ObtenerListado()
        {
            List<Rutas> listado = new List<Rutas>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM rutas";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Rutas objRutas = new Rutas
                                {
                                    id_ruta = (int)reader["id_ruta"],
                                    claveruta = reader["claveruta"] as string,
                                    Ruta = (string)reader["Ruta"],
                                    id_region = (int)reader["id_region"],
                                    TomaLec =  (string)reader["TomaLec"],
                                    Captura =  (string)reader["Captura"],
                                    Calculo =  (string)reader["Calculo"],
                                    Aplicacion = (string)reader["Aplicacion"],
                                    Cierre =  (string)reader["Cierre"]
                                    
                                };

                                listado.Add(objRutas);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de rutas: {ex.Message}");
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

                    string selectQuery = "SELECT * FROM rutas order by id_region,claveruta "; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem();
                                bool sel = false;

                                if (reader["id_ruta"].ToString() == id.ToString())
                                {
                                    sel = true;
                                }

                                // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                option.Value = (string)reader["id_ruta"];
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

        public async Task<IEnumerable<vrutas>> ObtenerListadoV()
        {
            List<vrutas> listado = new List<vrutas>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vrutas order by Region,claveruta"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vrutas objComunidades = new vrutas
                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)
                                    id_ruta = (int)reader["id_ruta"],
                                    claveruta = (string)reader["claveruta"],
                                    Ruta = (string)reader["Ruta"],
                                    id_region = (int)reader["id_region"],
                                    REGION = (string)reader["REGION"],
                                    TomaLec = (vTomaLecEnum)Enum.Parse(typeof(vTomaLecEnum), (string)reader["TomaLec"]),
                                    Captura = (vCapturaEnum)Enum.Parse(typeof(vCapturaEnum), (string)reader["Captura"]),
                                    Calculo = (vCalculoEnum)Enum.Parse(typeof(vCalculoEnum), (string)reader["Calculo"]),
                                    Aplicacion = (vAplicacionEnum)Enum.Parse(typeof(vAplicacionEnum), (string)reader["Aplicacion"]),
                                    Cierre = (vCierreEnum)Enum.Parse(typeof(vCierreEnum), (string)reader["Cierre"])

                                };

                                listado.Add(objComunidades);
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
        public async Task<IEnumerable<vrutas>> ObtenerRutaPorRegionAsync(string rutas)
        {
            var ruta = new List<vrutas>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vrutas WHERE REGION = @REGION";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@REGION", rutas);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                ruta.Add(new vrutas
                                {
                                    id_ruta = (int)reader["id_ruta"],
                                    claveruta = (string)reader["claveruta"],
                                    Ruta = (string)reader["Ruta"],
                                    REGION = (string)reader["REGION"],
                                    TomaLec = (vTomaLecEnum)Enum.Parse(typeof(vTomaLecEnum), (string)reader["TomaLec"]),
                                    Captura = (vCapturaEnum)Enum.Parse(typeof(vCapturaEnum), (string)reader["Captura"]),
                                    Calculo = (vCalculoEnum)Enum.Parse(typeof(vCalculoEnum), (string)reader["Calculo"]),
                                    Aplicacion = (vAplicacionEnum)Enum.Parse(typeof(vAplicacionEnum), (string)reader["Aplicacion"]),
                                    Cierre = (vCierreEnum)Enum.Parse(typeof(vCierreEnum), (string)reader["Cierre"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener la ruta: {ex.Message}");
                throw;
            }

            return ruta;
        }



        public async Task CrearAsync(Rutas objRutas)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO rutas (Ruta, id_region, claveruta, TomaLec, Captura, Calculo, Aplicacion, Cierre) VALUES (@Value2, @Value3,@claveruta, @Value4, @Value5, @Value6, @Value7, @Value8)";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    // Convertir enums a string
                    insertCommand.Parameters.AddWithValue("@Value2", objRutas.Ruta);
                    insertCommand.Parameters.AddWithValue("@claveruta", objRutas.claveruta);
                    insertCommand.Parameters.AddWithValue("@Value3", objRutas.id_region);
                    insertCommand.Parameters.AddWithValue("@Value4", "N"); // Convertir a string asi se asegura que se inserten los datos correctamente
                    insertCommand.Parameters.AddWithValue("@Value5","N");  
                    insertCommand.Parameters.AddWithValue("@Value6","N");  
                    insertCommand.Parameters.AddWithValue("@Value7","N");
                    insertCommand.Parameters.AddWithValue("@Value8","N"); 

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarAsync(Rutas objRutas)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE rutas SET Ruta = @Value2, id_region = @Value3, claveruta=@claveruta, TomaLec = @Value4,Captura = @Value5, Calculo = @Value6,Aplicacion = @Value7, Cierre = @Value8 WHERE id_ruta = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objRutas.id_ruta);
                        updateCommand.Parameters.AddWithValue("@claveruta", objRutas.claveruta);
                        updateCommand.Parameters.AddWithValue("@Value2", objRutas.Ruta);
                        updateCommand.Parameters.AddWithValue("@Value3", objRutas.id_region);
                        updateCommand.Parameters.AddWithValue("@Value4", objRutas.TomaLec);
                        updateCommand.Parameters.AddWithValue("@Value5", objRutas.Captura);
                        updateCommand.Parameters.AddWithValue("@Value6", objRutas.Calculo);
                        updateCommand.Parameters.AddWithValue("@Value7", objRutas.Aplicacion);
                        updateCommand.Parameters.AddWithValue("@Value8", objRutas.Cierre);



                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }

        public async Task EliminarAsync(int idRutas)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM rutas WHERE id_ruta = @Id";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Id", idRutas);

                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar ruta: {ex.Message}");
            }
        }

        public async Task<Rutas> ObtenerDetalleAsync(int idRutas)
        {
            Rutas rutaDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM rutas WHERE id_ruta = @Id";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Id", idRutas);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                rutaDetalle = new Rutas
                                {
                                    id_ruta = (int)reader["id_ruta"],
                                    Ruta = (string)reader["Ruta"],
                                    claveruta = (string)reader["claveruta"],
                                    id_region = (int)reader["id_region"],
                                    TomaLec = (string)reader["TomaLec"],
                                    Captura = (string)reader["Captura"],
                                    Calculo = (string)reader["Calculo"],
                                    Aplicacion =  (string)reader["Aplicacion"],
                                    Cierre =     (string)reader["Cierre"],
                                    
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

            return rutaDetalle;
        }


        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<vrutas> rutas, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Rutas");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:H1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Rutas";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:H2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:H3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "ID Ruta";
                    worksheet.Cells[5, 2].Value = "Clave";
                    worksheet.Cells[5, 3].Value = "Ruta";
                    worksheet.Cells[5, 4].Value = "Región";
                    worksheet.Cells[5, 5].Value = "Toma de Lectura";
                    worksheet.Cells[5, 6].Value = "Captura";
                    worksheet.Cells[5, 7].Value = "Calculo";
                    worksheet.Cells[5, 8].Value = "Aplicación";
                    worksheet.Cells[5, 9].Value = "Cierre";

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:H5"])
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
                    foreach (var ruta in rutas)
                    {
                        worksheet.Cells[row, 1].Value = ruta.id_ruta;
                        worksheet.Cells[row, 2].Value = ruta.claveruta;
                        worksheet.Cells[row, 3].Value = ruta.Ruta;
                        worksheet.Cells[row, 4].Value = ruta.REGION;
                        worksheet.Cells[row, 5].Value = ruta.TomaLec;
                        worksheet.Cells[row, 6].Value = ruta.Captura;
                        worksheet.Cells[row, 7].Value = ruta.Calculo;
                        worksheet.Cells[row, 8].Value = ruta.Aplicacion;
                        worksheet.Cells[row, 9].Value = ruta.Cierre;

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
                throw new Exception("Error al generar el catálogo de Rutas en Excel", ex);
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

                    string selectQuery = "SELECT Nombre_Empresa FROM empresa";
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


