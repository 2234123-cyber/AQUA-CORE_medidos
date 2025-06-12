using Microsoft.AspNetCore.Mvc.Rendering;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using AQUA_CORE.Models.GC;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioEstadoCorrespondecia
    {
        Task CrearAsync(Estado obj);
        Task<IEnumerable<Estado>> ObtenerListado();
        Task<IEnumerable<SelectListItem>> ObtenerEstadoSelectListAsync(int? idSeleccionado = null);
        Task<Estado> ObtenerDetalleAsync(int id);
        Task ModificarAsync(Estado obj);
        Task EliminarAsync(int id);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Estado> listado, string nombreEmpresa);
    }

    public class RepositorioEstadoCorrespondecia : IRepositorioEstadoCorrespondecia
    {
        private readonly string connectionString;

        public RepositorioEstadoCorrespondecia(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        // Crear un nuevo estado
        public async Task CrearAsync(Estado obj)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO estadocorrespondencia (estado) VALUES (@estado)";

                using var command = new MySqlCommand(insertQuery, connection);
                command.Parameters.AddWithValue("@estado", obj.estado);

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en CrearAsync: {ex.Message}");
                throw;
            }
        }

        // Obtener todos los estados
        public async Task<IEnumerable<Estado>> ObtenerListado()
        {
            var listado = new List<Estado>();

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                string selectQuery = "SELECT IDEstado, estado FROM estadocorrespondencia";

                using var command = new MySqlCommand(selectQuery, connection);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    listado.Add(new Estado
                    {
                        IDEstado = reader.GetInt32("IDEstado"),
                        estado = reader.GetString("estado")
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ObtenerListado: {ex.Message}");
            }

            return listado;
        }

        // Obtener lista de estados para un dropdown
        public async Task<IEnumerable<SelectListItem>> ObtenerEstadoSelectListAsync(int? idSeleccionado = null)
        {
            var lista = new List<SelectListItem>();
            var items = await ObtenerListado();

            foreach (var item in items)
            {
                lista.Add(new SelectListItem
                {
                    Value = item.IDEstado.ToString(),
                  
                    Selected = (idSeleccionado.HasValue && item.IDEstado == idSeleccionado.Value)
                });
            }
            return lista;
        }

        // Obtener detalles de un estado por ID
        public async Task<Estado> ObtenerDetalleAsync(int id)
        {
            Estado obj = null;

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                string selectQuery = "SELECT IDEstado, estado FROM estadocorrespondencia WHERE IDEstado = @id";

                using var command = new MySqlCommand(selectQuery, connection);
                command.Parameters.AddWithValue("@id", id);

                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    obj = new Estado
                    {
                        IDEstado = reader.GetInt32("IDEstado"),
                        estado = reader.GetString("estado")
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ObtenerDetalleAsync: {ex.Message}");
            }
            return obj;
        }

        // Modificar un estado existente
        public async Task ModificarAsync(Estado obj)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                string updateQuery = "UPDATE estadocorrespondencia SET estado = @estado WHERE IDEstado = @IDEstado";

                using var command = new MySqlCommand(updateQuery, connection);
                command.Parameters.AddWithValue("@estado", obj.estado);
                command.Parameters.AddWithValue("@IDEstado", obj.IDEstado);

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ModificarAsync: {ex.Message}");
                throw;
            }
        }

        // Eliminar un estado
        public async Task EliminarAsync(int id)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                string deleteQuery = "DELETE FROM estadocorrespondencia WHERE IDEstado = @id";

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

        // Generar catálogo de estados en Excel
        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Estado> listado, string nombreEmpresa)
        {
            var stream = new MemoryStream();

            try
            {
                using var package = new ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets.Add("");

                // Cabeceras
                worksheet.Cells[1, 1].Value = "ID";
                worksheet.Cells[1, 2].Value = "estadocorrespondencia";

                using (var headerRange = worksheet.Cells[1, 1, 1, 2])
                {
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                int row = 2;
                foreach (var item in listado)
                {
                    worksheet.Cells[row, 1].Value = item.IDEstado;
                    worksheet.Cells[row, 2].Value = item.estado;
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

