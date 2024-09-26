// REPOSITORIO ALMACENISTAS
using AQUA_CORE.Models;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.IO;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioAlmacenistas
    {
        Task CrearAsync(CAlmacenistas objAlmacenista);
        Task<IEnumerable<CAlmacenistas>> ObtenerListado();
        Task<IEnumerable<SelectListItem>> ObtenerComboAsync(int id);
        Task ModificarAsync(CAlmacenistas objAlmacenista);
        Task<CAlmacenistas> ObtenerDetalleAsync(int idAlmacenista);
        Task EliminarAsync(int idAlmacenista);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CAlmacenistas> almacenistas, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
    }

    public class RepositorioAlmacenistas : IRepositorioAlmacenistas
    {
        private readonly string connectionString;

        public RepositorioAlmacenistas(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CAlmacenistas>> ObtenerListado()
        {
            List<CAlmacenistas> listado = new List<CAlmacenistas>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_almacenistas";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CAlmacenistas objAlmacenista = new CAlmacenistas
                                {
                                    IDAlmacenista = (int)reader["IDAlmacenista"],
                                    Nombre = (string)reader["Nombre"],
                                    Telefono = (string)reader["Telefono"]
                                };

                                listado.Add(objAlmacenista);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerComboAsync(int id)
        {
            List<SelectListItem> listado = new List<SelectListItem>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_almacenistas";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem
                                {
                                    Value = reader["IDAlmacenista"].ToString(),
                                    Text = reader["Nombre"].ToString(),
                                    Selected = (reader["IDAlmacenista"].ToString() == id.ToString())
                                };

                                listado.Add(option);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el combo: {ex.Message}");
            }

            return listado;
        }

        public async Task CrearAsync(CAlmacenistas objAlmacenista)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO c_almacenistas (Nombre, Telefono) VALUES (@Nombre, @Telefono)";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@Nombre", objAlmacenista.Nombre);
                    insertCommand.Parameters.AddWithValue("@Telefono", objAlmacenista.Telefono);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarAsync(CAlmacenistas objAlmacenista)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = "UPDATE c_almacenistas SET Nombre = @Nombre, Telefono = @Telefono WHERE IDAlmacenista = @ID";

                using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@ID", objAlmacenista.IDAlmacenista);
                    updateCommand.Parameters.AddWithValue("@Nombre", objAlmacenista.Nombre);
                    updateCommand.Parameters.AddWithValue("@Telefono", objAlmacenista.Telefono);

                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<CAlmacenistas> ObtenerDetalleAsync(int idAlmacenista)
        {
            CAlmacenistas almacenistaDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_almacenistas WHERE IDAlmacenista = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", idAlmacenista);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                almacenistaDetalle = new CAlmacenistas
                                {
                                    IDAlmacenista = (int)reader["IDAlmacenista"],
                                    Nombre = (string)reader["Nombre"],
                                    Telefono = (string)reader["Telefono"]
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

            return almacenistaDetalle;
        }

        public async Task EliminarAsync(int idAlmacenista)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM c_almacenistas WHERE IDAlmacenista = @ID";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ID", idAlmacenista);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el almacenista: {ex.Message}");
            }
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CAlmacenistas> almacenistas, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Almacenistas");

                    // Encabezado
                    worksheet.Cells["A1"].Value = "Listado de Almacenistas";
                    worksheet.Cells["A2"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Value = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "ID";
                    worksheet.Cells[5, 2].Value = "Nombre";
                    worksheet.Cells[5, 3].Value = "Teléfono";

                    // Estilo
                    worksheet.Cells["A1:C1"].Style.Font.Bold = true;
                    worksheet.Cells["A5:C5"].Style.Font.Bold = true;

                    // Datos
                    int row = 6;
                    foreach (var almacenista in almacenistas)
                    {
                        worksheet.Cells[row, 1].Value = almacenista.IDAlmacenista;
                        worksheet.Cells[row, 2].Value = almacenista.Nombre;
                        worksheet.Cells[row, 3].Value = almacenista.Telefono;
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
                throw new Exception("Error al generar el catálogo de almacenistas en Excel", ex);
            }
        }

        public async Task<byte[]> ObtenerLogotipoEmpresaAsync()
        {
            byte[] logotipo = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT Logo_Empresa FROM empresa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                logotipo = (byte[])reader["Logo_Empresa"];
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el logotipo de la empresa: {ex.Message}");
            }

            return logotipo;
        }

        public async Task<string> ObtenerNombreEmpresaAsync()
        {
            string nombreEmpresa = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT Nombre_Empresa FROM empresa ";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                nombreEmpresa = reader.GetString("Nombre_Empresa");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el nombre de la empresa: {ex.Message}");
            }

            return nombreEmpresa;
        }
    }
}
