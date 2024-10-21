using AQUA_CORE.Models;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios.Administracion
{
    public interface IFactibilidadRepositorio
    {
        Task CrearAsync(Factibilidad factibilidad);
        Task<IEnumerable<Factibilidad>> ObtenerListadoAsync();
        Task<Factibilidad> ObtenerDetalleAsync(int idFactibilidad);
        Task ModificarAsync(Factibilidad factibilidad);
        Task EliminarAsync(int idFactibilidad);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Factibilidad> factibilidades, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
    }

    public class RepositorioFactibilidad : IFactibilidadRepositorio
    {
        private readonly string connectionString;

        public RepositorioFactibilidad(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Factibilidad>> ObtenerListadoAsync()
        {
            var listado = new List<Factibilidad>();

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string selectQuery = "SELECT * FROM factibilidades";

                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var factibilidad = new Factibilidad
                            {
                                ID_Factibilidad = reader.GetInt32("ID_Factibilidad"),
                                ID_Solicitud = reader.IsDBNull("ID_Solicitud") ? (int?)null : reader.GetInt32("ID_Solicitud"),
                                Fecha_Inspeccion = reader.IsDBNull("Fecha_inspeccion") ? (DateTime?)null : reader.GetDateTime("Fecha_inspeccion"),
                                ID_Tipo_Verificado = reader.IsDBNull("ID_tipo_verificado") ? (int?)null : reader.GetInt32("ID_tipo_verificado"),
                                ID_Brigada = reader.IsDBNull("ID_Brigada") ? (int?)null : reader.GetInt32("ID_Brigada"),
                                Visita = reader.IsDBNull("Visita") ? (DateTime?)null : reader.GetDateTime("Visita"),
                                Visitas_2 = reader.IsDBNull("Visitas_2") ? (DateTime?)null : reader.GetDateTime("Visitas_2"),
                                ID_Diametro_Toma = reader.IsDBNull("ID_Diametro_toma") ? (int?)null : reader.GetInt32("ID_Diametro_toma")
                            };
                            listado.Add(factibilidad);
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

        public async Task CrearAsync(Factibilidad factibilidad)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            string insertQuery = "INSERT INTO factibilidades (ID_Solicitud, Fecha_inspeccion, ID_tipo_verificado, ID_Brigada, Visita, Visitas_2, ID_Diametro_toma) " +
                                 "VALUES (@ID_Solicitud, @Fecha_inspeccion, @ID_tipo_verificado, @ID_Brigada, @Visita, @Visitas_2, @ID_Diametro_toma)";

            using var insertCommand = new MySqlCommand(insertQuery, connection);
            insertCommand.Parameters.AddWithValue("@ID_Solicitud", (object)factibilidad.ID_Solicitud ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@Fecha_inspeccion", (object)factibilidad.Fecha_Inspeccion ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@ID_tipo_verificado", (object)factibilidad.ID_Tipo_Verificado ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@ID_Brigada", (object)factibilidad.ID_Brigada ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@Visita", (object)factibilidad.Visita ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@Visitas_2", (object)factibilidad.Visitas_2 ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@ID_Diametro_toma", (object)factibilidad.ID_Diametro_Toma ?? DBNull.Value);

            await insertCommand.ExecuteNonQueryAsync();
        }

        public async Task ModificarAsync(Factibilidad factibilidad)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            string updateQuery = "UPDATE factibilidades SET ID_Solicitud = @ID_Solicitud, Fecha_inspeccion = @Fecha_inspeccion, " +
                                 "ID_tipo_verificado = @ID_tipo_verificado, ID_Brigada = @ID_Brigada, Visita = @Visita, " +
                                 "Visitas_2 = @Visitas_2, ID_Diametro_toma = @ID_Diametro_toma WHERE ID_Factibilidades = @ID_Factibilidad";

            using var updateCommand = new MySqlCommand(updateQuery, connection);
            updateCommand.Parameters.AddWithValue("@ID_Factibilidad", factibilidad.ID_Factibilidad);
            updateCommand.Parameters.AddWithValue("@ID_Solicitud", (object)factibilidad.ID_Solicitud ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@Fecha_inspeccion", (object)factibilidad.Fecha_Inspeccion ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@ID_tipo_verificado", (object)factibilidad.ID_Tipo_Verificado ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@ID_Brigada", (object)factibilidad.ID_Brigada ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@Visita", (object)factibilidad.Visita ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@Visitas_2", (object)factibilidad.Visitas_2 ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@ID_Diametro_toma", (object)factibilidad.ID_Diametro_Toma ?? DBNull.Value);

            await updateCommand.ExecuteNonQueryAsync();
        }

        public async Task<Factibilidad> ObtenerDetalleAsync(int idFactibilidad)
        {
            Factibilidad factibilidadDetalle = null;

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string selectQuery = "SELECT * FROM factibilidades WHERE ID_Factibilidades = @ID_Factibilidad";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                selectCommand.Parameters.AddWithValue("@ID_Factibilidad", idFactibilidad);

                using var reader = await selectCommand.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    factibilidadDetalle = new Factibilidad
                    {
                        ID_Factibilidad = reader.GetInt32("ID_Factibilidad"),
                        ID_Solicitud = reader.IsDBNull("ID_Solicitud") ? (int?)null : reader.GetInt32("ID_Solicitud"),
                        Fecha_Inspeccion = reader.IsDBNull("Fecha_inspeccion") ? (DateTime?)null : reader.GetDateTime("Fecha_inspeccion"),
                        ID_Tipo_Verificado = reader.IsDBNull("ID_tipo_verificado") ? (int?)null : reader.GetInt32("ID_tipo_verificado"),
                        ID_Brigada = reader.IsDBNull("ID_Brigada") ? (int?)null : reader.GetInt32("ID_Brigada"),
                        Visita = reader.IsDBNull("Visita") ? (DateTime?)null : reader.GetDateTime("Visita"),
                        Visitas_2 = reader.IsDBNull("Visitas_2") ? (DateTime?)null : reader.GetDateTime("Visitas_2"),
                        ID_Diametro_Toma = reader.IsDBNull("ID_Diametro_toma") ? (int?)null : reader.GetInt32("ID_Diametro_toma")
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de la factibilidad: {ex.Message}");
            }

            return factibilidadDetalle;
        }

        public async Task EliminarAsync(int idFactibilidad)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string deleteQuery = "DELETE FROM factibilidades WHERE ID_Factibilidad = @ID_Factibilidad";

                using var deleteCommand = new MySqlCommand(deleteQuery, connection);
                deleteCommand.Parameters.AddWithValue("@ID_Factibilidad", idFactibilidad);
                await deleteCommand.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar la factibilidad: {ex.Message}");
            }
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Factibilidad> factibilidades, string nombreEmpresa)
        {
            try
            {
                using var package = new ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add("Catálogo de Factibilidades");

                // Configuración del encabezado
                worksheet.Cells["A1"].Value = "Listado de Factibilidades";
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                worksheet.Cells[5, 1].Value = "ID";
                worksheet.Cells[5, 2].Value = "ID Solicitud";
                worksheet.Cells[5, 3].Value = "Fecha Inspección";
                worksheet.Cells[5, 4].Value = "ID Tipo Verificado";
                worksheet.Cells[5, 5].Value = "ID Brigada";
                worksheet.Cells[5, 6].Value = "Visita";
                worksheet.Cells[5, 7].Value = "Visitas 2";
                worksheet.Cells[5, 8].Value = "ID Diámetro Toma";

                worksheet.Cells["A5:H5"].Style.Font.Bold = true;

                // Rellenar datos
                int row = 6;
                foreach (var factibilidad in factibilidades)
                {
                    worksheet.Cells[row, 1].Value = factibilidad.ID_Factibilidad;
                    worksheet.Cells[row, 2].Value = factibilidad.ID_Solicitud;
                    worksheet.Cells[row, 3].Value = factibilidad.Fecha_Inspeccion?.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 4].Value = factibilidad.ID_Tipo_Verificado;
                    worksheet.Cells[row, 5].Value = factibilidad.ID_Brigada;
                    worksheet.Cells[row, 6].Value = factibilidad.Visita?.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 7].Value = factibilidad.Visitas_2?.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 8].Value = factibilidad.ID_Diametro_Toma;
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
                throw new Exception("Error al generar el catálogo de factibilidades en Excel", ex);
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
