using AQUA_CORE.Models.rh;
using AQUA_CORE.ViewsModels.RH;
using MySql.Data.MySqlClient;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioVacacionesemp
    {
        Task<IEnumerable<Vacacionesemp>> ObtenerListadoVacacionesEmp();
        Task CrearAsync(Vacacionesemp vacaciones);
        Task<IEnumerable<Vacacionesemp>> ObtenerListadoVacacionesEmp(string? nombreEmpleado = null, string? tipo = null, int? mes = null, int? anio = null);
        Task<Vacacionesemp> ObtenerDetalleAsync(int id_permiso);
        Task<IEnumerable<Vacacionesemp>> ObtenerListadoVacacionesCal(int? mes = null, int? anio = null);
        Task<MemoryStream> GenerarCatalogoVacacionesExcelAsync(IEnumerable<Vacacionesemp> vacaciones, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
    }
    public class RepositorioVacacionesemp : IRepositorioVacacionesemp
    {
        private readonly string connectionString;
        public RepositorioVacacionesemp(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Vacacionesemp>> ObtenerListadoVacacionesEmp()
        {
            List<Vacacionesemp> lista = new List<Vacacionesemp>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT * FROM Vacacionesemp"; // Usamos directamente la vista

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new Vacacionesemp
                            {
                                id_permiso = reader.GetInt32("id_permiso"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                num_empleado = reader.IsDBNull("num_empleado") ? "" : reader.GetString("num_empleado"),
                                nombre_completo = reader.IsDBNull("nombre_completo") ? "" : reader.GetString("nombre_completo"),
                                tipo = reader.IsDBNull("tipo") ? "" : reader.GetString("tipo"),
                                fecha_solicitada = reader.IsDBNull("fecha_solicitada") ? DateTime.MinValue : reader.GetDateTime("fecha_solicitada"),
                                fecha_inicio = reader.IsDBNull("fecha_inicio") ? DateTime.MinValue : reader.GetDateTime("fecha_inicio"),
                                fecha_fin = reader.IsDBNull("fecha_fin") ? DateTime.MinValue : reader.GetDateTime("fecha_fin"),
                                estado = reader.IsDBNull("estado") ? "" : reader.GetString("estado"),
                                goce_sueldo = !reader.IsDBNull("goce_sueldo") && reader.GetBoolean("goce_sueldo"),
                                autorizo = reader.IsDBNull("autorizo") ? "" : reader.GetString("autorizo"),
                                fecha_autorizacion = reader.IsDBNull("fecha_autorizacion") ? DateTime.MinValue : reader.GetDateTime("fecha_autorizacion")
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public async Task CrearAsync(Vacacionesemp vacaciones)
        {
            // Este método no se implementa porque no se insertan registros directamente en vistas.
            throw new NotImplementedException("No se puede insertar en una vista.");
        }

        public async Task<IEnumerable<Vacacionesemp>> ObtenerListadoVacacionesEmp(string? nombreEmpleado = null, string? tipo = null, int? mes = null, int? anio = null)
        {
            List<Vacacionesemp> lista = new List<Vacacionesemp>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT * FROM Vacacionesemp WHERE 1=1";

                if (!string.IsNullOrEmpty(nombreEmpleado))
                    query += " AND nombre_completo LIKE @nombreEmpleado";

                if (!string.IsNullOrEmpty(tipo))
                    query += " AND tipo = @tipo";

                if (mes.HasValue)
                    query += " AND MONTH(fecha_inicio) = @mes";

                if (anio.HasValue)
                    query += " AND YEAR(fecha_inicio) = @anio";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(nombreEmpleado))
                        command.Parameters.AddWithValue("@nombreEmpleado", $"%{nombreEmpleado}%");

                    if (!string.IsNullOrEmpty(tipo))
                        command.Parameters.AddWithValue("@tipo", tipo);

                    if (mes.HasValue)
                        command.Parameters.AddWithValue("@mes", mes.Value);

                    if (anio.HasValue)
                        command.Parameters.AddWithValue("@anio", anio.Value);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new Vacacionesemp
                            {
                                id_permiso = reader.GetInt32("id_permiso"),
                                id_empleado = reader.GetInt32("id_empleado"),
                                num_empleado = reader.IsDBNull("num_empleado") ? "" : reader.GetString("num_empleado"),
                                nombre_completo = reader.IsDBNull("nombre_completo") ? "" : reader.GetString("nombre_completo"),
                                tipo = reader.IsDBNull("tipo") ? "" : reader.GetString("tipo"),
                                fecha_solicitada = reader.IsDBNull("fecha_solicitada") ? DateTime.MinValue : reader.GetDateTime("fecha_solicitada"),
                                fecha_inicio = reader.IsDBNull("fecha_inicio") ? DateTime.MinValue : reader.GetDateTime("fecha_inicio"),
                                fecha_fin = reader.IsDBNull("fecha_fin") ? DateTime.MinValue : reader.GetDateTime("fecha_fin"),
                                estado = reader.IsDBNull("estado") ? "" : reader.GetString("estado"),
                                goce_sueldo = !reader.IsDBNull("goce_sueldo") && reader.GetBoolean("goce_sueldo"),
                                autorizo = reader.IsDBNull("autorizo") ? "" : reader.GetString("autorizo"),
                                fecha_autorizacion = reader.IsDBNull("fecha_autorizacion") ? DateTime.MinValue : reader.GetDateTime("fecha_autorizacion")
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public async Task<IEnumerable<Vacacionesemp>> ObtenerListadoVacacionesCal(int? mes = null, int? anio = null)
        {
            List<Vacacionesemp> lista = new List<Vacacionesemp>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT * FROM Vacacionesemp WHERE estado <> 'Denegado'";

                if (mes.HasValue && anio.HasValue)
                {
                    query += " AND fecha_inicio <= @finMes AND fecha_fin >= @inicioMes";

                    DateTime inicioMes = new DateTime(anio.Value, mes.Value, 1);
                    DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@inicioMes", inicioMes);
                        command.Parameters.AddWithValue("@finMes", finMes);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                lista.Add(new Vacacionesemp
                                {
                                    num_empleado = reader.IsDBNull("num_empleado") ? "" : reader.GetString("num_empleado"),
                                    nombre_completo = reader.IsDBNull("nombre_completo") ? "" : reader.GetString("nombre_completo"),
                                    fecha_inicio = reader.IsDBNull("fecha_inicio") ? DateTime.MinValue : reader.GetDateTime("fecha_inicio"),
                                    fecha_fin = reader.IsDBNull("fecha_fin") ? DateTime.MinValue : reader.GetDateTime("fecha_fin"),
                                    tipo = reader.IsDBNull("tipo") ? "" : reader.GetString("tipo"),
                                    estado = reader.IsDBNull("estado") ? "" : reader.GetString("estado")
                                });
                            }
                        }
                    }
                }
            }

            return lista;
        }


        public async Task<Vacacionesemp> ObtenerDetalleAsync(int id_permiso)
        {
            Vacacionesemp permiso = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM Vacacionesemp WHERE id_permiso = @id_permiso";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id_permiso", id_permiso);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                permiso = new Vacacionesemp
                                {
                                    id_permiso = reader.GetInt32("id_permiso"),
                                    id_empleado = reader.GetInt32("id_empleado"),
                                    num_empleado = reader.IsDBNull("num_empleado") ? "" : reader.GetString("num_empleado"),
                                    nombre_completo = reader.IsDBNull("nombre_completo") ? "" : reader.GetString("nombre_completo"),
                                    tipo = reader.IsDBNull("tipo") ? "" : reader.GetString("tipo"),
                                    fecha_solicitada = reader.IsDBNull("fecha_solicitada") ? DateTime.MinValue : reader.GetDateTime("fecha_solicitada"),
                                    fecha_inicio = reader.IsDBNull("fecha_inicio") ? DateTime.MinValue : reader.GetDateTime("fecha_inicio"),
                                    fecha_fin = reader.IsDBNull("fecha_fin") ? DateTime.MinValue : reader.GetDateTime("fecha_fin"),
                                    estado = reader.IsDBNull("estado") ? "" : reader.GetString("estado"),
                                    goce_sueldo = !reader.IsDBNull("goce_sueldo") && reader.GetBoolean("goce_sueldo"),
                                    autorizo = reader.IsDBNull("autorizo") ? "" : reader.GetString("autorizo"),
                                    fecha_autorizacion = reader.IsDBNull("fecha_autorizacion") ? (DateTime?)null : reader.GetDateTime("fecha_autorizacion")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Aquí puedes registrar el error en un sistema de logs o notificarlo
                Console.WriteLine($"Error al obtener el detalle del permiso: {ex.Message}");
                // Puedes lanzar una excepción personalizada si lo deseas
                throw;
            }

            return permiso;
        }

        public async Task<MemoryStream> GenerarCatalogoVacacionesExcelAsync(IEnumerable<Vacacionesemp> vacaciones, string nombreEmpresa)
        {
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Vacaciones Empleados");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Título
                    worksheet.Cells["A1:L1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Solicitudes de Vacaciones";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Fecha
                    worksheet.Cells["A2:L2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Empresa
                    worksheet.Cells["A3:L3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Encabezados
                    string[] headers = new string[]
                    {
                "ID Permiso", "ID Empleado", "Número de Empleado", "Nombre del Empleado", "Tipo de Solicitud",
                "Fecha de Solicitud", "Fecha Inicial", "Fecha Final", "Estado", "Goce de Sueldo", "Autorizó", "Fecha de Autorización"
                    };

                    for (int i = 0; i < headers.Length; i++)
                    {
                        worksheet.Cells[5, i + 1].Value = headers[i];
                        worksheet.Cells[5, i + 1].Style.Font.Bold = true;
                        worksheet.Cells[5, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[5, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        worksheet.Cells[5, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        worksheet.Cells[5, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    // Llenar los datos
                    int row = 6;
                    foreach (var v in vacaciones)
                    {
                        worksheet.Cells[row, 1].Value = v.id_permiso;
                        worksheet.Cells[row, 2].Value = v.id_empleado;
                        worksheet.Cells[row, 3].Value = v.num_empleado;
                        worksheet.Cells[row, 4].Value = v.nombre_completo;
                        worksheet.Cells[row, 5].Value = v.tipo;
                        worksheet.Cells[row, 6].Value = v.fecha_solicitada?.ToString("dd/MM/yyyy");
                        worksheet.Cells[row, 7].Value = v.fecha_inicio?.ToString("dd/MM/yyyy");
                        worksheet.Cells[row, 8].Value = v.fecha_fin?.ToString("dd/MM/yyyy");
                        worksheet.Cells[row, 9].Value = v.estado;
                        worksheet.Cells[row, 10].Value = v.goce_sueldo ? "Sí" : "No";
                        worksheet.Cells[row, 11].Value = v.autorizo;
                        worksheet.Cells[row, 12].Value = v.fecha_autorizacion?.ToString("dd/MM/yyyy");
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
                throw new Exception("Error al generar el catálogo de vacaciones en Excel", ex);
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


    }
}
