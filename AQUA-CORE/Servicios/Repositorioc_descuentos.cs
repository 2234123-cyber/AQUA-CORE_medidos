using AQUA_CORE.Models;
using AQUA_CORE.Models.caja;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace AQUA_CORE.Servicios
{

    public interface IRepositorioc_descuentos
    {
        Task CrearAsync(c_descuentos objDescuento);
        Task<IEnumerable<c_descuentos>> ObtenerListado();
       
        Task ModificarAsync(c_descuentos objDescuento);
        Task<c_descuentos> ObtenerDetalleAsync(int idDescuento);
        Task EliminarAsync(int idDescuento);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<c_descuentos> descuentos,string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
        

    }

    public class Repositorioc_descuentos : IRepositorioc_descuentos
    {
        private readonly string connectionString;

        public Repositorioc_descuentos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<c_descuentos>> ObtenerListado()
        {
            List<c_descuentos> listado = new List<c_descuentos>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_descuentos";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                c_descuentos objDescuento = new c_descuentos
                                {
                                    idDescuento = (int)reader["idDescuento"],
                                    xDescrip = reader["xDescrip"] as string,
                                    nHastaCon = (int)reader["nHastaCon"],
                                    nPctDsct = (decimal)reader["nPctDsct"],
                                    nHastaCon2 = (int)reader["nHastaCon2"],
                                    nPctDstMax = (decimal)reader["nPctDstMax"],
                                    Aplicaencaja = (bool)reader["Aplicaencaja"]
                                };

                                listado.Add(objDescuento);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de descuentos: {ex.Message}");
            }

            return listado;
        }

        public async Task<c_descuentos> ObtenerDetalleAsync(int idDescuento)
        {
            c_descuentos descuentoDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_descuentos WHERE idDescuento = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", idDescuento);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                descuentoDetalle = new c_descuentos
                                {
                                    idDescuento = (int)reader["idDescuento"],
                                    xDescrip = reader["xDescrip"] as string,
                                    nHastaCon = (int)reader["nHastaCon"],
                                    nPctDsct = (decimal)reader["nPctDsct"],
                                    nHastaCon2 = (int)reader["nHastaCon2"],
                                    nPctDstMax = (decimal)reader["nPctDstMax"],
                                    Aplicaencaja = (bool)reader["Aplicaencaja"]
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

            return descuentoDetalle;
        }

        public async Task CrearAsync(c_descuentos objDescuento)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO c_descuentos (xDescrip, nHastaCon, nPctDsct, nHastaCon2, nPctDstMax, Aplicaencaja) VALUES (@Descrip, @HastaCon, @PctDsct, @HastaCon2, @PctDstMax, @AplicaEncaja)";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@Descrip", objDescuento.xDescrip);
                    insertCommand.Parameters.AddWithValue("@HastaCon", objDescuento.nHastaCon);
                    insertCommand.Parameters.AddWithValue("@PctDsct", objDescuento.nPctDsct);
                    insertCommand.Parameters.AddWithValue("@HastaCon2", objDescuento.nHastaCon2);
                    insertCommand.Parameters.AddWithValue("@PctDstMax", objDescuento.nPctDstMax);
                    insertCommand.Parameters.AddWithValue("@AplicaEncaja", objDescuento.Aplicaencaja);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarAsync(c_descuentos objDescuento)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = "UPDATE c_descuentos SET xDescrip = @Descrip, nHastaCon = @HastaCon, nPctDsct = @PctDsct, nHastaCon2 = @HastaCon2, nPctDstMax = @PctDstMax, Aplicaencaja = @AplicaEncaja WHERE idDescuento = @ID";

                using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@ID", objDescuento.idDescuento);
                    updateCommand.Parameters.AddWithValue("@Descrip", objDescuento.xDescrip);
                    updateCommand.Parameters.AddWithValue("@HastaCon", objDescuento.nHastaCon);
                    updateCommand.Parameters.AddWithValue("@PctDsct", objDescuento.nPctDsct);
                    updateCommand.Parameters.AddWithValue("@HastaCon2", objDescuento.nHastaCon2);
                    updateCommand.Parameters.AddWithValue("@PctDstMax", objDescuento.nPctDstMax);
                    updateCommand.Parameters.AddWithValue("@AplicaEncaja", objDescuento.Aplicaencaja);

                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task EliminarAsync(int idDescuento)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM c_descuentos WHERE idDescuento = @ID";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ID", idDescuento);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el descuento: {ex.Message}");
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
        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<c_descuentos> descuentos, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo descuentos");

                    // Encabezado
                    worksheet.Cells["A1"].Value = "Listado de descuentos";
                    worksheet.Cells["A2"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Value = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "ID";
                    worksheet.Cells[5, 2].Value = "xDescrip";
                    worksheet.Cells[5, 3].Value = "nHastaCon";
                    worksheet.Cells[5, 4].Value = "nPctDsct";
                    worksheet.Cells[5, 5].Value = "nHastaCon2";
                    worksheet.Cells[5, 6].Value = "nPctDstMax";
                    worksheet.Cells[5, 7].Value = "Aplicaencaja";

                    // Estilo
                    worksheet.Cells["A1:C1"].Style.Font.Bold = true;
                    worksheet.Cells["A5:C5"].Style.Font.Bold = true;

                    // Datos
                    int row = 6;
                    foreach (var descuento in descuentos)
                    {
                        worksheet.Cells[row, 1].Value = descuento.idDescuento;
                        worksheet.Cells[row, 2].Value = descuento.xDescrip;
                        worksheet.Cells[row, 3].Value = descuento.nHastaCon;
                        worksheet.Cells[row, 1].Value = descuento.nPctDsct;
                        worksheet.Cells[row, 2].Value = descuento.nHastaCon2;
                        worksheet.Cells[row, 3].Value = descuento.nPctDstMax;
                        worksheet.Cells[row, 3].Value = descuento.Aplicaencaja;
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
                throw new Exception("Error al generar el catálogo de descuentos en Excel", ex);
            }
        }
    }
}
