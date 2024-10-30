
using AQUA_CORE.Models;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.IO;
using AQUA_CORE.Models.ordenes;

namespace AQUA_CORE.servicios.ordenes
{
    public interface IRepositorioc_estadosordenes
    {
        Task CrearAsync(C_estadosordenes objestadosordenes);
        Task<IEnumerable<C_estadosordenes>> ObtenerListado();
        Task<IEnumerable<SelectListItem>> ObtenerComboAsync(int id);
        Task ModificarAsync(C_estadosordenes objestadosordenes);
        Task<C_estadosordenes> ObtenerDetalleAsync(int IDEstadosordenes);
        Task EliminarAsync(int id);
        Task<List<C_estadosordenes>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<C_estadosordenes> Estadosordenes, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
    }

    public class Repositorioc_estadosordenes : IRepositorioc_estadosordenes
    {
        private readonly string connectionString;

        public Repositorioc_estadosordenes(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<C_estadosordenes>> ObtenerListado()
        {
            List<C_estadosordenes> listado = new List<C_estadosordenes>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_estadosordenes";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                C_estadosordenes objestadosordenes = new C_estadosordenes
                                {
                                    IDEstadosordenes = reader["IDEstadosordenes"] != DBNull.Value ? (int)reader["IDEstadosordenes"] : 0,
                                    Estado = reader["Estado"] != DBNull.Value ? reader["Estado"].ToString() : null,
                                    Color = reader["Color"] != DBNull.Value ? reader["Color"].ToString() : null


                                };  

                                listado.Add(objestadosordenes);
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

                    string selectQuery = "SELECT * FROM c_estadosordenes";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem();
                                option.Value = reader["IDEstadosordenes"].ToString();
                                option.Text = reader["Estado"].ToString();
                                option.Value = reader["Color"].ToString();
                               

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


        public async Task CrearAsync(C_estadosordenes objestadosordenes)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO c_estadosordenes (Estado, Color) VALUES (@Value2, @Value3)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Value2", objestadosordenes.Estado);
                        insertCommand.Parameters.AddWithValue("@Value3", objestadosordenes.Color);
                       

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error al crear c_estadosordenes : {ex.Message}");
            }
        }

        public async Task ModificarAsync(C_estadosordenes objestadosordenes)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = "UPDATE c_estadosordenes SET Estado = @Estado, Color = @Color WHERE IDEstadosordenes = @IDEstadosordenes";

                using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@IDEstadosordenes", objestadosordenes.IDEstadosordenes);
                    updateCommand.Parameters.AddWithValue("@Estado", objestadosordenes.Estado);
                    updateCommand.Parameters.AddWithValue("@Color", objestadosordenes.Color);

                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
        }



        public async Task<C_estadosordenes> ObtenerDetalleAsync(int IDEstadosordenes)
        {
            C_estadosordenes estadosordenesDireccion = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_estadosordenes WHERE IDEstadosordenes = @IDEstadosordenes";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDEstadosordenes", IDEstadosordenes);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                estadosordenesDireccion = new C_estadosordenes
                                {
                                    IDEstadosordenes = reader["IDEstadosordenes"] != DBNull.Value ? (int)reader["IDEstadosordenes"] : 0,
                                    Estado = reader["Estado"] != DBNull.Value ? reader["Estado"].ToString() : null,
                                    Color = reader["Color"] != DBNull.Value ? reader["Color"].ToString() : null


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

            return estadosordenesDireccion;
        }


        public async Task EliminarAsync(int IDEstadosordenes)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM c_estadosordenes WHERE IDEstadosordenes = @IDEstadosordenes";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@IDEstadosordenes", IDEstadosordenes);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el almacén: {ex.Message}");
            }
        }
        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<C_estadosordenes> Estadosordenes, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo C_estadosordenes");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Encabezado
                    worksheet.Cells["A1"].Value = "Listado de c_estadosordenes";
                    worksheet.Cells["A2"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Value = DateTime.UtcNow.ToString("dd-MM-yyyy");


                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "IDEstadosordenes";
                    worksheet.Cells[5, 2].Value = " Estado";
                    worksheet.Cells[5, 3].Value = "Color";
                    

                    // Estilo
                    worksheet.Cells["A1:C1"].Style.Font.Bold = true;
                    worksheet.Cells["A5:C5"].Style.Font.Bold = true;

                    // Datos
                    int row = 6;
                    foreach (var estadosordenes in Estadosordenes)
                    {
                        worksheet.Cells[row, 1].Value = estadosordenes.IDEstadosordenes;
                        worksheet.Cells[row, 2].Value = estadosordenes.Estado;
                        worksheet.Cells[row, 3].Value = estadosordenes.Color;
                       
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

        public async Task<List<C_estadosordenes>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal)
        {

            List<C_estadosordenes> listado = new List<C_estadosordenes>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_estadosordenes where fecha>=@fechainicio and fecha<=@fechafinal  order by fecha, IDEstadosordenes ";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@fechainicio", fechainicio);
                        selectCommand.Parameters.AddWithValue("@fechafinal", fechafinal);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                C_estadosordenes C_estadosordenes = new C_estadosordenes
                                {
                                    IDEstadosordenes = (int)reader["IDEstadosordenes"],
                                    Estado = (string)reader["Estado"],
                                    Color = (string)reader["Color"]
                                    



                                };

                                listado.Add(C_estadosordenes);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado: {ex.Message}");
            }

            return listado;
        }
    }
}