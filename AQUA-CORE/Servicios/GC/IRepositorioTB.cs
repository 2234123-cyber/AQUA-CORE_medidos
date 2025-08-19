using AQUA_CORE.Models.GC;
using Microsoft.AspNetCore.Mvc.Rendering;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.Data;
using MySql.Data.MySqlClient;
namespace AQUA_CORE.Servicios.GC
{
    public interface IRepositorioTB
    {
        
        
            Task CrearAsync(TipoBeneficio obj);
            Task<IEnumerable<TipoBeneficio>> ObtenerListado();
            Task<IEnumerable<SelectListItem>> ObtenerTipoBeneficioSelectListAsync(int? idSeleccionado = null);
            Task<TipoBeneficio> ObtenerDetalleAsync(int id);
            Task ModificarAsync(TipoBeneficio obj);
            Task EliminarAsync(int id);
            Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<TipoBeneficio> listado, string nombreEmpresa);
        }
        public class RepositorioTB : IRepositorioTB
        {
            private readonly string connectionString;

            public RepositorioTB(IConfiguration configuration)
            {
                connectionString = configuration.GetConnectionString("ConexionMySql");
            }

            public async Task CrearAsync(TipoBeneficio obj)
            {
                try
                {
                    using var connection = new MySqlConnection(connectionString);
                    await connection.OpenAsync();

                    string query = "INSERT INTO tipo_beneficio (Beneficio) VALUES (@Beneficio)";
                    using var command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Beneficio", obj.Beneficio);

                    await command.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en CrearAsync: {ex.Message}");
                    throw;
                }
            }

            public async Task<IEnumerable<TipoBeneficio>> ObtenerListado()
            {
                var lista = new List<TipoBeneficio>();

                try
                {
                    using var connection = new MySqlConnection(connectionString);
                    await connection.OpenAsync();

                    string query = "SELECT IDBeneficio, Beneficio FROM tipobeneficio";
                    using var command = new MySqlCommand(query, connection);
                    using var reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        lista.Add(new TipoBeneficio
                        {
                            IDBeneficio = (int)reader["IDBeneficio"],
                            Beneficio = (string)reader["Beneficio"]
                        });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en ObtenerListado: {ex.Message}");
                }

                return lista;
            }

            public async Task<IEnumerable<SelectListItem>> ObtenerTipoBeneficioSelectListAsync(int? idSeleccionado = null)
            {
                var lista = new List<SelectListItem>();
                var items = await ObtenerListado();

                foreach (var item in items)
                {
                    lista.Add(new SelectListItem
                    {
                        Value = item.IDBeneficio.ToString(),
                        Text = item.Beneficio.ToString(), // puedes adaptar este texto si hay descripción
                        Selected = idSeleccionado.HasValue && item.IDBeneficio == idSeleccionado.Value
                    });
                }

                return lista;
            }

            public async Task<TipoBeneficio> ObtenerDetalleAsync(int id)
            {
                TipoBeneficio obj = null;

                try
                {
                    using var connection = new MySqlConnection(connectionString);
                    await connection.OpenAsync();

                    string query = "SELECT IDBeneficio, Beneficio FROM tipobeneficio WHERE IDBeneficio = @id";
                    using var command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", id);

                    using var reader = await command.ExecuteReaderAsync();

                    if (await reader.ReadAsync())
                    {
                        obj = new TipoBeneficio
                        {
                            IDBeneficio = (int)reader["IDBeneficio"],
                            Beneficio = (string)reader["Beneficio"]
                        };
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en ObtenerDetalleAsync: {ex.Message}");
                }

                return obj;
            }

            public async Task ModificarAsync(TipoBeneficio obj)
            {
                try
                {
                    using var connection = new MySqlConnection(connectionString);
                    await connection.OpenAsync();

                    string query = "UPDATE tipobeneficio SET Beneficio = @Beneficio WHERE IDBeneficio = @IDBeneficio";
                    using var command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Beneficio", obj.Beneficio);
                    command.Parameters.AddWithValue("@IDBeneficio", obj.IDBeneficio);

                    await command.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en ModificarAsync: {ex.Message}");
                    throw;
                }
            }

            public async Task EliminarAsync(int id)
            {
                try
                {
                    using var connection = new MySqlConnection(connectionString);
                    await connection.OpenAsync();

                    string query = "DELETE FROM tipobeneficio WHERE IDBeneficio = @id";
                    using var command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", id);

                    await command.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en EliminarAsync: {ex.Message}");
                    throw;
                }
            }

            public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<TipoBeneficio> listado, string nombreEmpresa)
            {
                var stream = new MemoryStream();

                try
                {
                    using var package = new ExcelPackage(stream);
                    var worksheet = package.Workbook.Worksheets.Add("TipoBeneficio");

                    // Cabeceras
                    worksheet.Cells[1, 1].Value = "ID";
                    worksheet.Cells[1, 2].Value = "Beneficio";

                    using (var header = worksheet.Cells[1, 1, 1, 2])
                    {
                        header.Style.Font.Bold = true;
                        header.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        header.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    }

                    int row = 2;
                    foreach (var item in listado)
                    {
                        worksheet.Cells[row, 1].Value = item.IDBeneficio;
                        worksheet.Cells[row, 2].Value = item.Beneficio;
                        row++;
                    }

                    worksheet.Cells.AutoFitColumns();
                    await package.SaveAsync();
                    stream.Position = 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en GenerarCatalogoExcelAsync: {ex.Message}");
                    throw;
                }

                return stream;
            }
        }

    }

