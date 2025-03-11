using AQUA_CORE.Models.Clientes;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using System;
using AQUA_CORE.Models.Compras;

namespace AQUA_CORE.Servicios
{
     public interface IRepositorioCliente
    {
        Task CrearAsync(Cliente cliente);
        Task<IEnumerable<Cliente>> ObtenerListado();
        Task<IEnumerable<vclientes>> ObtenerListadov();
        Task<Cliente> ObtenerDetalleAsync(int idCliente);
        Task ModificarAsync(Cliente cliente);
        Task EliminarAsync(int idCliente);
        Task<IEnumerable<SelectListItem>> ObtenerComboClientesAsync(int idCliente);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Cliente> clientes, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
        Task<bool> Suspender(int IDProveedor);

        Task<bool> Activar(int IDProveedor);
    }

    public class RepositorioCliente : IRepositorioCliente
    {
        private readonly string connectionString;

        public RepositorioCliente(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Cliente>> ObtenerListado()
        {
            List<Cliente> listado = new List<Cliente>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM clientes";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Cliente cliente = new Cliente
                                {
                                    IDCliente = (int)reader["IDCliente"],
                                    IDRegimenFiscal = (int)reader["IDRegimenFiscal"],
                                    Empresa = (string)reader["Empresa"],
                                    Calle = reader["Calle"] as string,
                                    NoExt = reader["NoExt"] as string,
                                    NoInt = reader["NoInt"] as string,
                                    Colonia = reader["Colonia"] as string,
                                    Municipio = reader["Municipio"] as string,
                                    CP = reader["CP"] as string,
                                    IDEstado = (int)reader["IDEstado"],
                                    IDPais = (int)reader["IDPais"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    Status = (string)reader["Status"],
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    Telefonouno = reader["Telefonouno"] as string,
                                    Telefonodos = reader["Telefonodos"] as string,
                                    RFC = (string)reader["RFC"],
                                    IDTipoIVA = (int)reader["IDTipoIVA"],
                                    cuentaContable = reader["cuentaContable"] as string,
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"]
                                };

                                listado.Add(cliente);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de clientes: {ex.Message}");
            }

            return listado;
        }

        async Task<IEnumerable<vclientes>> IRepositorioCliente.ObtenerListadov()
        {
            List<vclientes> listado = new List<vclientes>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vclientes ORDER BY Empresa"; // Cambiado a vclientes

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vclientes cliente = new vclientes
                                {
                                    IDCliente = (int)reader["IDCliente"], // Cambiado a IDCliente
                                    IDRegimenFiscal = (int)reader["IDRegimenFiscal"],
                                    UsoCFDI = (string)reader["UsoCFDI"],
                                    RegimenFiscal = (string)reader["RegimenFiscal"],
                                    Empresa = (string)reader["Empresa"],
                                    Calle = (string)reader["Calle"],
                                    NoExt = (string)reader["NoExt"],
                                    NoInt = reader["NoInt"] as string,
                                    Colonia = (string)reader["Colonia"],
                                    Municipio = (string)reader["Municipio"],
                                    CP = (string)reader["CP"],
                                    IDEstado = (int)reader["IDEstado"],
                                    Estado = (string)reader["Estado"],
                                    IDPais = (int)reader["IDPais"],
                                    Pais = (string)reader["Pais"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    Moneda = (string)reader["Moneda"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    ClaveFormaPago = (string)reader["ClaveFormaPago"],
                                    FormaPago = (string)reader["FormaPago"],
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    ClaveMetodoPago = (string)reader["ClaveMetodoPago"],
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    Status = reader["Status"] as string,
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    ClaveCondicionesPago = (string)reader["ClaveCondicionesPago"],
                                    Condiciones = (string)reader["Condiciones"],
                                    Telefonouno = (string)reader["Telefonouno"],
                                    Telefonodos = (string)reader["Telefonodos"],
                                    RFC = (string)reader["RFC"],
                                    IDTipoIVA = (int)reader["IDTipoIVA"],
                                    cuentaContable = (string)reader["CuentaContable"]
                                };

                                listado.Add(cliente);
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


        public async Task<Cliente> ObtenerDetalleAsync(int idCliente)
        {
            Cliente clienteDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM clientes WHERE IDCliente = @IDCliente";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDCliente", idCliente);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                clienteDetalle = new Cliente
                                {
                                    IDCliente = (int)reader["IDCliente"],
                                    IDRegimenFiscal = (int)reader["IDRegimenFiscal"],
                                    Empresa = (string)reader["Empresa"],
                                    Calle = reader["Calle"] as string,
                                    NoExt = reader["NoExt"] as string,
                                    NoInt = reader["NoInt"] as string,
                                    Colonia = reader["Colonia"] as string,
                                    Municipio = reader["Municipio"] as string,
                                    CP = reader["CP"] as string,
                                    IDEstado = (int)reader["IDEstado"],
                                    IDPais = (int)reader["IDPais"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    Status = (string)reader["Status"],
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    Telefonouno = reader["Telefonouno"] as string,
                                    Telefonodos = reader["Telefonodos"] as string,
                                    RFC = (string)reader["RFC"],
                                    IDTipoIVA = (int)reader["IDTipoIVA"],
                                    cuentaContable = reader["cuentaContable"] as string,
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle del cliente: {ex.Message}");
            }

            return clienteDetalle;
        }

        public async Task CrearAsync(Cliente cliente)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = @"INSERT INTO clientes (IDRegimenFiscal, Empresa, Calle, NoExt, NoInt, Colonia, Municipio, CP, IDEstado, IDPais, IDMoneda, IDFormaPago, IDMetodoPago, Status, IDCondicionesPago, Telefonouno, Telefonodos, RFC, IDTipoIVA, cuentaContable, IDUsoCFDI) 
                                           VALUES (@IDRegimenFiscal, @Empresa, @Calle, @NoExt, @NoInt, @Colonia, @Municipio, @CP, @IDEstado, @IDPais, @IDMoneda, @IDFormaPago, @IDMetodoPago, @Status, @IDCondicionesPago, @Telefonouno, @Telefonodos, @RFC, @IDTipoIVA, @cuentaContable, @IDUsoCFDI)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@IDRegimenFiscal", cliente.IDRegimenFiscal);
                        insertCommand.Parameters.AddWithValue("@Empresa", cliente.Empresa);
                        insertCommand.Parameters.AddWithValue("@Calle", cliente.Calle);
                        insertCommand.Parameters.AddWithValue("@NoExt", cliente.NoExt);
                        insertCommand.Parameters.AddWithValue("@NoInt", cliente.NoInt);
                        insertCommand.Parameters.AddWithValue("@Colonia", cliente.Colonia);
                        insertCommand.Parameters.AddWithValue("@Municipio", cliente.Municipio);
                        insertCommand.Parameters.AddWithValue("@CP", cliente.CP);
                        insertCommand.Parameters.AddWithValue("@IDEstado", cliente.IDEstado);
                        insertCommand.Parameters.AddWithValue("@IDPais", cliente.IDPais);
                        insertCommand.Parameters.AddWithValue("@IDMoneda", cliente.IDMoneda);
                        insertCommand.Parameters.AddWithValue("@IDFormaPago", cliente.IDFormaPago);
                        insertCommand.Parameters.AddWithValue("@IDMetodoPago", cliente.IDMetodoPago);
                        insertCommand.Parameters.AddWithValue("@Status", cliente.Status);
                        insertCommand.Parameters.AddWithValue("@IDCondicionesPago", cliente.IDCondicionesPago);
                        insertCommand.Parameters.AddWithValue("@Telefonouno", cliente.Telefonouno);
                        insertCommand.Parameters.AddWithValue("@Telefonodos", cliente.Telefonodos);
                        insertCommand.Parameters.AddWithValue("@RFC", cliente.RFC);
                        insertCommand.Parameters.AddWithValue("@IDTipoIVA", cliente.IDTipoIVA);
                        insertCommand.Parameters.AddWithValue("@cuentaContable", cliente.cuentaContable);
                        insertCommand.Parameters.AddWithValue("@IDUsoCFDI", cliente.IDUsoCFDI);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear cliente: {ex.Message}");
            }
        }
        ///

        public async Task ModificarAsync(Cliente cliente)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE clientes SET IDRegimenFiscal = @IDRegimenFiscal, Empresa = @Empresa, Calle = @Calle, NoExt = @NoExt, NoInt = @NoInt, Colonia = @Colonia, Municipio = @Municipio, CP = @CP, IDEstado = @IDEstado, IDPais = @IDPais, IDMoneda = @IDMoneda, IDFormaPago = @IDFormaPago, IDMetodoPago = @IDMetodoPago, Status = @Status, IDCondicionesPago = @IDCondicionesPago, Telefonouno = @Telefonouno, Telefonodos = @Telefonodos, RFC = @RFC, IDTipoIVA = @IDTipoIVA, cuentaContable = @cuentaContable, IDUsoCFDI = @IDUsoCFDI 
                                       WHERE IDCliente = @IDCliente";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDCliente", cliente.IDCliente);
                        updateCommand.Parameters.AddWithValue("@IDRegimenFiscal", cliente.IDRegimenFiscal);
                        updateCommand.Parameters.AddWithValue("@Empresa", cliente.Empresa);
                        updateCommand.Parameters.AddWithValue("@Calle", cliente.Calle);
                        updateCommand.Parameters.AddWithValue("@NoExt", cliente.NoExt);
                        updateCommand.Parameters.AddWithValue("@NoInt", cliente.NoInt);
                        updateCommand.Parameters.AddWithValue("@Colonia", cliente.Colonia);
                        updateCommand.Parameters.AddWithValue("@Municipio", cliente.Municipio);
                        updateCommand.Parameters.AddWithValue("@CP", cliente.CP);
                        updateCommand.Parameters.AddWithValue("@IDEstado", cliente.IDEstado);
                        updateCommand.Parameters.AddWithValue("@IDPais", cliente.IDPais);
                        updateCommand.Parameters.AddWithValue("@IDMoneda", cliente.IDMoneda);
                        updateCommand.Parameters.AddWithValue("@IDFormaPago", cliente.IDFormaPago);
                        updateCommand.Parameters.AddWithValue("@IDMetodoPago", cliente.IDMetodoPago);
                        updateCommand.Parameters.AddWithValue("@Status", cliente.Status);
                        updateCommand.Parameters.AddWithValue("@IDCondicionesPago", cliente.IDCondicionesPago);
                        updateCommand.Parameters.AddWithValue("@Telefonouno", cliente.Telefonouno);
                        updateCommand.Parameters.AddWithValue("@Telefonodos", cliente.Telefonodos);
                        updateCommand.Parameters.AddWithValue("@RFC", cliente.RFC);
                        updateCommand.Parameters.AddWithValue("@IDTipoIVA", cliente.IDTipoIVA);
                        updateCommand.Parameters.AddWithValue("@cuentaContable", cliente.cuentaContable);
                        updateCommand.Parameters.AddWithValue("@IDUsoCFDI", cliente.IDUsoCFDI);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar cliente: {ex.Message}");
            }
        }

        public async Task EliminarAsync(int idCliente)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM clientes WHERE IDCliente = @IDCliente";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@IDCliente", idCliente);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar cliente: {ex.Message}");
            }
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerComboClientesAsync(int idCliente)
        {
            List<SelectListItem> listado = new List<SelectListItem>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT IDCliente, Empresa FROM clientes";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem
                                {
                                    Value = reader["IDCliente"].ToString(),
                                    Text = reader["Empresa"].ToString(),
                                    Selected = (int)reader["IDCliente"] == idCliente
                                };

                                listado.Add(option);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener combo de clientes: {ex.Message}");
            }

            return listado;
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Cliente> clientes, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Clientes");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:G1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Clientes";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:G2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:G3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "ID";
                    worksheet.Cells[5, 2].Value = "Empresa";
                    worksheet.Cells[5, 3].Value = "RFC";
                    worksheet.Cells[5, 4].Value = "Calle";
                    worksheet.Cells[5, 5].Value = "Colonia";
                    worksheet.Cells[5, 6].Value = "Municipio";
                    worksheet.Cells[5, 7].Value = "CP";

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:G5"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }

                    // Rellenar la hoja de trabajo con los datos de los clientes
                    int row = 6;
                    foreach (var cliente in clientes)
                    {
                        worksheet.Cells[row, 1].Value = cliente.IDCliente;
                        worksheet.Cells[row, 2].Value = cliente.Empresa;
                        worksheet.Cells[row, 3].Value = cliente.RFC;
                        worksheet.Cells[row, 4].Value = cliente.Calle;
                        worksheet.Cells[row, 5].Value = cliente.Colonia;
                        worksheet.Cells[row, 6].Value = cliente.Municipio;
                        worksheet.Cells[row, 7].Value = cliente.CP;

                        row++;
                    }

                    // Ajustar el tamaño de las columnas
                    worksheet.Cells.AutoFitColumns();

                    // Guardar el paquete Excel en un flujo de memoria
                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    return stream;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar el catálogo de clientes en Excel", ex);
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

                    string selectQuery = "SELECT Nombre_Empresa FROM empresa";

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

        public async Task<bool> Suspender(int IDCliente)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE clientes SET Status = 'Suspendido' WHERE IDCliente = @IDCliente";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDCliente", IDCliente);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }

                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }

        public async Task<bool> Activar(int IDCliente)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE clientes SET Status = 'Activo' WHERE IDCliente = @IDCliente";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDCliente", IDCliente);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }
    }
}
