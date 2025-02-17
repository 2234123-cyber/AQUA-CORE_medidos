using AQUA_CORE.Models;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using AQUA_CORE.Models.caja;
using OfficeOpenXml;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioCBanco
    {
        Task CrearAsync(CBanco objBanco);
        Task<IEnumerable<CBanco>> ObtenerListado();
        Task<CBanco> ObtenerDetalleAsync(int Idbanco);
        Task ModificarAsync(CBanco objBanco);
        Task EliminarAsync(int Idbanco);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CBanco> banco, string nombreEmpresa);
    }

    public class RepositorioCBanco : IRepositorioCBanco
    {
        private readonly string connectionString;

        public RepositorioCBanco(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CBanco>> ObtenerListado()
        {
            List<CBanco> listado = new List<CBanco>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_banco order by Idbanco";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CBanco objBanco = new CBanco
                                {
                                    Idbanco = (int)reader["Idbanco"],
                                    ClaveBanco = (string)reader["ClaveBanco"],
                                    Nombre = (string)reader["Nombre"],
                                    RazonSocial = (string)reader["RazonSocial"],
                                    Rfc = (string)reader["Rfc"]

                                };

                                listado.Add(objBanco);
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

        public async Task<CBanco> ObtenerDetalleAsync(int Idbanco)
        {
            CBanco BancoDetalle= null!;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_banco WHERE Idbanco = @Idbanco";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Idbanco", Idbanco);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                BancoDetalle = new CBanco
                                {
                                    Idbanco = (int)reader["Idbanco"],
                                    ClaveBanco = (string)reader["ClaveBanco"],
                                    Nombre = (string)reader["Nombre"],
                                    RazonSocial = (string)reader["RazonSocial"],
                                    Rfc = (string)reader["Rfc"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle del descuento: {ex.Message}");
            }

            return BancoDetalle;
        }

        public async Task CrearAsync(CBanco objBanco)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO c_banco (ClaveBanco, Nombre, RazonSocial,Rfc) VALUES ( @ClaveBanco, @Nombre, @RazonSocial,@Rfc)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@ClaveBanco", objBanco.ClaveBanco);
                        insertCommand.Parameters.AddWithValue("@Nombre", objBanco.Nombre);
                        insertCommand.Parameters.AddWithValue("@RazonSocial", objBanco.RazonSocial);
                        insertCommand.Parameters.AddWithValue("@Rfc", objBanco.Rfc);
                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear Banco: {ex.Message}");
            }
        }

        public async Task ModificarAsync(CBanco objBanco)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE c_banco SET ClaveBanco = @ClaveBanco, Nombre = @Nombre, RazonSocial = @RazonSocial , Rfc=@Rfc WHERE Idbanco = @Idbanco";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Idbanco", objBanco.Idbanco);
                        updateCommand.Parameters.AddWithValue("@ClaveBanco", objBanco.ClaveBanco);
                        updateCommand.Parameters.AddWithValue("@Nombre", objBanco.Nombre);
                        updateCommand.Parameters.AddWithValue("@RazonSocial", objBanco.RazonSocial);
                        updateCommand.Parameters.AddWithValue("@Rfc", objBanco.Rfc);
                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        public async Task EliminarAsync(int Idbanco)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM c_banco WHERE Idbanco = @Idbanco";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Idbanco", Idbanco);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el banco: {ex.Message}");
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
        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CBanco> banco, string nombreEmpresa)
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
                    worksheet.Cells[5, 1].Value = "Idbanco";
                    worksheet.Cells[5, 2].Value = "ClaveBanco";
                    worksheet.Cells[5, 3].Value = "Nombre";
                    worksheet.Cells[5, 4].Value = "Razon Social";
                    worksheet.Cells[5, 4].Value = "Rfc";

                    // Estilo
                    worksheet.Cells["A1:C1"].Style.Font.Bold = true;
                    worksheet.Cells["A5:C5"].Style.Font.Bold = true;

                    // Datos
                    int row = 6;
                    foreach (var bancos in banco)
                    {
                        worksheet.Cells[row, 1].Value = bancos.Idbanco;
                        worksheet.Cells[row, 2].Value = bancos.ClaveBanco;
                        worksheet.Cells[row, 3].Value = bancos.Nombre;
                        worksheet.Cells[row, 4].Value = bancos.RazonSocial;
                        worksheet.Cells[row, 5].Value = bancos.Rfc;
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
