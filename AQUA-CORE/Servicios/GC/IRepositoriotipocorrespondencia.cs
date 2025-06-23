using AQUA_CORE.Models;
using AQUA_CORE.Models.GC;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioTipoCorrespondencia
    {
        Task CrearAsync(tipocorrespondencia obj);
        Task<IEnumerable<tipocorrespondencia>> ObtenerListado();
        Task<IEnumerable<SelectListItem>> ObtenerTipoCorrespondenciaSelectListAsync(int? idSeleccionado = null);
        Task<tipocorrespondencia> ObtenerDetalleAsync(int id);
        Task ModificarAsync(tipocorrespondencia obj);
        Task EliminarAsync(int id);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<tipocorrespondencia> listado, string nombreEmpresa);
        Task<IEnumerable<tipocorrespondencia>> ObtenerPorInicialProcedenciaAsync(string inicial);
    }

    public class RepositorioTipoCorrespondencia : IRepositorioTipoCorrespondencia
    {
        private readonly string connectionString;

        public RepositorioTipoCorrespondencia(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<tipocorrespondencia>> ObtenerPorInicialProcedenciaAsync(string inicial)
        {
            var lista = new List<tipocorrespondencia>();
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"SELECT * FROM tipocorrespondencia WHERE LEFT(Procedencia, 1) = @Inicial";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Inicial", inicial);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new tipocorrespondencia
                {
                    IDTipoDocto = reader.GetInt32("IDTipoDocto"),
                    Descripcion = reader["Descripcion"].ToString(),
                    Procedencia = reader["Procedencia"].ToString()
                });
            }

            return lista;
        }

        public async Task CrearAsync(tipocorrespondencia obj)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO tipocorrespondencia (Descripcion, Procedencia) VALUES (@Descripcion, @Procedencia)";

                using var command = new MySqlCommand(insertQuery, connection);
                command.Parameters.AddWithValue("@Descripcion", obj.Descripcion);
                command.Parameters.AddWithValue("@Procedencia", obj.Procedencia);

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en CrearAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<tipocorrespondencia>> ObtenerListado()
        {
            var listado = new List<tipocorrespondencia>();

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                string selectQuery = "SELECT IDTipoDocto, Descripcion, Procedencia FROM tipocorrespondencia";

                using var command = new MySqlCommand(selectQuery, connection);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    listado.Add(new tipocorrespondencia
                    {
                        IDTipoDocto = reader.GetInt32("IDTipoDocto"),
                        Descripcion = reader.GetString("Descripcion"),
                        Procedencia = reader.GetString("Procedencia")
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ObtenerListado: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerTipoCorrespondenciaSelectListAsync(int? idSeleccionado = null)
        {
            var lista = new List<SelectListItem>();
            var items = await ObtenerListado();

            foreach (var item in items)
            {
                lista.Add(new SelectListItem
                {
                    Value = item.IDTipoDocto.ToString(),
                    Text = item.Descripcion,
                    Selected = (idSeleccionado.HasValue && item.IDTipoDocto == idSeleccionado.Value)
                });
            }
            return lista;
        }

        public async Task<tipocorrespondencia> ObtenerDetalleAsync(int id)
        {
            tipocorrespondencia obj = null;

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                string selectQuery = "SELECT IDTipoDocto, Descripcion, Procedencia FROM tipocorrespondencia WHERE IDTipoDocto = @id";

                using var command = new MySqlCommand(selectQuery, connection);
                command.Parameters.AddWithValue("@id", id);

                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    obj = new tipocorrespondencia
                    {
                        IDTipoDocto = reader.GetInt32("IDTipoDocto"),
                        Descripcion = reader.GetString("Descripcion"),
                        Procedencia = reader.GetString("Procedencia")
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ObtenerDetalleAsync: {ex.Message}");
            }
            return obj;
        }

        public async Task ModificarAsync(tipocorrespondencia obj)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                string updateQuery = "UPDATE tipocorrespondencia SET Descripcion = @Descripcion, Procedencia = @Procedencia WHERE IDTipoDocto = @IDTipoDocto";

                using var command = new MySqlCommand(updateQuery, connection);
                command.Parameters.AddWithValue("@Descripcion", obj.Descripcion);
                command.Parameters.AddWithValue("@Procedencia", obj.Procedencia);
                command.Parameters.AddWithValue("@IDTipoDocto", obj.IDTipoDocto);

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

                string deleteQuery = "DELETE FROM tipocorrespondencia WHERE IDTipoDocto = @id";

                using var command = new MySqlCommand(deleteQuery, connection);
                command.Parameters.AddWithValue("@id", id);

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en EliminarAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<tipocorrespondencia> listado, string nombreEmpresa)
        {
            var stream = new MemoryStream();

            try
            {
                using var package = new ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets.Add("TipoCorrespondencia");

                // Headers
                worksheet.Cells[1, 1].Value = "ID";
                worksheet.Cells[1, 2].Value = "Descripción";
                worksheet.Cells[1, 3].Value = "Procedencia";

                using (var headerRange = worksheet.Cells[1, 1, 1, 3])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                int row = 2;
                foreach (var item in listado)
                {
                    worksheet.Cells[row, 1].Value = item.IDTipoDocto;
                    worksheet.Cells[row, 2].Value = item.Descripcion;
                    worksheet.Cells[row, 3].Value = item.Procedencia.ToString();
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
