using AQUA_CORE.Models;
using AQUA_CORE.Models.ordenes;
using AQUA_CORE.Models.Padron;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Document = iText.Layout.Document;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioCuotasFijas
    {
        Task CrearAsync(CCuotaFija cuotaFija);
        Task<IEnumerable<CCuotaFija>> ObtenerListadoAsync(int idtarifa, string tipoServicio );
        Task<CCuotaFija> ObtenerDetalleAsync(int id);
        Task ModificarAsync(CCuotaFija cuotaFija);
        Task EliminarAsync(int id);

        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CCuotaFija> cuota, string nombreEmpresa);
    }


    public class RepositorioCuotasFijas : IRepositorioCuotasFijas
{
        private readonly string _connectionString;

        public RepositorioCuotasFijas(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(CCuotaFija cuotaFija)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"INSERT INTO cuotas_fijas (tarifa_id, periodo, cuota, tipo_servicio) 
                                VALUES (@TarifaId, @Periodo, @Cuota, @Tipo_Servicio);";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TarifaId", cuotaFija.tarifaId);
                    command.Parameters.AddWithValue("@Periodo", cuotaFija.periodo);
                    command.Parameters.AddWithValue("@Cuota", cuotaFija.cuota);
                    command.Parameters.AddWithValue("@Tipo_Servicio", cuotaFija.tipo_servicio);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<CCuotaFija> ObtenerDetalleAsync(int id)
        {
            
            CCuotaFija cuotaFija = new CCuotaFija();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM cuotas_fijas WHERE id = @Id";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Id", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                cuotaFija = new CCuotaFija
                                {   Id= (int)reader["Id"],
                                    periodo = (int)reader["Periodo"],
                                    cuota = (Decimal)reader["Cuota"],
                                    tarifaId = (int)reader["tarifa_Id"],
                                    tipo_servicio = (string)reader["Tipo_Servicio"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle: {ex.Message}");
            }

            return cuotaFija ;
        }
        public async Task ModificarAsync(CCuotaFija cuotaFija)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"UPDATE cuotas_fijas SET tarifa_id = @TarifaId, periodo = @Periodo, 
                                cuota = @Cuota, tipo_servicio = @Tipo_Servicio WHERE id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", cuotaFija.Id);
                    command.Parameters.AddWithValue("@TarifaId", cuotaFija.tarifaId);
                    command.Parameters.AddWithValue("@Periodo", cuotaFija.periodo);
                    command.Parameters.AddWithValue("@Cuota", cuotaFija.cuota);
                    command.Parameters.AddWithValue("@Tipo_Servicio", cuotaFija.tipo_servicio);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }


        public async Task<IEnumerable<CCuotaFija>> ObtenerListadoAsync(int idtarifa,string tipoServicio )
        {
            var listado = new List<CCuotaFija>();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string query = "SELECT * FROM cuotas_fijas where tarifa_id=@tarifa and Tipo_Servicio = @Tipo_Servicio order by periodo desc";

                   
                

                    using (var command = new MySqlCommand(query, connection))
                    {
                      
                            command.Parameters.AddWithValue("@Tipo_Servicio", tipoServicio);
                      
                        command.Parameters.AddWithValue("@tarifa", idtarifa);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                listado.Add(new CCuotaFija
                                {
                                    Id = reader.GetInt32("id"),
                                    tarifaId = reader.GetInt32("tarifa_id"),
                                    periodo = reader.GetInt32("periodo"),
                                    cuota = reader.GetDecimal("cuota"),
                                    tipo_servicio = reader.GetString("Tipo_Servicio")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de cuotas fijas: {ex.Message}");
            }

            return listado;
        }

        public async Task EliminarAsync(int id)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM cuotas_fijas WHERE id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CCuotaFija> cuota, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo de Cuotas Fijas");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:E1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Cuotas Fijas";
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
                    worksheet.Cells[5, 1].Value = "Clave";
                    worksheet.Cells[5, 2].Value = "Descripción";
                    worksheet.Cells[5, 3].Value = "Clave de Fondo";
                    worksheet.Cells[5, 4].Value = "Mostrar";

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
                    foreach (var cuotas in cuota)
                    {
                        worksheet.Cells[row, 1].Value = cuotas.Id;
                        worksheet.Cells[row, 2].Value = cuotas.tarifaId;
                        worksheet.Cells[row, 3].Value = cuotas.periodo;
                        worksheet.Cells[row, 4].Value = cuotas.cuota;
                        worksheet.Cells[row, 5].Value = cuotas.tipo_servicio;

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



