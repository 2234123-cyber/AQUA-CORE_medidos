using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.StyledXmlParser.Jsoup.Select;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios.Compras
{

    public interface IRepositorioEncdevolucion
    {
        Task<int> CrearAsync(encdevolucion objDevolucion);
        Task<IEnumerable<encdevolucion>> ObtenerListado();
        Task<IEnumerable<vencdevolucion>> ObtenerListadoV();
        Task<encdevolucion> ObtenerDetalleAsync(int id);
        Task CancelarAsync(int id);


        Task ModificarAsync(encdevolucion objDevolucion);

        Task AutorizarOrdenCompraAsync(int id);

        Task<encdevolucion> ObtenerOrdenPorIdAsync(int id);


        Task<vencdevolucion> VObtenerDetalle(int id);

        Task<IEnumerable<vdetdevolucion>> VObtenerDetalleAsync(int id);

        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<vencdevolucion> encdevolucion, string nombreEmpresa);

        Task<List<vencdevolucion>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal);

    }

    public class RepositorioEncdevolucion : IRepositorioEncdevolucion
    {
        private readonly string connectionString;

        public RepositorioEncdevolucion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<encdevolucion>> ObtenerListado()
        {
            List<encdevolucion> listado = new List<encdevolucion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encdevolucion"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                encdevolucion objDevolucion = new encdevolucion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDDevolucion = (int)reader["IDDevolucion"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    Observacion = (string)reader["Observacion"],
                                    Usuario = (string)reader["Usuario"],
                                    DocumentoFactura = (string)reader["DocumentoFactura"],
                                    Subtotal = (decimal)reader["Subtotal"],
                                    IVA = (decimal)reader["IVA"],
                                    Total = (decimal)reader["Total"],
                                    IDProveedor = (int)reader["IDProveedor"],
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    TipoCambio = (decimal)reader["TipoCambio"],
                                    Status = (string)reader["Status"]

                                };

                                listado.Add(objDevolucion);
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




        public async Task<IEnumerable<vencdevolucion>> ObtenerListadoV()
        {
            List<vencdevolucion> listado = new List<vencdevolucion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vencdevolucion"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vencdevolucion objAlgoritmos = new vencdevolucion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    iddevolucion = reader.IsDBNull(reader.GetOrdinal("iddevolucion")) ? 0 : (int)reader["iddevolucion"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    Observacion = reader.IsDBNull(reader.GetOrdinal("Observacion")) ? string.Empty : (string)reader["Observacion"],
                                    Usuario = reader.IsDBNull(reader.GetOrdinal("Usuario")) ? string.Empty : (string)reader["Usuario"],
                                    documentofactura = reader.IsDBNull(reader.GetOrdinal("documentofactura")) ? string.Empty : (string)reader["documentofactura"],
                                    Subtotal = reader.IsDBNull(reader.GetOrdinal("Subtotal")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.IsDBNull(reader.GetOrdinal("IVA")) ? 0 : reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.IsDBNull(reader.GetOrdinal("Total")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Total")),
                                    Proveedor = reader.IsDBNull(reader.GetOrdinal("Proveedor")) ? string.Empty : (string)reader["Proveedor"],
                                    MetodoPago = reader.IsDBNull(reader.GetOrdinal("MetodoPago")) ? string.Empty : (string)reader["MetodoPago"],
                                    FormaPago = reader.IsDBNull(reader.GetOrdinal("FormaPago")) ? string.Empty : (string)reader["FormaPago"],
                                    CondicionesPago = reader.IsDBNull(reader.GetOrdinal("CondicionesPago")) ? string.Empty : (string)reader["CondicionesPago"],
                                    UsoCFDI = reader.IsDBNull(reader.GetOrdinal("UsoCFDI")) ? string.Empty : (string)reader["UsoCFDI"],
                                    TipoCambio = reader.IsDBNull(reader.GetOrdinal("IVA")) ? 0 : reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Status = reader.IsDBNull(reader.GetOrdinal("Status")) ? string.Empty : (string)reader["Status"]




                                };

                                listado.Add(objAlgoritmos);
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




        public async Task<int> CrearAsync(encdevolucion objDevolucion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO encdevolucion ( Fecha, Observacion, Usuario, " +
                    "DocumentoFactura,Subtotal,IVA,Total,IDProveedor,IDMetodoPago,IDFormaPago,IDMoneda,IDCondicionesPago,IDAlmacen,IDUsoCFDI,TipoCambio,Status) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9,@Value10,@Value11,@Value12,@Value13,@Value14,@Value15,@Value16,@Value17)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objDevolucion.Fecha);
                    insertCommand.Parameters.AddWithValue("@Value3", objDevolucion.Observacion);
                    insertCommand.Parameters.AddWithValue("@Value4", objDevolucion.Usuario);
                    insertCommand.Parameters.AddWithValue("@Value5", objDevolucion.DocumentoFactura);
                    insertCommand.Parameters.AddWithValue("@Value6", objDevolucion.Subtotal);
                    insertCommand.Parameters.AddWithValue("@Value7", objDevolucion.IVA);
                    insertCommand.Parameters.AddWithValue("@Value8", objDevolucion.Total);
                    insertCommand.Parameters.AddWithValue("@Value9", objDevolucion.IDProveedor);
                    insertCommand.Parameters.AddWithValue("@Value10", objDevolucion.IDMetodoPago);
                    insertCommand.Parameters.AddWithValue("@Value11", objDevolucion.IDFormaPago);
                    insertCommand.Parameters.AddWithValue("@Value12", objDevolucion.IDMoneda);
                    insertCommand.Parameters.AddWithValue("@Value13", objDevolucion.IDCondicionesPago);
                    insertCommand.Parameters.AddWithValue("@Value14", objDevolucion.IDAlmacen);
                    insertCommand.Parameters.AddWithValue("@Value15", objDevolucion.IDUsoCFDI);
                    insertCommand.Parameters.AddWithValue("@Value16", objDevolucion.TipoCambio);
                    insertCommand.Parameters.AddWithValue("@Value17", objDevolucion.Status);


             
                    //await insertCommand.ExecuteNonQueryAsync();
                    // Ejecutar el comando y obtener el ID de la fila insertada
                    var IDDevolucion = Convert.ToInt32(await insertCommand.ExecuteScalarAsync());

                    // Devolver el ID de la requisición insertada
                    return IDDevolucion;
                }


            }

        }



        public async Task<encdevolucion> ObtenerDetalleAsync(int id)
        {
            encdevolucion Detalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encdevolucion WHERE IDDevolucion = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                Detalle = new encdevolucion

                                {
                                    IDDevolucion = (int)reader["IDDevolucion"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    Observacion = (string)reader["Observacion"],
                                    Usuario = (string)reader["Usuario"],
                                    DocumentoFactura = (string)reader["DocumentoFactura"],
                                    Subtotal = (decimal)reader["Subtotal"],
                                    IVA = (decimal)reader["IVA"],
                                    Total = (decimal)reader["Total"],
                                    IDProveedor = (int)reader["IDProveedor"],
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    TipoCambio = (decimal)reader["TipoCambio"],
                                    Status = (string)reader["Status"]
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

            return Detalle;
        }



        public async Task CancelarAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();


                    string updateQuery = "UPDATE encdevolucion SET Status = @Status WHERE IDDevolucion = @IDDevolucion";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Status", "Cancelado"); // Cambia este valor según el campo que tengas
                        updateCommand.Parameters.AddWithValue("@IDDevolucion", id);
                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"La orden de compra con la clave '{id}' no existe.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error al cancelar la orden de compra: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado al cancelar la orden de compra: {ex.Message}");
            }
        }






        public async Task ModificarAsync(encdevolucion objDevolucion)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE encdevolucion SET Fecha = @Value2, Observacion = @Value3, Usuario = @Value4, DocumentoFactura = @Value5,Subtotal = @Value6,IVA = @Value7,Total = @Value8,IDProveedor = @Value9,IDMetodoPago = @Value10,IDFormaPago = @Value11,IDMoneda = @Value12,IDCondicionesPago = @Value13,IDAlmacen = @Value14,IDUsoCFDI = @Value15,TipoCambio = @Value16, Status = @Value17 WHERE IDDevolucion = @Value1 ";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value2", objDevolucion.Fecha);
                        updateCommand.Parameters.AddWithValue("@Value3", objDevolucion.Observacion);
                        updateCommand.Parameters.AddWithValue("@Value4", objDevolucion.Usuario);
                        updateCommand.Parameters.AddWithValue("@Value5", objDevolucion.DocumentoFactura);
                        updateCommand.Parameters.AddWithValue("@Value6", objDevolucion.Subtotal);
                        updateCommand.Parameters.AddWithValue("@Value7", objDevolucion.IVA);
                        updateCommand.Parameters.AddWithValue("@Value8", objDevolucion.Total);
                        updateCommand.Parameters.AddWithValue("@Value9", objDevolucion.IDProveedor);
                        updateCommand.Parameters.AddWithValue("@Value10", objDevolucion.IDMetodoPago);
                        updateCommand.Parameters.AddWithValue("@Value11", objDevolucion.IDFormaPago);
                        updateCommand.Parameters.AddWithValue("@Value12", objDevolucion.IDMoneda);
                        updateCommand.Parameters.AddWithValue("@Value13", objDevolucion.IDCondicionesPago);
                        updateCommand.Parameters.AddWithValue("@Value14", objDevolucion.IDAlmacen);
                        updateCommand.Parameters.AddWithValue("@Value15", objDevolucion.IDUsoCFDI);
                        updateCommand.Parameters.AddWithValue("@Value16", objDevolucion.TipoCambio);
                        updateCommand.Parameters.AddWithValue("@Value17", objDevolucion.Status);



                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }



        public async Task AutorizarOrdenCompraAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Actualiza el estado de la orden de compra
                    string updateEncOrdenQuery = "UPDATE encdevolucion SET Status = 'Autorizado' WHERE IDDevolucion = @IDDevolucion";
                    using (var updateEncOrdenCommand = new MySqlCommand(updateEncOrdenQuery, connection))
                    {
                        updateEncOrdenCommand.Parameters.AddWithValue("@IDDevolucion", id);
                        await updateEncOrdenCommand.ExecuteNonQueryAsync();
                    }

                    // Actualiza el estado de los detalles de la orden
                    string updateDetOrdenQuery = "UPDATE detdevolucion SET Status = 'Autorizado' WHERE IDDevolucion = @IDDevolucion"; // Asegúrate de que esto coincida con la clave foránea
                    using (var updateDetOrdenCommand = new MySqlCommand(updateDetOrdenQuery, connection))
                    {
                        updateDetOrdenCommand.Parameters.AddWithValue("@IDDevolucion", id);
                        await updateDetOrdenCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al autorizar la orden de compra: {ex.Message}");
            }
        }



        public async Task<encdevolucion> ObtenerOrdenPorIdAsync(int id)
        {
            encdevolucion orden = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encdevolucion WHERE IDDevolucion = @IDDevolucion";
                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDDevolucion", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                orden = new encdevolucion
                                {
                                    IDDevolucion = (int)reader["IDDevolucion"]
                                    // Mapea las demás propiedades
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener la orden de compra: {ex.Message}");
            }

            return orden;
        }



        public async Task<vencdevolucion> VObtenerDetalle(int id)
        {
            vencdevolucion encrequi = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vencdevolucion WHERE iddevolucion = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                encrequi = new vencdevolucion

                                {
                                    iddevolucion = (int)reader["iddevolucion"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    Proveedor = (string)reader["Proveedor"],
                                    FormaPago = (string)reader["FormaPago"],
                                    Observacion = (string)reader["Observacion"],
                                    Subtotal = (decimal)reader["Subtotal"],
                                    IVA = (decimal)reader["IVA"],
                                    Total = (decimal)reader["Total"],
                                    MetodoPago = (string)reader["MetodoPago"],
                                    CondicionesPago = (string)reader["CondicionesPago"],
                                    Status = (string)reader["Status"],
                                    Usuario = (string)reader["Usuario"],
                                    TipoCambio = (decimal)reader["TipoCambio"],
                                    UsoCFDI = (string)reader["UsoCFDI"]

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

            return encrequi;
        }




        public async Task<IEnumerable<vdetdevolucion>> VObtenerDetalleAsync(int id)
        {
            List<vdetdevolucion> listado = new List<vdetdevolucion>();


            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vdetdevolucion WHERE iddevolucion =" + id;
                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vdetdevolucion objCarritoC = new vdetdevolucion

                                {
                                    iddetdevolucion = (int)reader["iddetdevolucion"],
                                    iddevolucion = (int)reader["iddevolucion"],
                                    Concepto = (string)reader["Concepto"],
                                    cantidad = reader.GetDecimal(reader.GetOrdinal("cantidad")),
                                    costo = reader.GetDecimal(reader.GetOrdinal("costo")),
                                    importe = reader.GetDecimal(reader.GetOrdinal("importe")),
                                    importeiva = reader.GetDecimal(reader.GetOrdinal("importeiva")),
                                    importetotal = reader.GetDecimal(reader.GetOrdinal("importetotal")),
                                    nota = (string)reader["nota"],
                                    almacen = (string)reader["almacen"],
                                    status = (string)reader["status"],
                                    lote = (string)reader["lote"]

                                };

                                listado.Add(objCarritoC);
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de ruta: {ex.Message}");
            }

            return listado;
        }




        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<vencdevolucion> encdevolucion, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo De Devolución");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:N1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado Devolución";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:N2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:N3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "Fecha";
                    worksheet.Cells[5, 2].Value = "Observacion";
                    worksheet.Cells[5, 3].Value = "Usuario";
                    worksheet.Cells[5, 4].Value = "Documento Factura";
                    worksheet.Cells[5, 5].Value = "Subtotal";
                    worksheet.Cells[5, 6].Value = "IVA";
                    worksheet.Cells[5, 7].Value = "TOTAL";
                    worksheet.Cells[5, 8].Value = "Proveedor";
                    worksheet.Cells[5, 9].Value = "Metodo Pago";
                    worksheet.Cells[5, 10].Value = "Forma Pago";
                    worksheet.Cells[5, 11].Value = "Condiciones Pago";
                    worksheet.Cells[5, 12].Value = "Uso CFDI";
                    worksheet.Cells[5, 13].Value = "Tipo Cambio";
                    worksheet.Cells[5, 14].Value = "Status";



                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:N5"])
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
                    foreach (var dev in encdevolucion)
                    {
                        worksheet.Cells[row, 1].Value = dev.Fecha.ToString("yyyy-MM-dd"); ;
                        worksheet.Cells[row, 2].Value = dev.Observacion;
                        worksheet.Cells[row, 3].Value = dev.Usuario;
                        worksheet.Cells[row, 4].Value = dev.documentofactura;
                        worksheet.Cells[row, 5].Value = dev.Subtotal;
                        worksheet.Cells[row, 6].Value = dev.IVA;
                        worksheet.Cells[row, 7].Value = dev.Total;
                        worksheet.Cells[row, 8].Value = dev.Proveedor;
                        worksheet.Cells[row, 9].Value = dev.MetodoPago;
                        worksheet.Cells[row, 10].Value = dev.FormaPago;
                        worksheet.Cells[row, 11].Value = dev.CondicionesPago;
                        worksheet.Cells[row, 12].Value = dev.UsoCFDI;
                        worksheet.Cells[row, 13].Value = dev.TipoCambio;
                        worksheet.Cells[row, 14].Value = dev.Status;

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
                throw new Exception("Error al generar el catálogo de Devolución en Excel", ex);
            }
        }




        public async Task<List<vencdevolucion>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal)
        {

            List<vencdevolucion> listado = new List<vencdevolucion>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vencdevolucion where fecha >= @fechainicio AND fecha < DATE_ADD(@fechafinal, INTERVAL 1 DAY)  order by fecha, iddevolucion ";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@fechainicio", fechainicio);
                        selectCommand.Parameters.AddWithValue("@fechafinal", fechafinal);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vencdevolucion compra = new vencdevolucion
                                {
                                    iddevolucion = reader.IsDBNull(reader.GetOrdinal("idrecepcion")) ? 0 : (int)reader["idrecepcion"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    Observacion = reader.IsDBNull(reader.GetOrdinal("Observacion")) ? string.Empty : (string)reader["Observacion"],
                                    Usuario = reader.IsDBNull(reader.GetOrdinal("Usuario")) ? string.Empty : (string)reader["Usuario"],
                                    documentofactura = reader.IsDBNull(reader.GetOrdinal("documentofactura")) ? string.Empty : (string)reader["documentofactura"],
                                    Subtotal = reader.IsDBNull(reader.GetOrdinal("Subtotal")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.IsDBNull(reader.GetOrdinal("IVA")) ? 0 : reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.IsDBNull(reader.GetOrdinal("Total")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Total")),
                                    Proveedor = reader.IsDBNull(reader.GetOrdinal("Proveedor")) ? string.Empty : (string)reader["Proveedor"],
                                    MetodoPago = reader.IsDBNull(reader.GetOrdinal("MetodoPago")) ? string.Empty : (string)reader["MetodoPago"],
                                    FormaPago = reader.IsDBNull(reader.GetOrdinal("FormaPago")) ? string.Empty : (string)reader["FormaPago"],
                                    CondicionesPago = reader.IsDBNull(reader.GetOrdinal("CondicionesPago")) ? string.Empty : (string)reader["CondicionesPago"],
                                    UsoCFDI = reader.IsDBNull(reader.GetOrdinal("UsoCFDI")) ? string.Empty : (string)reader["UsoCFDI"],
                                    TipoCambio = reader.IsDBNull(reader.GetOrdinal("IVA")) ? 0 : reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Status = reader.IsDBNull(reader.GetOrdinal("Status")) ? string.Empty : (string)reader["Status"]



                                };

                                listado.Add(compra);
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






    }


}



