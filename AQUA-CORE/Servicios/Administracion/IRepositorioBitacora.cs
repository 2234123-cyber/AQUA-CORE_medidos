
using AQUA_CORE.Models;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.IO;
using AQUA_CORE.Models.Administracion;
using AQUA_CORE.Models.Solicitud;


namespace AQUA_CORE.Administracion
{
    public interface IRepositorioBitacora
    {
        Task CrearAsync(bitacora objbitacora);
        Task<IEnumerable<bitacora>> ObtenerListado();
        Task<IEnumerable<SelectListItem>> ObtenerComboAsync(int id);
        Task ModificarAsync(bitacora objbitacora);
        Task<bitacora> ObtenerDetalleAsync(int idBitacora);
        Task EliminarAsync(int id);
        Task<List<bitacora>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<bitacora> Bitacora, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
    }

    public class RepositorioBitacora : IRepositorioBitacora
    {
        private readonly string connectionString;

        public RepositorioBitacora(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<bitacora>> ObtenerListado()
        {
            List<bitacora> listado = new List<bitacora>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM bitacora";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                bitacora objbitacora = new bitacora
                                {
                                    idBitacora = (int)reader["idBitacora"],
                                    cuenta = (int)reader["cuenta"],
                                    Evento = (string)reader["Evento"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    Hora = (string)reader["Hora"],
                                    usuario = (string)reader["usuario"],
                                    Motivo = (string)reader["Motivo"],
                                    Concepto = (string)reader["Concepto"]

                                };

                                listado.Add(objbitacora);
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

                    string selectQuery = "SELECT * FROM bitacora";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem();
                                option.Value = reader["idBitacora"].ToString();
                                option.Text = reader["cuenta"].ToString();
                                option.Value = reader["Evento"].ToString();
                                option.Value = reader["Fecha"].ToString();
                                option.Text = reader["Hora"].ToString();
                                option.Value = reader["usuario"].ToString();
                                option.Text = reader["Motivo"].ToString();
                                option.Selected = (reader["Concepto"].ToString() == id.ToString());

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

        public async Task CrearAsync(bitacora objbitacora)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO bitacora (cuenta, Evento,Fecha,Hora,usuario,Motivo,Concepto) VALUES (@cuenta, @Evento,@Fecha, @Hora,@usuario, @Motivo,@Concepto)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@cuenta", objbitacora.cuenta);
                        insertCommand.Parameters.AddWithValue("@Evento", objbitacora.Evento);
                        insertCommand.Parameters.AddWithValue("@Fecha", objbitacora.Fecha);
                        insertCommand.Parameters.AddWithValue("@Hora", objbitacora.Hora);
                        insertCommand.Parameters.AddWithValue("@usuario", objbitacora.usuario);
                        insertCommand.Parameters.AddWithValue("@Motivo", objbitacora.Motivo);
                        insertCommand.Parameters.AddWithValue("@Concepto", objbitacora.Concepto);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error al crear bitacora: {ex.Message}");
            }
        }


        public async Task ModificarAsync(bitacora objbitacora)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = "UPDATE bitacora SET cuenta = @cuenta, Evento = @Evento, Fecha = @Fecha, Hora = @Hora, usuario = @usuario, Motivo = @Motivo,Concepto = @Concepto,  WHERE idBitacora = @idBitacora";

                using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@cuenta", objbitacora.cuenta);
                    updateCommand.Parameters.AddWithValue("@Evento", objbitacora.Evento);
                    updateCommand.Parameters.AddWithValue("@Fecha", objbitacora.Fecha);
                    updateCommand.Parameters.AddWithValue("@Hora", objbitacora.Hora);
                    updateCommand.Parameters.AddWithValue("@usuario", objbitacora.usuario);
                    updateCommand.Parameters.AddWithValue("@Motivo", objbitacora.Motivo);
                    updateCommand.Parameters.AddWithValue("@Concepto", objbitacora.Concepto);

                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<bitacora> ObtenerDetalleAsync(int idBitacora)
        {
            bitacora bitacoraDireccion = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM bitacora WHERE idBitacora = @idBitacora";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@idBitacora", idBitacora);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                bitacoraDireccion = new bitacora
                                {
                                    idBitacora = (int)reader["idBitacora"],
                                    cuenta = (int)reader["cuenta"],
                                    Evento = (string)reader["Evento"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    Hora = (string)reader["Hora"],
                                    usuario = (string)reader["usuario"],
                                    Motivo = (string)reader["Motivo"],
                                    Concepto = (string)reader["Concepto"]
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

            return bitacoraDireccion;
        }

        public async Task EliminarAsync(int idBitacora)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM bitacora WHERE idBitacora = @idBitacora";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@idBitacora", idBitacora);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar la bitacora: {ex.Message}");
            }
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<bitacora> Bitacora, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo bitacora");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Encabezado
                    worksheet.Cells["A1"].Value = "Listado de bitacoras";
                    worksheet.Cells["A2"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Value = DateTime.UtcNow.ToString("dd-MM-yyyy");


                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "idBitacora";
                    worksheet.Cells[5, 2].Value = " cuenta";
                    worksheet.Cells[5, 3].Value = "Evento";
                    worksheet.Cells[5, 4].Value = "Fecha";
                    worksheet.Cells[5, 5].Value = " Hora";
                    worksheet.Cells[5, 6].Value = "usuario";
                    worksheet.Cells[5, 7].Value = "Motivo";
                    worksheet.Cells[5, 8].Value = "Concepto";

                    // Estilo
                    worksheet.Cells["A1:C1"].Style.Font.Bold = true;
                    worksheet.Cells["A5:C5"].Style.Font.Bold = true;

                    // Datos
                    int row = 6;
                    foreach (var Bitacoras in Bitacora)
                    {
                        worksheet.Cells[row, 1].Value = Bitacoras.idBitacora;
                        worksheet.Cells[row, 2].Value = Bitacoras.cuenta;
                        worksheet.Cells[row, 3].Value = Bitacoras.Evento;
                        worksheet.Cells[row, 4].Value = Bitacoras.Fecha;
                        worksheet.Cells[row, 5].Value = Bitacoras.Hora;
                        worksheet.Cells[row, 6].Value = Bitacoras.usuario;
                        worksheet.Cells[row, 7].Value = Bitacoras.Motivo;
                        worksheet.Cells[row, 8].Value = Bitacoras.Concepto;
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

        public async Task<List<bitacora>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal)
        {

            List<bitacora> listado = new List<bitacora>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM bitacora where fecha>=@fechainicio and fecha<=@fechafinal  order by fecha, idBitacora ";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@fechainicio", fechainicio);
                        selectCommand.Parameters.AddWithValue("@fechafinal", fechafinal);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                bitacora bitacora = new bitacora
                                {
                                    idBitacora = (int)reader["idBitacora"],
                                    cuenta = (int)reader["cuenta"],
                                    Evento = (string)reader["Evento"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    Hora = (string)reader["Hora"],
                                    usuario = (string)reader["usuario"],
                                    Motivo = (string)reader["Motivo"],
                                    Concepto = (string)reader["Concepto"]



                                };

                                listado.Add(bitacora);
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