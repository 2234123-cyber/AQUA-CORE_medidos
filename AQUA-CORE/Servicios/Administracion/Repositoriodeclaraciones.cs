using AQUA_CORE.Models;
using AQUA_CORE.Repositories;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace AQUA_CORE.Repositories
{
    public interface IDeclaracionesRepositorio
    {
        Task CrearAsync(Declaraciones declaracion);
        Task<IEnumerable<Declaraciones>> ObtenerListadoAsync();
        Task<Declaraciones> ObtenerDetalleAsync(int idDeclaracion);
        Task ModificarAsync(Declaraciones declaracion);
        Task EliminarAsync(int idDeclaracion);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Declaraciones> declaraciones, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
    }

    public class RepositorioDeclaraciones : IDeclaracionesRepositorio
    {
        private readonly string connectionString;

        public RepositorioDeclaraciones(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Declaraciones>> ObtenerListadoAsync()
        {
            var listado = new List<Declaraciones>();

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string selectQuery = "SELECT * FROM declaraciones";

                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var declaracion = new Declaraciones
                            {
                                IdDeclaraciones = reader.GetInt32("IdDeclaraciones"),
                                tipo = reader.GetString("tipo"),
                                Descripcion = reader.GetString("Descripcion")
                            };
                            listado.Add(declaracion);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
            }

            return listado;
        }

        public async Task CrearAsync(Declaraciones declaracion)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            string insertQuery = "SELECT * FROM c_formaservicio order by descripcion";

            using var insertCommand = new MySqlCommand(insertQuery, connection);
            insertCommand.Parameters.AddWithValue("@Descripcion", declaracion.Descripcion);
            insertCommand.Parameters.AddWithValue("@tipo", declaracion.tipo);

            await insertCommand.ExecuteNonQueryAsync();
        }

        public async Task ModificarAsync(Declaraciones declaracion)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            string updateQuery = "UPDATE declaraciones SET Descripcion = @Descripcion, tipo = @tipo WHERE IdDeclaraciones = @IdDeclaraciones";

            using var updateCommand = new MySqlCommand(updateQuery, connection);
            updateCommand.Parameters.AddWithValue("@IdDeclaraciones", declaracion.IdDeclaraciones);
            updateCommand.Parameters.AddWithValue("@tipo", declaracion.tipo);
            updateCommand.Parameters.AddWithValue("@Descripcion", declaracion.Descripcion);

            await updateCommand.ExecuteNonQueryAsync();
        }

        public async Task<Declaraciones> ObtenerDetalleAsync(int idDeclaracion)
        {
            Declaraciones declaracionDetalle = null;

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string selectQuery = "SELECT * FROM declaraciones WHERE IdDeclaraciones = @IdDeclaraciones";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                selectCommand.Parameters.AddWithValue("@IdDeclaraciones", idDeclaracion);

                using var reader = await selectCommand.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    declaracionDetalle = new Declaraciones
                    {
                        IdDeclaraciones = reader.GetInt32("IdDeclaraciones"),
                        tipo = reader.GetString("tipo"),
                        Descripcion = reader.GetString("Descripcion")
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de la declaración: {ex.Message}");
            }

            return declaracionDetalle;
        }

        public async Task EliminarAsync(int idDeclaracion)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string deleteQuery = "DELETE FROM declaraciones WHERE IdDeclaraciones = @IdDeclaraciones";

                using var deleteCommand = new MySqlCommand(deleteQuery, connection);
                deleteCommand.Parameters.AddWithValue("@IdDeclaraciones", idDeclaracion);
                await deleteCommand.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar la declaración: {ex.Message}");
            }
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Declaraciones> declaraciones, string nombreEmpresa)
        {
            try
            {
                using var package = new ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add("Catalogo Declaraciones");

                // Configuración del encabezado
                worksheet.Cells["A1"].Value = "Listado de declaraciones";
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                worksheet.Cells[5, 1].Value = "IdDeclaraciones";
                worksheet.Cells[5, 2].Value = "Tipo";
                worksheet.Cells[5, 3].Value = "Descripción";

                worksheet.Cells["A5:C5"].Style.Font.Bold = true;

                // Rellenar datos
                int row = 6;
                foreach (var declaracion in declaraciones)
                {
                    worksheet.Cells[row, 1].Value = declaracion.IdDeclaraciones;
                    worksheet.Cells[row, 2].Value = declaracion.tipo;
                    worksheet.Cells[row, 3].Value = declaracion.Descripcion;
                    row++;
                }

                worksheet.Cells.AutoFitColumns();
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                return stream;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar el catálogo de declaraciones en Excel", ex);
            }
        }

        public async Task<byte[]> ObtenerLogotipoEmpresaAsync()
        {
            // Implementar según sea necesario
            return null;
        }

        public async Task<string> ObtenerNombreEmpresaAsync()
        {
            // Implementar según sea necesario
            return null;
        }
    }
}
