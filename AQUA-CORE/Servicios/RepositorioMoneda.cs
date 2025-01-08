// REPOSITORIO MONEDA
using AQUA_CORE.Models;
using AQUA_CORE.Models.Cfdi;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioMoneda
    {
        Task CrearAsync(CMonedum objMoneda);
        Task<IEnumerable<CMonedum>> ObtenerListadoAsync();

        Task<IEnumerable<SelectListItem>> getcombo(int id);
        Task ModificarAsync(CMonedum objMoneda);
        Task<CMonedum> ObtenerDetalleAsync(int idMoneda);
        Task EliminarAsync(int idMoneda);
        Task<ClsDatoString> ObtenerClaveMonedaAsync(int idMoneda);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CMonedum> monedas, string nombreEmpresa);
    }

    public class RepositorioMoneda : IRepositorioMoneda
    {
        private readonly string connectionString;

        public RepositorioMoneda(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CMonedum>> ObtenerListadoAsync()
        {
            List<CMonedum> listado = new List<CMonedum>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string selectQuery = "SELECT * FROM c_monedum"; // Reemplaza con el nombre correcto de tu tabla

                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            CMonedum objMoneda = new CMonedum
                            {
                                Idmoneda = (int)reader["Idmoneda"],
                                ClaveMoneda = (string)reader["ClaveMoneda"],
                                Descripcion = (string)reader["Descripcion"],
                                NoDecimales = (int)reader["NoDecimales"],
                                Variacion = reader["Variacion"] as int?
                            };
                            listado.Add(objMoneda);
                        }
                    }
                }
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

                    string selectQuery = "SELECT * FROM c_monedum order by "; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem();
                                bool sel = false;

                                if (reader["Idmoneda"].ToString() == id.ToString())
                                {
                                    sel = true;
                                }

                                // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                option.Value = (string)reader["Idmoneda"];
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

        public async Task CrearAsync(CMonedum objMoneda)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string insertQuery = "INSERT INTO c_monedum (ClaveMoneda, Descripcion, NoDecimales, Variacion) VALUES (@Clave, @Descripcion, @NoDecimales, @Variacion)";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@Clave", objMoneda.ClaveMoneda);
                    insertCommand.Parameters.AddWithValue("@Descripcion", objMoneda.Descripcion);
                    insertCommand.Parameters.AddWithValue("@NoDecimales", objMoneda.NoDecimales);
                    insertCommand.Parameters.AddWithValue("@Variacion", objMoneda.Variacion);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarAsync(CMonedum objMoneda)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string updateQuery = "UPDATE c_monedum SET ClaveMoneda = @Clave, Descripcion = @Descripcion, NoDecimales = @NoDecimales, Variacion = @Variacion WHERE Idmoneda = @Id";

                using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@Id", objMoneda.Idmoneda);
                    updateCommand.Parameters.AddWithValue("@Clave", objMoneda.ClaveMoneda);
                    updateCommand.Parameters.AddWithValue("@Descripcion", objMoneda.Descripcion);
                    updateCommand.Parameters.AddWithValue("@NoDecimales", objMoneda.NoDecimales);
                    updateCommand.Parameters.AddWithValue("@Variacion", objMoneda.Variacion);

                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<CMonedum> ObtenerDetalleAsync(int idMoneda)
        {
            CMonedum moneda = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string selectQuery = "SELECT * FROM c_monedum WHERE Idmoneda = @Id";

                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    selectCommand.Parameters.AddWithValue("@Id", idMoneda);

                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            moneda = new CMonedum
                            {
                                Idmoneda = (int)reader["Idmoneda"],
                                ClaveMoneda = (string)reader["ClaveMoneda"],
                                Descripcion = (string)reader["Descripcion"],
                                NoDecimales = (int)reader["NoDecimales"],
                                Variacion = reader["Variacion"] as int?
                            };
                        }
                    }
                }
            }

            return moneda;
        }

        public async Task EliminarAsync(int idMoneda)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string deleteQuery = "DELETE FROM c_monedum WHERE Idmoneda = @Id";

                using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                {
                    deleteCommand.Parameters.AddWithValue("@Id", idMoneda);
                    await deleteCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CMonedum> monedas, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catálogo Monedas");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    worksheet.Cells["A1:E1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Monedas";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                    worksheet.Cells["A2:E2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A3:E3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;

                    worksheet.Cells[5, 1].Value = "ID Moneda";
                    worksheet.Cells[5, 2].Value = "Clave Moneda";
                    worksheet.Cells[5, 3].Value = "Descripción";
                    worksheet.Cells[5, 4].Value = "Número de Decimales";
                    worksheet.Cells[5, 5].Value = "Variación";

                    int row = 6;
                    foreach (var moneda in monedas)
                    {
                        worksheet.Cells[row, 1].Value = moneda.Idmoneda;
                        worksheet.Cells[row, 2].Value = moneda.ClaveMoneda;
                        worksheet.Cells[row, 3].Value = moneda.Descripcion;
                        worksheet.Cells[row, 4].Value = moneda.NoDecimales;
                        worksheet.Cells[row, 5].Value = moneda.Variacion;

                        row++;
                    }

                    worksheet.Cells.AutoFitColumns();

                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    return stream;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar el catálogo de monedas en Excel", ex);
            }
        }

        public async Task<ClsDatoString> ObtenerClaveMonedaAsync(int idMoneda)
        {
            ClsDatoString claveMoneda = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Consulta SQL para obtener la clave de la moneda
                    string selectQuery = "SELECT ClaveMoneda AS Dato FROM c_monedum WHERE Idmoneda = @IDMoneda";

                    using (MySqlCommand selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        // Parámetro para evitar SQL Injection
                        selectCommand.Parameters.AddWithValue("@IDMoneda", idMoneda);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                // Asignar el valor a la clase ClsDatoString
                                claveMoneda = new ClsDatoString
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
                Console.WriteLine($"Error al obtener clave de la moneda: {ex.Message}");
            }

            return claveMoneda;
        }

    }
}
