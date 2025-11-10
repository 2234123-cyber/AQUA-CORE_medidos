using AQUA_CORE.Models;
using MySql.Data.MySqlClient;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioEstados
    {
        Task CrearAsync(CEstado objEstado);
        Task<IEnumerable<CEstado>> ObtenerListado();

        Task<IEnumerable<VEstado>> ObtenerListadov();

        Task<IEnumerable<SelectListItem>> getcombo(int id);
        Task<CEstado> ObtenerDetalleAsync(int id);

        Task ModificarAsync(CEstado objEstado);

        Task EliminarAsync(int id);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CEstado> estados, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
        Task<string> ObtenerNombreEstadoPorClaveAsync(string claveEstado);
        Task<IEnumerable<SelectListItem>> ObtenerEstadosSelectListAsync(int? idSeleccionado = null);

    }

    public class RepositorioEstados : IRepositorioEstados
    {
        private readonly string connectionString;

        public RepositorioEstados(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CEstado>> ObtenerListado()
        {
            List<CEstado> listado = new List<CEstado>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_estados order by IDPais,Estado"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CEstado objEstado = new CEstado

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDEstado = (int)reader["IDEstado"],
                                    c_estado = (string)reader["c_estado"],
                                    Estado = (string)reader["Estado"],
                                    IDPais = (int)reader["IDPais"]
                                  


                                };

                                
                                listado.Add(objEstado);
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

        public async Task<IEnumerable<VEstado>> ObtenerListadov()
        {
            List<VEstado> listado = new List<VEstado>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vestado order by Pais, Estado"; // Reemplaza con el nombre correcto de la vista

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                VEstado objEstado = new VEstado
                                {
                                    IDEstado = (int)reader["IDEstado"],
                                    c_estado = reader["c_estado"].ToString(),
                                    Estado = reader["Estado"].ToString(),
                                    Codigo = reader["Codigo"].ToString(),
                                    Pais = reader["Pais"].ToString()
                                };

                                listado.Add(objEstado);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al obtener listado: {ex.Message}");
            }

            return listado;
        }


        public async Task<IEnumerable<SelectListItem>> getcombo(int id)
        {
            List<SelectListItem> listado = new List<SelectListItem>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_estados order by "; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem();
                                bool sel = false;

                                if (reader["IDEstado"].ToString() == id.ToString())
                                {
                                    sel = true;
                                }

                                // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                option.Value = (string)reader["IDEstado"];
                                option.Text = (string)reader["Descripcion"];
                                option.Selected = sel;



                                listado.Add(option);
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



        public async Task CrearAsync(CEstado objEstado)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO c_estados (c_estado, Estado, IDPais) VALUES (@Value2, @Value3, @Value4)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    insertCommand.Parameters.AddWithValue("@Value2", objEstado.c_estado);
                    insertCommand.Parameters.AddWithValue("@Value3", objEstado.Estado);
                    insertCommand.Parameters.AddWithValue("@Value4", objEstado.IDPais);
                    

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarAsync(CEstado objEstado)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE c_estados SET c_estado = @Value2, Estado = @Value3, IDPais = @Value4 WHERE IDEstado = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Value1", objEstado.IDEstado);
                        updateCommand.Parameters.AddWithValue("@Value2", objEstado.c_estado);
                        updateCommand.Parameters.AddWithValue("@Value3", objEstado.Estado);
                        updateCommand.Parameters.AddWithValue("@Value4", objEstado.IDPais);
                        


                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }

        public async Task<CEstado> ObtenerDetalleAsync(int id)
        {
            CEstado Estadodetalle = new CEstado();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  c_estados WHERE IDEstado = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                Estadodetalle = new CEstado

                                {
                                    IDEstado = (int)reader["IDEstado"],
                                    c_estado = (string)reader["c_estado"],
                                    Estado = (string)reader["Estado"],
                                    IDPais = (int)reader["IDPais"]
                                   


                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalles de Tipo Concepto: {ex.Message}");
                throw;
            }

            return Estadodetalle;
        }

        public async Task EliminarAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM c_estados WHERE IDEstado = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", id);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{id}' no existe.");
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

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CEstado> estados, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Estados");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Configuración de Estilos Comunes
                    var tituloEstilo = worksheet.Cells["A1:E1"].Style;
                    tituloEstilo.Font.Bold = true;
                    tituloEstilo.Font.Size = 14;
                    tituloEstilo.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    tituloEstilo.VerticalAlignment = ExcelVerticalAlignment.Center;
                    tituloEstilo.Border.Top.Style = ExcelBorderStyle.Thin;
                    tituloEstilo.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Título
                    worksheet.Cells["A1:E1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Estados";

                    // Fecha
                    var fechaEstilo = worksheet.Cells["A2:E2"].Style;
                    fechaEstilo.Font.Bold = true;
                    fechaEstilo.Font.Size = 10;
                    fechaEstilo.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    fechaEstilo.VerticalAlignment = ExcelVerticalAlignment.Center;
                    fechaEstilo.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    worksheet.Cells["A2:E2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;

                    // Establecer el nombre de la organización

                    worksheet.Cells["A3:E3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa; // Nombre de la empresa obtenido dinámicamente
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;


                    // Encabezados de Columnas
                    var encabezadosEstilo = worksheet.Cells["A5:E5"].Style;
                    encabezadosEstilo.Font.Bold = true;
                    encabezadosEstilo.Fill.PatternType = ExcelFillStyle.Solid;
                    encabezadosEstilo.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    encabezadosEstilo.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    encabezadosEstilo.VerticalAlignment = ExcelVerticalAlignment.Center;
                    encabezadosEstilo.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    worksheet.Cells[5, 1].Value = "ID Estado";
                    worksheet.Cells[5, 2].Value = "Clave de Estado";
                    worksheet.Cells[5, 3].Value = "Estado";
                    worksheet.Cells[5, 4].Value = "ID del Pais";

                    // Rellenar Datos
                    int row = 6;
                    foreach (var estado in estados)
                    {
                        worksheet.Cells[row, 1].Value = estado.IDEstado;
                        worksheet.Cells[row, 2].Value = estado.c_estado;
                        worksheet.Cells[row, 3].Value = estado.Estado;
                        worksheet.Cells[row, 4].Value = estado.IDPais;
                       
                        row++;
                    }

                    // Ajustar el tamaño de las columnas
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    // Devolver el archivo Excel
                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    return stream;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar el catálogo de Estado en Excel", ex);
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



        public async Task<string> ObtenerNombreEstadoPorClaveAsync(string claveEstado)
        {
            string nombreEstado = string.Empty;

            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT Estado FROM c_estados WHERE c_estado = @ClaveEstado";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ClaveEstado", claveEstado);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            nombreEstado = reader.GetString("Estado");
                        }
                    }
                }
            }

            return nombreEstado;
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerEstadosSelectListAsync(int? idSeleccionado = null)
        {
            var listado = new List<SelectListItem>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT IDEstado, c_estado FROM c_estados ORDER BY c_estado";

                    using (var command = new MySqlCommand(selectQuery, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var item = new SelectListItem
                            {
                                Value = reader["IDEstado"].ToString(),
                                Text = reader["c_estado"].ToString(),
                                Selected = idSeleccionado.HasValue && reader["IDEstado"].ToString() == idSeleccionado.Value.ToString()
                            };

                            listado.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener estados: " + ex.Message);
            }

            return listado;
        }


    }
}