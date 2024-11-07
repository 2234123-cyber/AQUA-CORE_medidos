//REPOSITORIO ALMACENES
using AQUA_CORE.Models;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.IO;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioAlmacenes
    {
        Task CrearAsync(CAlmacenes objAlmacen);
        Task<IEnumerable<CAlmacenes>> ObtenerListado();
        Task<IEnumerable<SelectListItem>> ObtenerComboAsync(int id);
        Task ModificarAsync(CAlmacenes objAlmacen);
        Task<CAlmacenes> ObtenerDetalleAsync(int idAlmacen);
        Task EliminarAsync(int idAlmacen);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CAlmacenes> almacenes, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();

        Task<string> ObtenerNombreAlmacenPorInventarioAsync(string claveAlmacen);
    }

    public class RepositorioAlmacenes : IRepositorioAlmacenes
    {
        private readonly string connectionString;

        public RepositorioAlmacenes(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CAlmacenes>> ObtenerListado()
        {
            List<CAlmacenes> listado = new List<CAlmacenes>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_almacenes";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CAlmacenes objAlmacen = new CAlmacenes
                                {
                                    IDAlmacenes = (int)reader["IDAlmacenes"],
                                    Nombre_almacen = (string)reader["Nombre_almacen"],
                                    Responsable = (string)reader["Responsable"]
                                };

                                listado.Add(objAlmacen);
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

                    string selectQuery = "SELECT * FROM c_almacenes";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem();
                                option.Value = reader["IDAlmacenes"].ToString();
                                option.Text = reader["Nombre_almacen"].ToString();
                                option.Selected = (reader["IDAlmacenes"].ToString() == id.ToString());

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

        public async Task CrearAsync(CAlmacenes objAlmacen)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO c_almacenes (Nombre_almacen, Responsable) VALUES (@Nombre, @Responsable)";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@Nombre", objAlmacen.Nombre_almacen);
                    insertCommand.Parameters.AddWithValue("@Responsable", objAlmacen.Responsable);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarAsync(CAlmacenes objAlmacen)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = "UPDATE c_almacenes SET Nombre_almacen = @Nombre, Responsable = @Responsable WHERE IDAlmacenes = @ID";

                using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@ID", objAlmacen.IDAlmacenes);
                    updateCommand.Parameters.AddWithValue("@Nombre", objAlmacen.Nombre_almacen);
                    updateCommand.Parameters.AddWithValue("@Responsable", objAlmacen.Responsable);

                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<CAlmacenes> ObtenerDetalleAsync(int idAlmacen)
        {
            CAlmacenes almacenDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_almacenes WHERE IDAlmacenes = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", idAlmacen);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                almacenDetalle = new CAlmacenes
                                {
                                    IDAlmacenes = (int)reader["IDAlmacenes"],
                                    Nombre_almacen = (string)reader["Nombre_almacen"],
                                    Responsable = (string)reader["Responsable"]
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

            return almacenDetalle;
        }

        public async Task EliminarAsync(int idAlmacen)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM c_almacenes WHERE IDAlmacenes = @ID";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ID", idAlmacen);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el almacén: {ex.Message}");
            }
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CAlmacenes> almacenes, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Almacenes");

                    // Encabezado
                    worksheet.Cells["A1"].Value = "Listado de Almacenes";
                    worksheet.Cells["A2"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Value = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "ID";
                    worksheet.Cells[5, 2].Value = "Nombre Almacén";
                    worksheet.Cells[5, 3].Value = "Responsable";

                    // Estilo
                    worksheet.Cells["A1:C1"].Style.Font.Bold = true;
                    worksheet.Cells["A5:C5"].Style.Font.Bold = true;

                    // Datos
                    int row = 6;
                    foreach (var almacen in almacenes)
                    {
                        worksheet.Cells[row, 1].Value = almacen.IDAlmacenes;
                        worksheet.Cells[row, 2].Value = almacen.Nombre_almacen;
                        worksheet.Cells[row, 3].Value = almacen.Responsable;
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
                throw new Exception("Error al generar el catálogo de almacenes en Excel", ex);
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


        // Agregar una nueva función en el servicio para obtener el nombre de la empresa
        public async Task<string> ObtenerNombreEmpresaAsync()
        {
            string nombreEmpresa = null;

            try
            {
                Console.WriteLine("Intentando obtener el nombre de la empresa...");

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    Console.WriteLine("Conexión abierta.");

                    string selectQuery = "SELECT Nombre_Empresa FROM empresa ";
                    Console.WriteLine("Query SQL: " + selectQuery);

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                nombreEmpresa = reader.GetString("Nombre_Empresa");
                                Console.WriteLine("Nombre de empresa obtenido: " + nombreEmpresa);
                            }
                            else
                            {
                                Console.WriteLine("No se encontraron filas en el resultado.");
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



        public async Task<string> ObtenerNombreAlmacenPorInventarioAsync(string claveAlmacen)
        {
            string nombreRegion = string.Empty;

            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT Nombre_almacen FROM c_almacenes WHERE IDAlmacenes = @IDAlmacenes";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@IDAlmacenes", claveAlmacen);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            nombreRegion = reader.GetString("Nombre_almacen");
                        }
                    }
                }
            }

            return nombreRegion;
        }


    }

}