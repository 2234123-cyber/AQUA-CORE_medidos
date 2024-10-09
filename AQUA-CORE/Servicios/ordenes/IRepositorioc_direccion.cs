
using AQUA_CORE.Models;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.IO;
using AQUA_CORE.Models.ordenes;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioc_direccion
    {
        Task CrearAsync(c_direccion objdireccion);
        Task<IEnumerable<c_direccion>> ObtenerListado();
        Task<IEnumerable<SelectListItem>> ObtenerComboAsync(int id);
        Task ModificarAsync(c_direccion objdireccion);
        Task<c_direccion> ObtenerDetalleAsync(int ID);
        Task EliminarAsync(int id);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<c_direccion> direcciones, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
    }

    public class Repositorioc_direccion : IRepositorioc_direccion
    {
        private readonly string connectionString;

        public Repositorioc_direccion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<c_direccion>> ObtenerListado()
        {
            List<c_direccion> listado = new List<c_direccion>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_direccion";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                c_direccion objdireccion = new c_direccion
                                {
                                    ID = (int)reader["ID"],
                                    NOMBRE = (string)reader["NOMBRE"],
                                    RESPONSABLE = (string)reader["RESPONSABLE"]
                                };

                                listado.Add(objdireccion);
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

                    string selectQuery = "SELECT * FROM c_direccion";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem();
                                option.Value = reader["ID"].ToString();
                                option.Text = reader["NOMBRRE"].ToString();
                                option.Selected = (reader["RESPONSABLE"].ToString() == id.ToString());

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

        public async Task CrearAsync(c_direccion objdireccion)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO c_direccion (NOMBRE, RESPONSABLE) VALUES (@NOMBRE, @RESPONSABLE)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Nombre", objdireccion.NOMBRE);
                        insertCommand.Parameters.AddWithValue("@Responsable", objdireccion.RESPONSABLE);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error al crear direccion: {ex.Message}");
            }
        }


        public async Task ModificarAsync(c_direccion objdireccion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = "UPDATE c_direccion SET NOMBRE = @NOMBRE, RESPONSABLE = @RESPONSABLE WHERE ID = @ID";

                using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@ID", objdireccion.ID);
                    updateCommand.Parameters.AddWithValue("@Nombre", objdireccion.NOMBRE);
                    updateCommand.Parameters.AddWithValue("@Responsable", objdireccion.RESPONSABLE);

                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<c_direccion> ObtenerDetalleAsync(int ID)
        {
            c_direccion direccionDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_direccion WHERE ID = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", ID);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                direccionDetalle = new c_direccion
                                {
                                    ID = (int)reader["ID"],
                                    NOMBRE = (string)reader["NOMBRE"],
                                    RESPONSABLE = (string)reader["RESPONSABLE"]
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

            return direccionDetalle;
        }

        public async Task EliminarAsync(int ID)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM c_direccion WHERE ID = @ID";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ID", ID);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el almacén: {ex.Message}");
            }
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<c_direccion> direcciones, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo direcciones");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Encabezado
                    worksheet.Cells["A1"].Value = "Listado de direcciones";
                    worksheet.Cells["A2"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Value = DateTime.UtcNow.ToString("dd-MM-yyyy");


                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "ID";
                    worksheet.Cells[5, 2].Value = " NOMBRE";
                    worksheet.Cells[5, 3].Value = "RESPONSABLE";

                    // Estilo
                    worksheet.Cells["A1:C1"].Style.Font.Bold = true;
                    worksheet.Cells["A5:C5"].Style.Font.Bold = true;

                    // Datos
                    int row = 6;
                    foreach (var direccion in direcciones)
                    {
                        worksheet.Cells[row, 1].Value = direccion.ID;
                        worksheet.Cells[row, 2].Value = direccion.NOMBRE;
                        worksheet.Cells[row, 3].Value = direccion.RESPONSABLE;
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
                throw new Exception("Error al generar el catálogo de Direcciones en Excel", ex);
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


    }

}