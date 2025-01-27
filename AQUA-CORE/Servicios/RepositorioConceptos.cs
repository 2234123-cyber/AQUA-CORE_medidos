using AQUA_CORE.Models;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using static AQUA_CORE.Models.CConceptos;
using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioConceptos
    {
        Task CrearAsync(CConceptos objConceptos);
        Task<IEnumerable<CConceptos>> ObtenerListado();

        Task<IEnumerable<SelectListItem>> getcombo(int id);
        Task<IEnumerable<CConceptos>> ListadoConceptosC();
        
        Task<IEnumerable<vista_conceptos>> ObtenerListadoV();
        Task<IEnumerable<vista_conceptos>> ObtenerListadoCarritoC();
        Task<IEnumerable<vista_conceptos>> ObtenerListadoCarritoV();
        Task ModificarAsync(CConceptos objConceptos);
        Task<CConceptos> ObtenerDetalleAsync(int id);
        Task EliminarAsync(int id);

        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<vista_conceptos> concepto, string nombreEmpresa);

        //Task<byte[]> ObtenerLogotipoEmpresaAsync();
        //Task<string> ObtenerNombreEmpresaAsync();
        Task<IEnumerable<vista_conceptos>> ObtenerConceptoPorRubroAsync(string estado);

    }

    public class RepositorioConcepto : IRepositorioConceptos
    {
        private readonly string connectionString;

        public RepositorioConcepto(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }


        public async Task<IEnumerable<CConceptos>> ObtenerListado()
        {
            List<CConceptos> listado = new List<CConceptos>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM conceptoscxc order by Descripcion"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CConceptos objConceptos = new CConceptos

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    Id_Concepto = (int)reader["Id_Concepto"],
                                    Descripcion = (string)reader["Descripcion"],                        
                                    Monto_Inicial = Convert.ToDouble(reader["Monto_Inicial"]),
                                    IDRubro = (int)reader["IDRubro"],
                                    Sistema = reader.GetBoolean(reader.GetOrdinal("Sistema")),
                                    
                                    AplicaIVA = reader.GetBoolean(reader.GetOrdinal("AplicaIVA")),
                                    cta_cont = (string)reader["cta_cont"],
                                    vsm = Convert.ToDouble(reader["vsm"]),
                                    obsoleto = reader.GetBoolean(reader.GetOrdinal("obsoleto")),
                                    IDUnidadSat = (int)reader["IDUnidadSat"],
                                    IDProdSat = (int)reader["IDProdSat"],
                                    Compra = reader.GetBoolean(reader.GetOrdinal("Compra")),
                                    Venta = reader.GetBoolean(reader.GetOrdinal("Venta")),
                                    CtrlInventario = reader.GetBoolean(reader.GetOrdinal("CtrlInventario")),
                                    porcentaje = Convert.ToDouble(reader["porcentaje"])

                                };

                                listado.Add(objConceptos);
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

                    string selectQuery = "SELECT * FROM conceptoscxc order by Descripcion "; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem();
                                bool sel = false;

                                if (reader["Id_Concepto"].ToString() == id.ToString())
                                {
                                    sel = true;
                                }

                                // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                option.Value = (string)reader["Id_Concepto"];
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

        public async Task<IEnumerable<CConceptos>> ListadoConceptosC()
        {
            List<CConceptos> listado = new List<CConceptos>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM conceptoscxc where IDRubro=11 and sistema='false'"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CConceptos objConceptos = new CConceptos

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    Id_Concepto = (int)reader["Id_Concepto"],
                                    Descripcion = (string)reader["Descripcion"],
                                    Monto_Inicial = Convert.ToDouble(reader["Monto_Inicial"]),
                                    IDRubro = (int)reader["IDRubro"],
                                    Sistema = reader.GetBoolean(reader.GetOrdinal("Sistema")),

                                    AplicaIVA = reader.GetBoolean(reader.GetOrdinal("AplicaIVA")),
                                    cta_cont = (string)reader["cta_cont"],
                                    vsm = Convert.ToDouble(reader["vsm"]),
                                    obsoleto = reader.GetBoolean(reader.GetOrdinal("obsoleto")),
                                    IDUnidadSat = (int)reader["IDUnidadSat"],
                                    IDProdSat = (int)reader["IDProdSat"],
                                    Compra = reader.GetBoolean(reader.GetOrdinal("Compra")),
                                    Venta = reader.GetBoolean(reader.GetOrdinal("Venta")),
                                    CtrlInventario = reader.GetBoolean(reader.GetOrdinal("CtrlInventario")),
                                    porcentaje = Convert.ToDouble(reader["porcentaje"])

                                };

                                listado.Add(objConceptos);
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

        public async Task<IEnumerable<vista_conceptos>> ObtenerListadoV()
        {
            List<vista_conceptos> listado = new List<vista_conceptos>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vista_conceptos order by Descripcion_concepto "; // Reemplaza con el nombre de tu vista o tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vista_conceptos objConceptos = new vista_conceptos
                                {
                                    Id_Concepto = (int)reader["Id_Concepto"],

                                    Descripcion_concepto = reader["Descripcion_concepto"] as string,
                                    Monto_Inicial = Convert.ToDouble(reader["Monto_Inicial"]),
                                    Descripcion_rubro = reader["Descripcion_rubro"] as string,
                                    Sistema = reader.GetBoolean(reader.GetOrdinal("Sistema")),
                                   
                                    AplicaIVA = reader.GetBoolean(reader.GetOrdinal("AplicaIVA")),
                                    cta_cont = reader["cta_cont"] as string,
                                    vsm = Convert.ToDouble(reader["vsm"]),
                                    obsoleto = reader.GetBoolean(reader.GetOrdinal("obsoleto")),
                                    unidadsat = reader["unidadsat"] as string,
                                    clavesat = reader["clavesat"] as string,


                                    porcentaje = Convert.ToDouble(reader["porcentaje"])
                                };

                                listado.Add(objConceptos);

                                // Depuración: Imprimir datos recuperados
                                //Console.WriteLine($"Id_Concepto: {objConceptos.Id_Concepto}, Descripcion_concepto: {objConceptos.Descripcion_concepto}, Monto_Inicial: {objConceptos.Monto_Inicial}");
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
        public async Task<IEnumerable<vista_conceptos>> ObtenerListadoCarritoC()
        {
            List<vista_conceptos> listado = new List<vista_conceptos>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vista_conceptos where sistema='0' order by Descripcion_concepto "; // Reemplaza con el nombre de tu vista o tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vista_conceptos objConceptos = new vista_conceptos
                                {
                                    Id_Concepto = (int)reader["Id_Concepto"],

                                    Descripcion_concepto = reader["Descripcion_concepto"] as string,
                                    Monto_Inicial = Convert.ToDouble(reader["Monto_Inicial"]),
                                    Descripcion_rubro = reader["Descripcion_rubro"] as string,
                                    Sistema = reader.GetBoolean(reader.GetOrdinal("Sistema")),

                                    AplicaIVA = reader.GetBoolean(reader.GetOrdinal("AplicaIVA")),
                                    cta_cont = reader["cta_cont"] as string,
                                    vsm = Convert.ToDouble(reader["vsm"]),
                                    obsoleto = reader.GetBoolean(reader.GetOrdinal("obsoleto")),
                                    unidadsat = reader["unidadsat"] as string,
                                    clavesat = reader["clavesat"] as string,


                                    porcentaje = Convert.ToDouble(reader["porcentaje"])
                                };

                                listado.Add(objConceptos);

                                // Depuración: Imprimir datos recuperados
                                //Console.WriteLine($"Id_Concepto: {objConceptos.Id_Concepto}, Descripcion_concepto: {objConceptos.Descripcion_concepto}, Monto_Inicial: {objConceptos.Monto_Inicial}");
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





        public async Task<IEnumerable<vista_conceptos>> ObtenerListadoCarritoV()
        {
            List<vista_conceptos> listado = new List<vista_conceptos>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vista_conceptos where sistema='0' order by Descripcion_concepto "; // Reemplaza con el nombre de tu vista o tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vista_conceptos objConceptos = new vista_conceptos
                                {
                                    Id_Concepto = (int)reader["Id_Concepto"],

                                    Descripcion_concepto = reader["Descripcion_concepto"] as string,
                                    Monto_Inicial = Convert.ToDouble(reader["Monto_Inicial"]),
                                    Descripcion_rubro = reader["Descripcion_rubro"] as string,
                                    Sistema = reader.GetBoolean(reader.GetOrdinal("Sistema")),

                                    AplicaIVA = reader.GetBoolean(reader.GetOrdinal("AplicaIVA")),
                                    cta_cont = reader["cta_cont"] as string,
                                    vsm = Convert.ToDouble(reader["vsm"]),
                                    obsoleto = reader.GetBoolean(reader.GetOrdinal("obsoleto")),
                                    unidadsat = reader["unidadsat"] as string,
                                    clavesat = reader["clavesat"] as string,


                                    porcentaje = Convert.ToDouble(reader["porcentaje"])
                                };

                                listado.Add(objConceptos);

                                // Depuración: Imprimir datos recuperados
                                //Console.WriteLine($"Id_Concepto: {objConceptos.Id_Concepto}, Descripcion_concepto: {objConceptos.Descripcion_concepto}, Monto_Inicial: {objConceptos.Monto_Inicial}");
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




        public async Task<IEnumerable<vista_conceptos>> ObtenerConceptoPorRubroAsync(string concepto)
        {
            var conceptos = new List<vista_conceptos>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vista_conceptos WHERE Descripcion_rubro = @Rubro";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Rubro", concepto);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                conceptos.Add(new vista_conceptos
                                {
                                    Id_Concepto = (int)reader["Id_Concepto"],

                                    Descripcion_concepto = reader["Descripcion_concepto"] as string,
                                    Monto_Inicial = Convert.ToDouble(reader["Monto_Inicial"]),
                                    Descripcion_rubro = reader["Descripcion_rubro"] as string,
                                    Sistema = reader.GetBoolean(reader.GetOrdinal("Sistema")),
                                    descripicion_TC = reader["descripicion_TC"] as string,
                                    AplicaIVA = reader.GetBoolean(reader.GetOrdinal("AplicaIVA")),
                                    cta_cont = reader["cta_cont"] as string,
                                    vsm = Convert.ToDouble(reader["vsm"]),
                                    obsoleto = reader.GetBoolean(reader.GetOrdinal("obsoleto")),
                                    unidadsat = reader["unidadsat"] as string,
                                    clavesat = reader["clavesat"] as string,
                                    porcentaje = Convert.ToDouble(reader["porcentaje"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener Concepto: {ex.Message}");
                throw;
            }

            return conceptos;
        }



        public async Task CrearAsync(CConceptos objConceptos)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO conceptoscxc (Descripcion, Monto_Inicial,  IDRubro,Sistema,AplicaIVA,cta_cont,vsm,obsoleto,IDUnidadsat,IDProdSat,Compra,Venta,CtrlInventario,porcentaje) VALUES (@Value2, @Value3, @Value4, @Value5,  @Value6, @Value7, @Value8, @Value9, @Value10, @Value11, @Value12,@Value13,@Value14,@Value15)";
                    // Agregar @values según sea el caso

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        //Reemplazar con el modelo recibido de acuerdo al caso
                        //insertCommand.Parameters.AddWithValue("@Value1", objConceptos.Id_Concepto);
                        insertCommand.Parameters.AddWithValue("@Value2", objConceptos.Descripcion);
                        insertCommand.Parameters.AddWithValue("@Value3", objConceptos.Monto_Inicial);
                        insertCommand.Parameters.AddWithValue("@Value4", objConceptos.IDRubro);
                        insertCommand.Parameters.AddWithValue("@Value5", objConceptos.Sistema);
                   
                        insertCommand.Parameters.AddWithValue("@Value6", objConceptos.AplicaIVA);
                        insertCommand.Parameters.AddWithValue("@Value7", objConceptos.cta_cont);
                        insertCommand.Parameters.AddWithValue("@Value8", objConceptos.vsm);
                        insertCommand.Parameters.AddWithValue("@Value9", objConceptos.obsoleto);
                        insertCommand.Parameters.AddWithValue("@Value10", objConceptos.IDUnidadSat);
                        insertCommand.Parameters.AddWithValue("@Value11", objConceptos.IDProdSat);
                        insertCommand.Parameters.AddWithValue("@Value12", objConceptos.Compra);
                        insertCommand.Parameters.AddWithValue("@Value13", objConceptos.Venta);
                        insertCommand.Parameters.AddWithValue("@Value14", objConceptos.CtrlInventario);
                        insertCommand.Parameters.AddWithValue("@Value15", objConceptos.porcentaje);
                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear Concepto: {ex.Message}");
                throw;
            }

        }


        public async Task ModificarAsync(CConceptos objConceptos)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE conceptoscxc SET Descripcion = @Value2, Monto_Inicial = @Value3, IDRubro = @Value4, Sistema = @Value5,AplicaIVA = @Value6,cta_cont = @Value7,vsm = @Value8,obsoleto = @Value9,IDUnidadSat = @Value10,IDProdSAT = @Value11, Compra = @Value12,Venta = @Value13,CtrlInventario = @Value14,porcentaje = @Value15 WHERE Id_Concepto = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                    
                        updateCommand.Parameters.AddWithValue("@Value1", objConceptos.Id_Concepto);
                        updateCommand.Parameters.AddWithValue("@Value2", objConceptos.Descripcion);
                        updateCommand.Parameters.AddWithValue("@Value3", objConceptos.Monto_Inicial);
                        updateCommand.Parameters.AddWithValue("@Value4", objConceptos.IDRubro);
                        updateCommand.Parameters.AddWithValue("@Value5", objConceptos.Sistema);
                    
                        updateCommand.Parameters.AddWithValue("@Value6", objConceptos.AplicaIVA);
                        updateCommand.Parameters.AddWithValue("@Value7", objConceptos.cta_cont);
                        updateCommand.Parameters.AddWithValue("@Value8", objConceptos.vsm);
                        updateCommand.Parameters.AddWithValue("@Value9", objConceptos.obsoleto);
                        updateCommand.Parameters.AddWithValue("@Value10", objConceptos.IDUnidadSat);
                        updateCommand.Parameters.AddWithValue("@Value11", objConceptos.IDProdSat);

                        updateCommand.Parameters.AddWithValue("@Value12", objConceptos.Compra);
                        updateCommand.Parameters.AddWithValue("@Value13", objConceptos.Venta);
                        updateCommand.Parameters.AddWithValue("@Value14", objConceptos.CtrlInventario);
                        updateCommand.Parameters.AddWithValue("@Value15", objConceptos.porcentaje);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<CConceptos> ObtenerDetalleAsync(int id)
        {
            CConceptos conceptoDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM conceptoscxc WHERE Id_Concepto = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                conceptoDetalle = new CConceptos

                                {


                                    Id_Concepto = (int)reader["Id_Concepto"],
                                    Descripcion = (string)reader["Descripcion"],
                                    Monto_Inicial = Convert.ToDouble(reader["Monto_Inicial"]),
                                    IDRubro = (int)reader["IDRubro"],
                                    Sistema = reader.GetBoolean(reader.GetOrdinal("Sistema")),

                                    AplicaIVA = reader.GetBoolean(reader.GetOrdinal("AplicaIVA")),
                                    cta_cont = (string)reader["cta_cont"],
                                    vsm = Convert.ToDouble(reader["vsm"]),
                                    obsoleto = reader.GetBoolean(reader.GetOrdinal("obsoleto")),
                                    IDUnidadSat = (int)reader["IDUnidadSat"],
                                    IDProdSat = (int)reader["IDProdSat"],
                                    Compra = reader.GetBoolean(reader.GetOrdinal("Compra")),
                                    Venta = reader.GetBoolean(reader.GetOrdinal("Venta")),
                                    CtrlInventario = reader.GetBoolean(reader.GetOrdinal("CtrlInventario")),
                                    porcentaje = Convert.ToDouble(reader["porcentaje"])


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

            return conceptoDetalle;
        }

        public async Task EliminarAsync(int Id_Concepto)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM conceptoscxc WHERE Id_Concepto = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", Id_Concepto);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{Id_Concepto}' no existe.");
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



        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<vista_conceptos> conceptos, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo de Conceptos");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:M1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Conceptos";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:M2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    
                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:M3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "ID Concepto";
                    worksheet.Cells[5, 2].Value = "Descripción de Concepto";
                    worksheet.Cells[5, 3].Value = "Monto Inicial";
                    worksheet.Cells[5, 4].Value = "Descripción de Rubro";
                    worksheet.Cells[5, 5].Value = "Sistema ";
                  
                    worksheet.Cells[5, 6].Value = "Aplica IVA";
                    worksheet.Cells[5, 7].Value = "Cuenta contable";
                    worksheet.Cells[5, 8].Value = "UMA";
                    worksheet.Cells[5, 9].Value = "Obsoleto";
                    worksheet.Cells[5, 10].Value = "Unidad SAT";
                    worksheet.Cells[5, 11].Value = "Clave SAT";
                    worksheet.Cells[5, 12].Value = "Porcentaje";

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:M5"])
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
                    foreach (var comunidad in conceptos)
                    {
                        worksheet.Cells[row, 1].Value = comunidad.Id_Concepto;
                        worksheet.Cells[row, 2].Value = comunidad.Descripcion_concepto;
                        worksheet.Cells[row, 3].Value = comunidad.Monto_Inicial;
                        worksheet.Cells[row, 4].Value = comunidad.Descripcion_rubro;
                        worksheet.Cells[row, 5].Value = comunidad.Sistema;
                       
                        worksheet.Cells[row, 6].Value = comunidad.AplicaIVA;
                        worksheet.Cells[row, 7].Value = comunidad.cta_cont;
                        worksheet.Cells[row, 8].Value = comunidad.vsm;
                        worksheet.Cells[row, 9].Value = comunidad.obsoleto;
                        worksheet.Cells[row, 10].Value = comunidad.unidadsat;
                        worksheet.Cells[row, 11].Value = comunidad.clavesat;
                        worksheet.Cells[row, 12].Value = comunidad.porcentaje;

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


       


    }

}



