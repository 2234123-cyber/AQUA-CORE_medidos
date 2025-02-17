using AQUA_CORE.Models;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using AQUA_CORE.Models.caja;
using OfficeOpenXml;
using AQUA_CORE.Models.Padron;

namespace AQUA_CORE.cfdi
{
    public interface IRepositorioTipoComprobante
    {
        Task CrearAsync(CTipocomprobante objComprobante);
        Task<IEnumerable<CTipocomprobante>> ObtenerListado();
        Task<CTipocomprobante> ObtenerDetalleAsync(int IdtipoComprobante);
        Task ModificarAsync(CTipocomprobante objComprobante);
        Task EliminarAsync(int IdtipoComprobante);

        Task<IEnumerable<CTipocomprobante>> ObtenerListadoAsync(int IdtipoComprobante);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CTipocomprobante> Comprobante, string nombreEmpresa);

    }

    public class RepositorioTipoComprobante : IRepositorioTipoComprobante
    {
        private readonly string connectionString;

        public RepositorioTipoComprobante(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CTipocomprobante>> ObtenerListado()
        {
            List<CTipocomprobante> listado = new List<CTipocomprobante>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_tipocomprobante order by IdtipoComprobante";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CTipocomprobante objcomprobante = new CTipocomprobante
                                {
                                    IdtipoComprobante = (int)reader["IdtipoComprobante"],
                                    ClaveTipoComprobante = (string)reader["ClaveTipoComprobante"],
                                    Descripcion = (string)reader["Descripcion"],
                                    ValorMaximo = (string)reader["ValorMaximo"]
                                  

                                };

                                listado.Add(objcomprobante);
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

        public async Task<CTipocomprobante> ObtenerDetalleAsync(int IdtipoComprobante)
        {
            CTipocomprobante ComprobanteDetalle = null!;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_tipocomprobante WHERE IdtipoComprobante = @IdtipoComprobante";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IdtipoComprobante", IdtipoComprobante);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                ComprobanteDetalle = new CTipocomprobante
                                {

                                    IdtipoComprobante = (int)reader["IdtipoComprobante"],
                                    ClaveTipoComprobante = (string)reader["ClaveTipoComprobante"],
                                    Descripcion = (string)reader["Descripcion"],
                                    ValorMaximo = (string)reader["ValorMaximo"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle del comprobante: {ex.Message}");
            }

            return ComprobanteDetalle;
        }

        public async Task CrearAsync(CTipocomprobante objComprobante)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO c_tipocomprobante (ClaveTipoComprobante, Descripcion, ValorMaximo) VALUES ( @ClaveTipoComprobante, @Descripcion, @ValorMaximo)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@ClaveTipoComprobante", objComprobante.ClaveTipoComprobante);
                        insertCommand.Parameters.AddWithValue("@Descripcion", objComprobante.Descripcion);
                        insertCommand.Parameters.AddWithValue("@ValorMaximo", objComprobante.ValorMaximo);
                      
                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear comprobante: {ex.Message}");
            }
        }

        public async Task ModificarAsync(CTipocomprobante objComprobante)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE c_tipocomprobante SET ClaveTipoComprobante = @ClaveTipoComprobante, Descripcion = @Descripcion, ValorMaximo = @ValorMaximo  WHERE IdtipoComprobante = @IdtipoComprobante";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IdtipoComprobante", objComprobante.IdtipoComprobante);
                        updateCommand.Parameters.AddWithValue("@ClaveTipoComprobante", objComprobante.ClaveTipoComprobante);
                        updateCommand.Parameters.AddWithValue("@Descripcion", objComprobante.Descripcion);
                        updateCommand.Parameters.AddWithValue("@ValorMaximo", objComprobante.ValorMaximo);
                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        public async Task EliminarAsync(int IdtipoComprobante)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM c_tipocomprobante WHERE IdtipoComprobante = @IdtipoComprobante";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@IdtipoComprobante", IdtipoComprobante);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el comprobante: {ex.Message}");
            }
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

        public async Task<IEnumerable<CTipocomprobante>> ObtenerListadoAsync(int IdtipoComprobante)
        {
            var listado = new List<CTipocomprobante>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string query = "SELECT * FROM c_tipocomprobante where IdtipoComprobante = @IdtipoComprobante  order by periodo desc";




                    using (var command = new MySqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@IdtipoComprobante", IdtipoComprobante);
                       
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                listado.Add(new CTipocomprobante
                                {

                                    IdtipoComprobante = (int)reader["IdtipoComprobante"],
                                    ClaveTipoComprobante = (string)reader["ClaveTipoComprobante"],
                                    Descripcion = (string)reader["Descripcion"],
                                    ValorMaximo = (string)reader["ValorMaximo"]

                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de cuotas fijas: {ex.Message}");
            }

            return listado;
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CTipocomprobante> Comprobante, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Cajas");

                    // Encabezado
                    worksheet.Cells["A1"].Value = "Listado de Cajas";
                    worksheet.Cells["A2"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Value = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "IdtipoComprobante";
                    worksheet.Cells[5, 2].Value = "ClaveTipoComprobante";
                    worksheet.Cells[5, 3].Value = "Descripcion";
                    worksheet.Cells[5, 4].Value = "ValorMaximo";
                 

                    // Estilo
                    worksheet.Cells["A1:C1"].Style.Font.Bold = true;
                    worksheet.Cells["A5:C5"].Style.Font.Bold = true;

                    // Datos
                    int row = 6;
                    foreach (var comprobantes in Comprobante)
                    {
                        worksheet.Cells[row, 1].Value = comprobantes.IdtipoComprobante;
                        worksheet.Cells[row, 2].Value = comprobantes.ClaveTipoComprobante;
                        worksheet.Cells[row, 3].Value = comprobantes.Descripcion;
                        worksheet.Cells[row, 4].Value = comprobantes.ValorMaximo;
                      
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
                throw new Exception("Error al generar el catálogo de cajas en Excel", ex);
            }
        }
    }
}
