using AQUA_CORE.Models;
using AQUA_CORE.Models.rh;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioDepartamentos
    {
        Task CrearAsync(CDepartamentos objDepartamentos);
        Task<IEnumerable<CDepartamentos>> ObtenerListado();

        Task<IEnumerable<SelectListItem>> ObtenerDepartamentosSelectListAsync(int? idSeleccionado = null);
        Task<IEnumerable<vista_departamentos>> ObtenerListadoV();
        Task ModificarAsync(CDepartamentos objDepartamentos);
        Task<CDepartamentos> ObtenerDetalleAsync(int idDepartamentos);
        Task EliminarAsync(int idDepartamentos);

        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<vista_departamentos> departamento, string nombreEmpresa);

        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
        Task<IEnumerable<vista_departamentos>> ObtenerDepartamentoPorRolAsync(string rol);
        Task<IEnumerable<CDepartamentos>> ObtenerDepartamentos();
        Task<List<CDepartamentos>> ObtenerTodosAsync();

    }

    public class RepositorioDepartamentos : IRepositorioDepartamentos
    {
        private readonly string connectionString;

        public RepositorioDepartamentos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CDepartamentos>> ObtenerListado()
        {
            List<CDepartamentos> listado = new List<CDepartamentos>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_departamentos"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CDepartamentos objDepartamentos = new CDepartamentos

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    idDepartamento = (int)reader["idDepartamento"],
                                    NombreDepartamento = (string)reader["NombreDepartamento"],
                                    Responsable = (string)reader["Responsable"],
                                    Clave_Departamento = (string)reader["Clave_Departamento"],
                                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                                    Rol_ID = (int)reader["Rol_ID"]

                                };

                                listado.Add(objDepartamentos);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
            }

            return listado;
        }
        public async Task<IEnumerable<SelectListItem>> ObtenerDepartamentosSelectListAsync(int? idSeleccionado = null)
        {
            var listado = new List<SelectListItem>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT idDepartamento, NombreDepartamento FROM c_departamentos ORDER BY NombreDepartamento";

                    using (var command = new MySqlCommand(selectQuery, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var item = new SelectListItem
                            {
                                Value = reader["idDepartamento"].ToString(),
                                Text = reader["NombreDepartamento"].ToString(),
                                Selected = idSeleccionado.HasValue && reader["idDepartamento"].ToString() == idSeleccionado.Value.ToString()
                            };

                            listado.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener departamentos: " + ex.Message);
            }

            return listado;
        }


        public async Task<IEnumerable<vista_departamentos>> ObtenerListadoV()
        {
            List<vista_departamentos> listado = new List<vista_departamentos>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT *  FROM vista_departamentos"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vista_departamentos objComunidades = new vista_departamentos

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)
                                    idDepartamento = (int)reader["id_Departamento"],
                                    Nombre_Departamento = (string)reader["Nombre_Departamento"],
                                    Responsable = (string)reader["Responsable"],
                                    Clave_Departamento = (string)reader["Clave_Departamento"],
                                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                                    Nombre_Rol = (string)reader["Nombre_Rol"]

                                };

                                listado.Add(objComunidades);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<vista_departamentos>> ObtenerDepartamentoPorRolAsync(string rol)
        {
            var roles = new List<vista_departamentos>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vista_departamentos WHERE Nombre_Rol = @Rol";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Rol", rol);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                roles.Add(new vista_departamentos
                                {
                                    idDepartamento = (int)reader["id_Departamento"],
                                    Nombre_Departamento = (string)reader["Nombre_Departamento"],
                                    Responsable = (string)reader["Responsable"],
                                    Clave_Departamento = (string)reader["Clave_Departamento"],
                                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                                    Nombre_Rol = (string)reader["Nombre_Rol"]

                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener municipios: {ex.Message}");
                throw;
            }

            return roles;
        }




        public async Task CrearAsync(CDepartamentos objDepartamentos)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO c_departamentos (NombreDepartamento, Responsable, Clave_Departamento, Activo, Rol_ID) VALUES (@Value2, @Value3, @Value4, @Value5, @Value6)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                   
                    insertCommand.Parameters.AddWithValue("@Value2", objDepartamentos.NombreDepartamento);
                    insertCommand.Parameters.AddWithValue("@Value3", objDepartamentos.Responsable);
                    insertCommand.Parameters.AddWithValue("@Value4", objDepartamentos.Clave_Departamento);
                    insertCommand.Parameters.AddWithValue("@Value5", objDepartamentos.Activo);
                    insertCommand.Parameters.AddWithValue("@Value6", objDepartamentos.Rol_ID);
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }

        public async Task ModificarAsync(CDepartamentos objDepartamentos)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE c_departamentos SET NombreDepartamento = @Value2, Responsable = @Value3, Clave_Departamento = @Value4, Activo = @Value5, Rol_ID = @Value6 WHERE idDepartamento = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objDepartamentos.idDepartamento);
                        updateCommand.Parameters.AddWithValue("@Value2", objDepartamentos.NombreDepartamento);
                        updateCommand.Parameters.AddWithValue("@Value3", objDepartamentos.Responsable);
                        updateCommand.Parameters.AddWithValue("@Value4", objDepartamentos.Clave_Departamento);
                        updateCommand.Parameters.AddWithValue("@Value5", objDepartamentos.Activo);
                        updateCommand.Parameters.AddWithValue("@Value6", objDepartamentos.Rol_ID);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<CDepartamentos> ObtenerDetalleAsync(int idDepartamentos)
        {
            CDepartamentos departamentoDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  c_departamentos WHERE idDepartamento = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", idDepartamentos);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                departamentoDetalle = new CDepartamentos

                                {

                                    idDepartamento = (int)reader["idDepartamento"],
                                    NombreDepartamento = (string)reader["NombreDepartamento"],
                                    Responsable = (string)reader["Responsable"],
                                    Clave_Departamento = (string)reader["Clave_Departamento"],
                                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                                    Rol_ID = (int)reader["Rol_ID"]


                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de ruta: {ex.Message}");
            }

            return departamentoDetalle;
        }

        public async Task EliminarAsync(int idDepartamentos)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM  c_departamentos WHERE idDepartamento = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", idDepartamentos);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{idDepartamentos}' no existe.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error al eliminar el sector: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado al eliminar el sector: {ex.Message}");
            }
        }



        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<vista_departamentos> departamentos, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Departamentos");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:F1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Departamentos";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:F2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:F3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "ID Departamento";
                    worksheet.Cells[5, 2].Value = "Nombre de Departamento";
                    worksheet.Cells[5, 3].Value = "Responsable";
                    worksheet.Cells[5, 4].Value = "Clave de departamento";
                    worksheet.Cells[5, 5].Value = "Activo";
                    worksheet.Cells[5, 6].Value = "Rol";
                   

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:F5"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }

                    // se Rellena la hoja de trabajo con los datos de la vista de comunidades
                    int row = 6;
                    foreach (var comunidad in departamentos)
                    {
                        worksheet.Cells[row, 1].Value = comunidad.idDepartamento;
                        worksheet.Cells[row, 2].Value = comunidad.Nombre_Departamento;
                        worksheet.Cells[row, 3].Value = comunidad.Responsable;
                        worksheet.Cells[row, 4].Value = comunidad.Clave_Departamento;
                        worksheet.Cells[row, 5].Value = comunidad.Activo;
                        worksheet.Cells[row, 6].Value = comunidad.Nombre_Rol;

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
                // Manejar excepciones
                throw new Exception("Error al generar el catálogo Departamentos en Excel", ex);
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

        public async Task<IEnumerable<CDepartamentos>> ObtenerDepartamentos()
        {
            var resultado = new List<CDepartamentos>();

            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                using var command = new MySqlCommand("SELECT idDepartamento, NombreDepartamento FROM c_departamentos", connection);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    resultado.Add(new CDepartamentos
                    {
                        idDepartamento = reader.GetInt32("idDepartamento"),
                        NombreDepartamento = reader.GetString("NombreDepartamento")
                    });
                }
            }

            return resultado;
        }
        public async Task<List<CDepartamentos>> ObtenerTodosAsync()
        {
            var lista = new List<CDepartamentos>();
            const string sql = @"
        SELECT idDepartamento, NombreDepartamento
          FROM c_departamentos
         ORDER BY NombreDepartamento ASC";

            await using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();
            await using var cmd = new MySqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new CDepartamentos
                {
                    idDepartamento = reader.GetInt32("idDepartamento"),
                    NombreDepartamento = reader.GetString("NombreDepartamento")
                });
            }
            return lista;
        }



    }

}



