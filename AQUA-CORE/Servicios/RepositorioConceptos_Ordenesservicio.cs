using AQUA_CORE.Models;
using AQUA_CORE.Models.caja;
using AQUA_CORE.Models.ordenes;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;
namespace AQUA_CORE.Servicios
{

    public interface IRepositorioConceptos_ordenesservicio
    {
        Task CrearAsync(conceptos_ordenesservicio objconcepto);
        Task<IEnumerable<conceptos_ordenesservicio>> ObtenerListado();

        Task<IEnumerable<VConceptoOrdenesServicio>> ObtenerListadoV();

        Task<IEnumerable<VConceptoOrdenesServicio>> ObtenerListadoVxconcepto(string concepto);

        Task<IEnumerable<conceptos_ordenesservicio>> ObtenerListadoxconcepto(string concepto);

        Task ModificarAsync(conceptos_ordenesservicio objconcepto);
        Task<conceptos_ordenesservicio> ObtenerDetalleAsync(int ID);
        Task EliminarAsync(int ID);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<conceptos_ordenesservicio> conceptos, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();

        Task<conceptos_ordenesservicio> ObtenerPorIDUsuarioAsync(int ID);

        Task<IEnumerable<SelectListItem>> ObtenerConceptosSelectListAsync(int? idSeleccionado = null);

    }

    public class RepositorioConceptos_ordenesservicio : IRepositorioConceptos_ordenesservicio
    {
        private readonly string connectionString;

        public RepositorioConceptos_ordenesservicio(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<conceptos_ordenesservicio>> ObtenerListado()
        {
            List<conceptos_ordenesservicio> listado = new List<conceptos_ordenesservicio>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM conceptos_ordenesservicio order by descripcion";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                conceptos_ordenesservicio objconcepto = new conceptos_ordenesservicio
                                {
                                    ID = (int)reader["ID"],
                                    Descripcion = reader["Descripcion"] as string,
                                    IDDepartamento = (int)reader["IDDepartamento"],
                                    IDDireccion = (int)reader["IDDireccion"],
                                    Dias_normal = (int)reader["Dias_normal"],
                                    Dias_urgue = (int)reader["Dias_urgue"],
                                    EN_WEB = (bool)reader["EN_WEB"]
                                };

                                listado.Add(objconcepto);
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


        public async Task<IEnumerable<VConceptoOrdenesServicio>> ObtenerListadoV()
        {
            List<VConceptoOrdenesServicio> listado = new List<VConceptoOrdenesServicio>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vconceptos_ordenes_servicio ORDER BY ConceptoDescripcion";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                VConceptoOrdenesServicio concepto = new VConceptoOrdenesServicio
                                {
                                    ConceptoID = (int)reader["ConceptoID"],
                                    ConceptoDescripcion = reader["ConceptoDescripcion"] as string,
                                    DepartamentoNombre = reader["DepartamentoNombre"] as string,
                                    DepartamentoResponsable = reader["DepartamentoResponsable"] as string,
                                    DepartamentoClave = reader["DepartamentoClave"] as string,
                                    DireccionNombre = reader["DireccionNombre"] as string,
                                    DireccionResponsable = reader["DireccionResponsable"] as string,
                                    DiasNormales = (int)reader["DiasNormales"],
                                    DiasUrgentes = (int)reader["DiasUrgentes"],
                                    DisponibleEnWeb = (bool)reader["DisponibleEnWeb"]
                                };

                                listado.Add(concepto);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de la vista: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<VConceptoOrdenesServicio>> ObtenerListadoVxconcepto(string _concepto)
        {
            List<VConceptoOrdenesServicio> listado = new List<VConceptoOrdenesServicio>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vconceptos_ordenes_servicio where ConceptoDescripcion like @concepto ORDER BY ConceptoDescripcion";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@concepto", "%" + _concepto + "%");
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                VConceptoOrdenesServicio concepto = new VConceptoOrdenesServicio
                                {
                                    ConceptoID = (int)reader["ConceptoID"],
                                    ConceptoDescripcion = reader["ConceptoDescripcion"] as string,
                                    DepartamentoNombre = reader["DepartamentoNombre"] as string,
                                    DepartamentoResponsable = reader["DepartamentoResponsable"] as string,
                                    DepartamentoClave = reader["DepartamentoClave"] as string,
                                    DireccionNombre = reader["DireccionNombre"] as string,
                                    DireccionResponsable = reader["DireccionResponsable"] as string,
                                    DiasNormales = (int)reader["DiasNormales"],
                                    DiasUrgentes = (int)reader["DiasUrgentes"],
                                    DisponibleEnWeb = (bool)reader["DisponibleEnWeb"]
                                };

                                listado.Add(concepto);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de la vista: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<conceptos_ordenesservicio>> ObtenerListadoxconcepto(string concepto)
        {
            List<conceptos_ordenesservicio> listado = new List<conceptos_ordenesservicio>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM conceptos_ordenesservicio where Descripcion like @concepto order by descripcion";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@concepto", "%" + concepto + "%");
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {



                            while (await reader.ReadAsync())
                            {
                                conceptos_ordenesservicio objconcepto = new conceptos_ordenesservicio
                                {
                                    ID = (int)reader["ID"],
                                    Descripcion = reader["Descripcion"] as string,
                                    IDDepartamento = (int)reader["IDDepartamento"],
                                    IDDireccion = (int)reader["IDDireccion"],
                                    Dias_normal = (int)reader["Dias_normal"],
                                    Dias_urgue = (int)reader["Dias_urgue"],
                                    EN_WEB = (bool)reader["EN_WEB"],

                                };

                                listado.Add(objconcepto);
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

        public async Task<conceptos_ordenesservicio> ObtenerDetalleAsync(int ID)
        {
            conceptos_ordenesservicio conceptoDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM conceptos_ordenesservicio WHERE ID = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", ID);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                conceptoDetalle = new conceptos_ordenesservicio
                                {
                                    ID = (int)reader["ID"],
                                    Descripcion = reader["Descripcion"] as string,
                                    IDDepartamento = (int)reader["IDDepartamento"],
                                    IDDireccion = (int)reader["IDDireccion"],
                                    Dias_normal = (int)reader["Dias_normal"],
                                    Dias_urgue = (int)reader["Dias_urgue"],
                                    EN_WEB = (bool)reader["EN_WEB"]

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

            return conceptoDetalle;
        }

        public async Task<conceptos_ordenesservicio> ObtenerPorIDUsuarioAsync(int IDUsuario)
        {
            conceptos_ordenesservicio conceptoDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM conceptos_ordenesservicio WHERE IDUsuario = @IDUsuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDUsuario", IDUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                conceptoDetalle = new conceptos_ordenesservicio
                                {
                                    ID = (int)reader["ID"],
                                    Descripcion = reader["Descripcion"] as string,
                                    IDDepartamento = (int)reader["IDDepartamento"],
                                    IDDireccion = (int)reader["IDDireccion"],
                                    Dias_normal = (int)reader["Dias_normal"],
                                    Dias_urgue = (int)reader["Dias_urgue"],
                                    EN_WEB = (bool)reader["EN_WEB"],
                                    IDUsuario = (int)reader["IDUsuario"]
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

            return conceptoDetalle;
        }

        public async Task CrearAsync(conceptos_ordenesservicio objconcepto)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO conceptos_ordenesservicio (Descripcion, IDDepartamento, IDDireccion, Dias_normal, Dias_urgue, EN_WEB) VALUES (@Descripcion, @IDDepartamento, @IDDireccion, @Dias_normal, @Dias_urgue, @EN_WEB)";
                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@Descripcion", objconcepto.Descripcion);
                    insertCommand.Parameters.AddWithValue("@IDDepartamento", objconcepto.IDDepartamento);
                    insertCommand.Parameters.AddWithValue("@IDDireccion", objconcepto.IDDireccion);
                    insertCommand.Parameters.AddWithValue("@Dias_normal", objconcepto.Dias_normal);
                    insertCommand.Parameters.AddWithValue("@Dias_urgue", objconcepto.Dias_urgue);
                    insertCommand.Parameters.AddWithValue("@EN_WEB", objconcepto.EN_WEB);
                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarAsync(conceptos_ordenesservicio objconcepto)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = "UPDATE conceptos_ordenesservicio SET Descripcion = @Descripcion, IDDepartamento = @IDDepartamento, IDDireccion = @IDDireccion, Dias_normal = @Dias_normal, Dias_urgue = @Dias_urgue, EN_WEB = @EN_WEB, IDUsuario = @IDUsuario" +
                    " WHERE ID = @ID";

                using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@ID", objconcepto.ID);
                    updateCommand.Parameters.AddWithValue("@Descripcion", objconcepto.Descripcion);
                    updateCommand.Parameters.AddWithValue("@IDDepartamento", objconcepto.IDDepartamento);
                    updateCommand.Parameters.AddWithValue("@IDDireccion", objconcepto.IDDireccion);
                    updateCommand.Parameters.AddWithValue("@Dias_normal", objconcepto.Dias_normal);
                    updateCommand.Parameters.AddWithValue("@Dias_urgue", objconcepto.Dias_urgue);
                    updateCommand.Parameters.AddWithValue("@EN_WEB", objconcepto.EN_WEB);
                    updateCommand.Parameters.AddWithValue("@IDUsuario", objconcepto.IDUsuario);

                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task EliminarAsync(int ID)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM conceptos_ordenesservicio WHERE ID = @ID";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ID", ID);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el concepto: {ex.Message}");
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
        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<conceptos_ordenesservicio> conceptos, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo conceptos");

                    // Encabezado
                    worksheet.Cells["A1"].Value = "Listado de conceptos";
                    worksheet.Cells["A2"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Value = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "ID";
                    worksheet.Cells[5, 2].Value = "Descripcion";
                    worksheet.Cells[5, 3].Value = "IDDepartamento";
                    worksheet.Cells[5, 4].Value = "IDDireccion";
                    worksheet.Cells[5, 5].Value = "Dias_normal";
                    worksheet.Cells[5, 6].Value = "Dias_urgue";
                    worksheet.Cells[5, 7].Value = "EN_WEB";

                    // Estilo
                    worksheet.Cells["A1:C1"].Style.Font.Bold = true;
                    worksheet.Cells["A5:C5"].Style.Font.Bold = true;

                    // Datos
                    int row = 6;
                    foreach (var concepto in conceptos)
                    {
                        worksheet.Cells[row, 1].Value = concepto.ID;
                        worksheet.Cells[row, 2].Value = concepto.Descripcion;
                        worksheet.Cells[row, 3].Value = concepto.IDDepartamento;
                        worksheet.Cells[row, 4].Value = concepto.IDDireccion;
                        worksheet.Cells[row, 5].Value = concepto.Dias_normal;
                        worksheet.Cells[row, 6].Value = concepto.Dias_urgue;
                        worksheet.Cells[row, 7].Value = concepto.EN_WEB;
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


        public async Task<IEnumerable<SelectListItem>> ObtenerConceptosSelectListAsync(int? idSeleccionado = null)
        {
            var listado = new List<SelectListItem>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string query = "SELECT ID, Descripcion FROM conceptos_ordenesservicio ORDER BY Descripcion";

                    using (var command = new MySqlCommand(query, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var item = new SelectListItem
                            {
                                Value = reader["ID"].ToString(),
                                Text = reader["Descripcion"].ToString(),
                                Selected = idSeleccionado.HasValue && reader["ID"].ToString() == idSeleccionado.Value.ToString()
                            };

                            listado.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener conceptos de orden de servicio: " + ex.Message);
            }

            return listado;
        }

    }
}
