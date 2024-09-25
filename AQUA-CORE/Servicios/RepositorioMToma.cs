using AQUA_CORE.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using OfficeOpenXml.Style;
using OfficeOpenXml;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioToma
    {
        Task CrearAsync(MToma objToma);
        Task<IEnumerable<MToma>> ObtenerListado();
        Task<MToma> ObtenerDetalleAsync(int idToma);
        Task ModificarAsync(MToma objToma);
        Task EliminarAsync(int idToma);
        Task<IEnumerable<SelectListItem>> ObtenerComboMaterialesAsync(int id);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<MToma> material, string nombreEmpresa);

    }

    public class RepositorioMToma : IRepositorioToma
    {
        private readonly string connectionString;

        public RepositorioMToma(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(MToma objToma)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO materialtoma (material) VALUES (@Material)";
                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@Material", objToma.material);
                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<MToma>> ObtenerListado()
        {
            List<MToma> listado = new List<MToma>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string selectQuery = "SELECT * FROM materialtoma";
                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            MToma objToma = new MToma
                            {
                                id_materialtoma = (int)reader["id_materialtoma"],
                                material = (string)reader["material"]
                            };
                            listado.Add(objToma);
                        }
                    }
                }
            }

            return listado;
        }

        public async Task<MToma> ObtenerDetalleAsync(int idToma)
        {
            MToma tomaDetalle = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string selectQuery = "SELECT * FROM materialtoma WHERE id_materialtoma = @Id";
                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    selectCommand.Parameters.AddWithValue("@Id", idToma);

                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            tomaDetalle = new MToma
                            {
                                id_materialtoma = (int)reader["id_materialtoma"],
                                material = (string)reader["material"]
                            };
                        }
                    }
                }
            }

            return tomaDetalle;
        }

        public async Task ModificarAsync(MToma objToma)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = "UPDATE materialtoma SET material = @Material WHERE id_materialtoma = @Id";
                using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@Id", objToma.id_materialtoma);
                    updateCommand.Parameters.AddWithValue("@Material", objToma.material);
                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task EliminarAsync(int idToma)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string deleteQuery = "DELETE FROM materialtoma WHERE id_materialtoma = @Id";
                using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                {
                    deleteCommand.Parameters.AddWithValue("@Id", idToma);
                    await deleteCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerComboMaterialesAsync(int id)
        {
            List<SelectListItem> listado = new List<SelectListItem>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string selectQuery = "SELECT * FROM materialtoma";
                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            SelectListItem option = new SelectListItem
                            {
                                Value = reader["id_materialtoma"].ToString(),
                                Text = (string)reader["material"],
                                Selected = (int)reader["id_materialtoma"] == id
                            };
                            listado.Add(option);
                        }
                    }
                }
            }

            return listado;
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<MToma> material, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo de Material Toma");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:D1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Material Toma";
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
                    worksheet.Cells[5, 1].Value = "Descripción";
                    worksheet.Cells[5, 2].Value = "Acción";
                    worksheet.Cells[5, 3].Value = "Número de Meses";
                    worksheet.Cells[5, 4].Value = "Cambiar de estado";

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
                    foreach (var algo in material)
                    {
                        worksheet.Cells[row, 1].Value = algo.material;
                     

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
                throw new Exception("Error al generar el catálogo de Material Toma en Excel", ex);
            }
        }
    }
}
