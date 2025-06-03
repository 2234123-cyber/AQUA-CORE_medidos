using AQUA_CORE.Helpers;
using AQUA_CORE.Models;
using AQUA_CORE.Models.Lecturas;
using AQUA_CORE.Models.Padron;
using AQUA_CORE.ViewModels.Facturacion;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.StyledXmlParser.Jsoup.Select;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicio.Lecturas
{

    public interface IRepositorioLecturas
    {
        Task CrearAsync(lecturas objLectura);
        Task<IEnumerable<lecturas>> ObtenerListado(int cuenta);

        Task ModificarAsync(lecturas objLectura);
        Task<lecturas> ObtenerDetalleAsync(int Id);
        Task EliminarAsync(int id);

        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<lecturas> lectura, string nombreEmpresa, string Titulo);

        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();

        Task<bool> ActualizarLecturaAsync(lecturas objLectura);
        Task<bool> ActualizadeMasivaAsync(lecturas objLectura);
        Task<bool> ActualizarLecturalleonAsync(lecturas objLectura);
        Task<int?> ObtenerCuentaActualAsync(int cuentaAnterior);

        Task GenerarLecturasMasivasAsync(FiltroLecturasMasivasViewModel modelo );
        Task<IEnumerable<lecturas>> ObtenerLecturasPorPeriodoAsync(int mes, int anio, int region, int ruta);
        Task<IEnumerable<lecturas>> ObtenerPorCuenta(int cuenta);

    }

    public class RepositorioLecturas : IRepositorioLecturas
    {
        private readonly string connectionString;

        public RepositorioLecturas(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<lecturas>> ObtenerListado(int cuenta)
        {
            List<lecturas> listado = new List<lecturas>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM lecturas  where cuenta=@cuenta order by valornummes(mes,an_per) desc"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Cuenta", cuenta);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                lecturas objLectura = new lecturas

                                //{
                                //    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                //    Id = (int)reader["Id"],
                                //    Cuenta = (int)reader["Cuenta"],
                                //    Comunidad = (string)reader["Comunidad"],
                                //    Colonia = (string)reader["Colonia"],
                                //    Tarifa = (string)reader["Tarifa"],
                                //    An_per = (int)reader["An_per"],
                                //    Mes = (string)reader["Mes"],
                                //    Lectura_anterior = (int)reader["Lectura_anterior"],
                                //    Lectura_actual = (int)reader["Lectura_actual"],
                                //    Consumom3 = (int)reader["Consumom3"],
                                //    SituacionPadron = (string)reader["SituacionPadron"],
                                //    SituacionHidrometro = (string)reader["SituacionHidrometro"],
                                //    SituacionMedicion = (string)reader["SituacionMedicion"],
                                //    Monto = (decimal)reader["Monto"]

                                //};
                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    Id = (int)reader["Id"],
                                    Cuenta = (int)reader["Cuenta"],
                                  
                                    An_per = (int)reader["An_per"],
                                    Mes = (string)reader["Mes"],
                                    Lectura_anterior = (int)reader["lectant"],
                                    Lectura_actual = (int)reader["lectura"],
                                    Consumom3 = (int)reader["Consumo"],
                                  
                                    Monto = (decimal)reader["Monto"]

                                };

                                listado.Add(objLectura);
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

        public async Task CrearAsync(lecturas objLectura)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO lecturas ( Id, Cuenta, Comunidad, Colonia,Tarifa,An_per,Mes,Lectura_anterior,Lectura_actual,Consumom3,SituacionPadron,SituacionHidrometro,SituacionMedicion,Monto) VALUES ( @Id,  @Cuenta,  @Comunidad,  @Colonia, @Tarifa, @An_per, @Mes, @Lectura_anterior, @Lectura_actual, @Consumom3, @SituacionPadron, @SituacionHidrometro, @SituacionMedicion, @Monto)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Id", objLectura.Id);
                    insertCommand.Parameters.AddWithValue("@Cuenta", objLectura.Cuenta);
                    insertCommand.Parameters.AddWithValue("@Comunidad", objLectura.Comunidad);
                    insertCommand.Parameters.AddWithValue("@Colonia", objLectura.Colonia);
                    insertCommand.Parameters.AddWithValue("@Tarifa", objLectura.Tarifa);
                    insertCommand.Parameters.AddWithValue("@An_per", objLectura.An_per);
                    insertCommand.Parameters.AddWithValue("@Mes", objLectura.Mes);
                    insertCommand.Parameters.AddWithValue("@Lectura_anterior", objLectura.Lectura_anterior);
                    insertCommand.Parameters.AddWithValue("@Lectura_actual", objLectura.Lectura_actual);
                    insertCommand.Parameters.AddWithValue("@Consumom3", objLectura.Consumom3);
                    insertCommand.Parameters.AddWithValue("@SituacionPadron", objLectura.SituacionPadron);
                    insertCommand.Parameters.AddWithValue("@SituacionHidrometro", objLectura.SituacionHidrometro);
                    insertCommand.Parameters.AddWithValue("@SituacionMedicion", objLectura.SituacionMedicion);
                    insertCommand.Parameters.AddWithValue("@Monto", objLectura.Monto);
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }

        public async Task ModificarAsync(lecturas objLectura)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE lecturas SET 
    Comunidad = @Comunidad, 
    Colonia = @Colonia,
    Tarifa = @Tarifa,
    An_per = @An_per,
    Mes = @Mes,
    Lectura_anterior = @Lectura_anterior,
    Lectura_actual = @Lectura_actual,
    Consumom3 = @Consumom3,
    SituacionPadron = @SituacionPadron,
    SituacionHidrometro = @SituacionHidrometro,
    SituacionMedicion = @SituacionMedicion,
    Monto = @Monto
WHERE Id = @Id";



                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Id", objLectura.Id);
                        updateCommand.Parameters.AddWithValue("@Cuenta", objLectura.Cuenta);
                        updateCommand.Parameters.AddWithValue("@Comunidad", objLectura.Comunidad);
                        updateCommand.Parameters.AddWithValue("@Colonia", objLectura.Colonia);
                        updateCommand.Parameters.AddWithValue("@Tarifa", objLectura.Tarifa);
                        updateCommand.Parameters.AddWithValue("@An_per", objLectura.An_per);
                        updateCommand.Parameters.AddWithValue("@Mes", objLectura.Mes);
                        updateCommand.Parameters.AddWithValue("@Lectura_anterior", objLectura.Lectura_anterior);
                        updateCommand.Parameters.AddWithValue("@Lectura_actual", objLectura.Lectura_actual);
                        updateCommand.Parameters.AddWithValue("@Consumom3", objLectura.Consumom3);
                        updateCommand.Parameters.AddWithValue("@SituacionPadron", objLectura.SituacionPadron);
                        updateCommand.Parameters.AddWithValue("@SituacionHidrometro", objLectura.SituacionHidrometro);
                        updateCommand.Parameters.AddWithValue("@SituacionMedicion", objLectura.SituacionMedicion);
                        updateCommand.Parameters.AddWithValue("@Monto", objLectura.Monto);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar la Lectura: {ex.Message}");
            }
        }
        public async Task ModificarleonAsync(lecturas objLectura)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE lecturas SET 
   
    An_per = @An_per,
    Mes = @Mes,
    lactant = @Lectura_anterior,
    lectura = @Lectura_actual,
    Consumo = @Consumom3,
    
    Monto = @Monto
WHERE Id = @Id";



                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Id", objLectura.Id);
                        updateCommand.Parameters.AddWithValue("@Cuenta", objLectura.Cuenta);
                        updateCommand.Parameters.AddWithValue("@Comunidad", objLectura.Comunidad);
                        updateCommand.Parameters.AddWithValue("@Colonia", objLectura.Colonia);
                        updateCommand.Parameters.AddWithValue("@Tarifa", objLectura.Tarifa);
                        updateCommand.Parameters.AddWithValue("@An_per", objLectura.An_per);
                        updateCommand.Parameters.AddWithValue("@Mes", objLectura.Mes);
                        updateCommand.Parameters.AddWithValue("@Lectura_anterior", objLectura.Lectura_anterior);
                        updateCommand.Parameters.AddWithValue("@Lectura_actual", objLectura.Lectura_actual);
                        updateCommand.Parameters.AddWithValue("@Consumom3", objLectura.Consumom3);
                        updateCommand.Parameters.AddWithValue("@SituacionPadron", objLectura.SituacionPadron);
                        updateCommand.Parameters.AddWithValue("@SituacionHidrometro", objLectura.SituacionHidrometro);
                        updateCommand.Parameters.AddWithValue("@SituacionMedicion", objLectura.SituacionMedicion);
                        updateCommand.Parameters.AddWithValue("@Monto", objLectura.Monto);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar la Lectura: {ex.Message}");
            }
        }


        public async Task<lecturas> ObtenerDetalleAsync(int Id)
        {
            lecturas lecturadetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM lecturas WHERE Id =@Id ";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Id", Id);


                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                lecturadetalle = new lecturas

                                {
                                    Id = (int)reader["Id"],
                                    Cuenta = (int)reader["Cuenta"],
                                    Comunidad = (string)reader["Comunidad"],
                                    Colonia = (string)reader["Colonia"],
                                    Tarifa = (string)reader["Tarifa"],
                                    An_per = (int)reader["An_per"],
                                    Mes = (string)reader["Mes"],
                                    Lectura_anterior = (int)reader["Lectura_anterior"],
                                    Lectura_actual = (int)reader["Lectura_actual"],
                                    Consumom3 = (int)reader["Consumom3"],
                                    SituacionPadron = (string)reader["SituacionPadron"],
                                    SituacionHidrometro = (string)reader["SituacionHidrometro"],
                                    SituacionMedicion = (string)reader["SituacionMedicion"],
                                    Monto = (decimal)reader["Monto"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de lectura: {ex.Message}");
            }

            return lecturadetalle;
        }

        public async Task EliminarAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM Lecturas WHERE Id =@Id";


                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@id", id);

                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"la lectura con la clave '{id}' no existe.");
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



        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<lecturas> lectura, string nombreEmpresa, string Titulo)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo de lecturas");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:D1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de lecturas " + Titulo;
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
                    worksheet.Cells[5, 1].Value = "Cuenta";
                    worksheet.Cells[5, 2].Value = "Comunidad";
                    worksheet.Cells[5, 3].Value = "Colonia";
                    worksheet.Cells[5, 4].Value = "Tarifa";
                    worksheet.Cells[5, 5].Value = "An_per";
                    worksheet.Cells[5, 6].Value = "Mes";
                    worksheet.Cells[5, 7].Value = "Lectura_anterior";
                    worksheet.Cells[5, 8].Value = "Lectura_actual";
                    worksheet.Cells[5, 9].Value = "Consumom3";
                    worksheet.Cells[5, 10].Value = "SituacionPadron";
                    worksheet.Cells[5, 11].Value = "SituacionHidrometro";
                    worksheet.Cells[5, 12].Value = "SituacionMedicion";
                    worksheet.Cells[5, 13].Value = "Monto";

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
                    foreach (var lecturas in lectura)
                    {
                        worksheet.Cells[row, 1].Value = lecturas.Cuenta;
                        worksheet.Cells[row, 2].Value = lecturas.Comunidad;
                        worksheet.Cells[row, 3].Value = lecturas.Colonia;
                        worksheet.Cells[row, 4].Value = lecturas.Tarifa;
                        worksheet.Cells[row, 5].Value = lecturas.An_per;
                        worksheet.Cells[row, 6].Value = lecturas.Mes;
                        worksheet.Cells[row, 7].Value = lecturas.Lectura_anterior;
                        worksheet.Cells[row, 8].Value = lecturas.Lectura_actual;
                        worksheet.Cells[row, 9].Value = lecturas.Consumom3;
                        worksheet.Cells[row, 10].Value = lecturas.SituacionPadron;
                        worksheet.Cells[row, 11].Value = lecturas.SituacionHidrometro;
                        worksheet.Cells[row, 12].Value = lecturas.SituacionMedicion;
                        worksheet.Cells[row, 13].Value = lecturas.Monto;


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
                throw new Exception("Error al generar el catálogo de Lecturas en Excel", ex);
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


        public async Task<bool> ActualizarLecturaAsync(lecturas objLectura)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Consulta SQL para actualizar la lectura
                    string updateQuery = @"UPDATE Lecturas 
                                       SET Cuenta = @Cuenta, 
                                           Comunidad = @Comunidad, 
                                           Colonia = @Colonia, 
                                           Tarifa = @Tarifa, 
                                           An_per = @An_per, 
                                           Mes = @Mes, 
                                           Lectura_anterior = @Lectura_anterior, 
                                           Lectura_actual = @Lectura_actual, 
                                           Consumom3 = @Consumom3, 
                                           SituacionPadron = @SituacionPadron, 
                                           SituacionHidrometro = @SituacionHidrometro, 
                                           SituacionMedicion = @SituacionMedicion, 
                                           Monto = @Monto 
                                       WHERE Id = @Id";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        // Agregar los parámetros
                        updateCommand.Parameters.AddWithValue("@Id", objLectura.Id);
                        updateCommand.Parameters.AddWithValue("@Cuenta", objLectura.Cuenta); // Aquí asumo que el nombre en el modelo es 'NumeroCuenta'
                        updateCommand.Parameters.AddWithValue("@Comunidad", objLectura.Comunidad);
                        updateCommand.Parameters.AddWithValue("@Colonia", objLectura.Colonia);
                        updateCommand.Parameters.AddWithValue("@Tarifa", objLectura.Tarifa);
                        updateCommand.Parameters.AddWithValue("@An_per", objLectura.An_per);
                        updateCommand.Parameters.AddWithValue("@Mes", objLectura.Mes);
                        updateCommand.Parameters.AddWithValue("@Lectura_anterior", objLectura.Lectura_anterior);
                        updateCommand.Parameters.AddWithValue("@Lectura_actual", objLectura.Lectura_actual);
                        updateCommand.Parameters.AddWithValue("@Consumom3", objLectura.Consumom3);
                        updateCommand.Parameters.AddWithValue("@SituacionPadron", objLectura.SituacionPadron);
                        updateCommand.Parameters.AddWithValue("@SituacionHidrometro", objLectura.SituacionHidrometro);
                        updateCommand.Parameters.AddWithValue("@SituacionMedicion", objLectura.SituacionMedicion);
                        updateCommand.Parameters.AddWithValue("@Monto", objLectura.Monto);

                        // Ejecutar la actualización en la base de datos
                        var result = await updateCommand.ExecuteNonQueryAsync();

                        // Si la actualización fue exitosa (se modificaron filas)
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar la Lectura: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ActualizadeMasivaAsync(lecturas objLectura)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Consulta SQL para actualizar la lectura
                    string updateQuery = @"UPDATE Lecturas 
                                       SET 
                                           
                                           Lectura_anterior = @Lectura_anterior, 
                                           Lectura_actual = @Lectura_actual, 
                                           Consumom3 = @Consumom3, 
                                           SituacionPadron = @SituacionPadron, 
                                           SituacionHidrometro = @SituacionHidrometro, 
                                           SituacionMedicion = @SituacionMedicion 
                                         
                                       WHERE Id = @Id";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        // Agregar los parámetros
                        updateCommand.Parameters.AddWithValue("@Id", objLectura.Id);
                       
                        updateCommand.Parameters.AddWithValue("@Lectura_anterior", objLectura.Lectura_anterior);
                        updateCommand.Parameters.AddWithValue("@Lectura_actual", objLectura.Lectura_actual);
                        updateCommand.Parameters.AddWithValue("@Consumom3", objLectura.Consumom3);
                        updateCommand.Parameters.AddWithValue("@SituacionPadron", objLectura.SituacionPadron);
                        updateCommand.Parameters.AddWithValue("@SituacionHidrometro", objLectura.SituacionHidrometro);
                        updateCommand.Parameters.AddWithValue("@SituacionMedicion", objLectura.SituacionMedicion);
         

                        // Ejecutar la actualización en la base de datos
                        var result = await updateCommand.ExecuteNonQueryAsync();

                        // Si la actualización fue exitosa (se modificaron filas)
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar la Lectura: {ex.Message}");
                return false;
            }
        }

        public async Task<int?> ObtenerCuentaActualAsync(int cuentaAnterior)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string query = "SELECT Cuenta FROM usuario WHERE CuentaAnterior = @cuentaAnterior LIMIT 1";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@cuentaAnterior", cuentaAnterior);

                        var result = await command.ExecuteScalarAsync();
                        return result != null ? Convert.ToInt32(result) : (int?)null;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener la cuenta actual: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> ActualizarLecturalleonAsync(lecturas objLectura)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Consulta SQL para actualizar la lectura
                    string updateQuery = @"UPDATE Lecturas 
                                       SET 
                                           An_per = @An_per, 
                                           Mes = @Mes, 
                                           Lectant = @Lectura_anterior, 
                                           Lectura = @Lectura_actual, 
                                           Consumo = @Consumom3, 
                                         
                                           Monto = @Monto 
                                       WHERE Id = @Id";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        // Agregar los parámetros
                        updateCommand.Parameters.AddWithValue("@Id", objLectura.Id);
                        updateCommand.Parameters.AddWithValue("@Cuenta", objLectura.Cuenta); // Aquí asumo que el nombre en el modelo es 'NumeroCuenta'
                        updateCommand.Parameters.AddWithValue("@Comunidad", objLectura.Comunidad);
                        updateCommand.Parameters.AddWithValue("@Colonia", objLectura.Colonia);
                        updateCommand.Parameters.AddWithValue("@Tarifa", objLectura.Tarifa);
                        updateCommand.Parameters.AddWithValue("@An_per", objLectura.An_per);
                        updateCommand.Parameters.AddWithValue("@Mes", objLectura.Mes);
                        updateCommand.Parameters.AddWithValue("@Lectura_anterior", objLectura.Lectura_anterior);
                        updateCommand.Parameters.AddWithValue("@Lectura_actual", objLectura.Lectura_actual);
                        updateCommand.Parameters.AddWithValue("@Consumom3", objLectura.Consumom3);
                        updateCommand.Parameters.AddWithValue("@SituacionPadron", objLectura.SituacionPadron);
                        updateCommand.Parameters.AddWithValue("@SituacionHidrometro", objLectura.SituacionHidrometro);
                        updateCommand.Parameters.AddWithValue("@SituacionMedicion", objLectura.SituacionMedicion);
                        updateCommand.Parameters.AddWithValue("@Monto", objLectura.Monto);

                        // Ejecutar la actualización en la base de datos
                        var result = await updateCommand.ExecuteNonQueryAsync();

                        // Si la actualización fue exitosa (se modificaron filas)
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar la Lectura: {ex.Message}");
                return false;
            }
        }



        public async Task GenerarLecturasMasivasAsync(FiltroLecturasMasivasViewModel modelo)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                string Query = " INSERT INTO lecturas ( Cuenta, Nombre,Comunidad, Colonia, Tarifa, An_per, Mes," +
                    "Lectura_anterior, Lectura_actual, Consumom3, Monto,IDRegion, IDRuta, IdLecturista)    SELECT         u.cuenta,u.Nombre,c.comunidad AS Comunidad," +
                    "co.NomAsentamiento AS Colonia,t.descripcion AS Tarifa,@p_anio,@p_mes,0,0,0, 0, u.IDRegion,u.IDRuta," +
                    "@p_Idlecturista    FROM usuario u  INNER JOIN c_comunidades c ON c.ID_Comunidad = u.IDComunidad" +
                    "    INNER JOIN c_colonias co ON co.IDColonia = u.IDColonia" +
                    "    INNER JOIN c_tarifas t ON t.id = u.IDTarifa" +
                    "    WHERE  u.IDRegion = @p_region " +
                    "        AND u.IDRuta = @p_ruta  AND NOT EXISTS ( SELECT 1 FROM lecturas l  WHERE l.Cuenta = u.cuenta AND l.An_per = @p_anio AND l.Mes = @p_mes    );";

                using (var command = new MySqlCommand(Query, connection))
                {

                    command.Parameters.AddWithValue("@p_mes", MesHelper.ObtenerAbreviaturaMes(modelo.Mes));
                    command.Parameters.AddWithValue("@p_anio", modelo.Anio);
                    command.Parameters.AddWithValue("@p_region", modelo.Region);
                    command.Parameters.AddWithValue("@p_ruta", modelo.Ruta);
                    command.Parameters.AddWithValue("@p_Idlecturista", modelo.IdLecturista);

                    await command.ExecuteNonQueryAsync(); }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al ejecutar el procedimiento GenerarLecturasMasivas: {ex.Message}");
               
            }
        }




        public async Task<IEnumerable<lecturas>> ObtenerLecturasPorPeriodoAsync(int mes, int anio, int region, int ruta)
        {
            var resultado = new List<lecturas>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

                    string query = @"
                SELECT *
                FROM lecturas
                WHERE An_per = @anio AND Mes = @mes
                  AND IDRegion = @region AND IDRuta = @ruta
                ORDER BY lote";


            string mesx = MesHelper.ObtenerAbreviaturaMes(mes); // lo convierte a 3 letras

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@anio", anio);
            command.Parameters.AddWithValue("@mes", mesx);
            command.Parameters.AddWithValue("@region", region);
            command.Parameters.AddWithValue("@ruta", ruta);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                resultado.Add(new lecturas
                {
                    Id = reader.GetIntOrDefault("Id"),
                   Nombre = reader.GetStringOrEmpty("Nombre"),
                    Cuenta = reader.GetIntOrDefault("Cuenta"),
                    Comunidad = reader.GetStringOrEmpty("Comunidad"),
                    Colonia = reader.GetStringOrEmpty("Colonia"),
                    Tarifa = reader.GetStringOrEmpty("Tarifa"),
                    An_per = reader.GetIntOrDefault("An_per"),
                    Mes = reader.GetStringOrEmpty("Mes"),
                    Lectura_anterior = reader.GetIntOrDefault("Lectura_anterior"),
                    Lectura_actual = reader.GetIntOrDefault("Lectura_actual"),
                    Consumom3 = reader.GetIntOrDefault("Consumom3"),
                    SituacionPadron = reader.GetStringOrEmpty("SituacionPadron"),
                    SituacionHidrometro = reader.GetStringOrEmpty("SituacionHidrometro"),
                    SituacionMedicion = reader.GetStringOrEmpty("SituacionMedicion"),
                    Observacion = reader.GetStringOrEmpty("Observacion"),
                    Monto = reader.GetDecimalOrDefault("Monto"),
                    manaza =reader.GetIntOrDefault("manzana"),
                    lote= reader.GetIntOrDefault("lote")
                });
            }

            return resultado;
        }
        public async Task<IEnumerable<VUsuario>> ObtenerUsuariosPorRegionYRutaAsync(int IDRegion, int IDRuta)
        {
            var resultado = new List<VUsuario>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

                        string query = @"
            SELECT * 
            FROM vusuario 
            WHERE IDRegion = @IDRegion AND IDRuta = @IDRuta
            ORDER BY lote;";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@IDRegion", IDRegion);
            command.Parameters.AddWithValue("@IDRuta", IDRuta);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                resultado.Add(new VUsuario
                {
                    IDRegion = reader.GetIntOrDefault("IDRegion"),
                    IDRuta = reader.GetIntOrDefault("IDRuta"),
                    Nombre= reader.GetStringOrEmpty("Nombre")
                });
            }

            return resultado;
        }


        public async Task<IEnumerable<lecturas>> ObtenerPorCuenta(int cuenta)
        {
            List<lecturas> listado = new List<lecturas>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = " SELECT * FROM lecturas WHERE cuenta = @cuenta "; 



                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Cuenta", cuenta);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                lecturas objLectura = new lecturas

                             
                                {


                                    Id = (int)reader["Id"],
                                    Cuenta = (int)reader["Cuenta"],

                                    An_per = (int)reader["An_per"],
                                    Mes = (string)reader["Mes"],
                                    Lectura_anterior = (int)reader["Lectura_anterior"],
                                    Lectura_actual = (int)reader["lectura_actual"],
                                    Consumom3 = (int)reader["Consumom3"],

                                    Monto = (decimal)reader["Monto"]

                                };

                                listado.Add(objLectura);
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



    }

}





