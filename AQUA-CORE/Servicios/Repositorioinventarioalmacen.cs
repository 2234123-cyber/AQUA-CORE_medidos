using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using MySql.Data.MySqlClient;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.Data;

namespace AQUA_CORE.Servicios.Inventario
{
    public interface IRepositorioInventario
    {
        Task<IEnumerable<InventarioAlmacen>> ObtenerListado();

        Task<IEnumerable<vinventarioalmacen>> ObtenerListadoV();

        Task<InventarioAlmacen> ObtenerPorId(int id);
        Task<InventarioAlmacen> ObtenerPorConceptoAlmacen(int idconcepto, int idalmacen);
        
        Task Agregar(InventarioAlmacen inventario);
        Task Actualizar(InventarioAlmacen inventario);
        Task Eliminar(int id);

        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<vinventarioalmacen> inventarioalmacen, string nombreEmpresa);

        Task<IEnumerable<vinventarioalmacen>> ObtenerListadoFiltradoPorAlmacen(string nombreAlmacen);

        Task<IEnumerable<vinventarioalmacen>> ObtenerInventarioPorAlmacenAsync(string inventario);

        Task<IEnumerable<vinventarioalmacen>> ObtenerListadoFiltradoPorAlmacen(int IDAlmacen);

    }

    public class RepositorioInventario : IRepositorioInventario
    {
        private readonly string connectionString;

        public RepositorioInventario(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<InventarioAlmacen>> ObtenerListado()
        {
            List<InventarioAlmacen> listado = new List<InventarioAlmacen>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM inventarioalmacen"; 

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                InventarioAlmacen objInventario = new InventarioAlmacen
                                {
                                    Id = (int)reader["id"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    Existencia = (decimal)reader["Existencia"],
                                    PorLlegar = (decimal)reader["Porllegar"],
                                    Apartado = (decimal)reader["Apartado"],
                                    Disponible = (decimal)reader["Disponible"]
                                };

                                listado.Add(objInventario);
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




        public async Task<IEnumerable<vinventarioalmacen>> ObtenerListadoV()
        {
            List<vinventarioalmacen> listado = new List<vinventarioalmacen>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vinventarioalmacen"; // Reemplaza con el nombre de tu vista o tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vinventarioalmacen objConceptos = new vinventarioalmacen
                                {
                                    Id = (int)reader["id"],
                                    Des_concepto = (string)reader["Des_concepto"],
                                    Nombre_almacen = (string)reader["Nombre_almacen"],
                                    Existencia = (decimal)reader["Existencia"],
                                    PorLlegar = (decimal)reader["Porllegar"],
                                    Apartado = (decimal)reader["Apartado"],
                                    Disponible = (decimal)reader["Disponible"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    IDAlmacen = (int)reader["IDAlmacen"]
                                };

                                listado.Add(objConceptos);

                                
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


        public async Task<InventarioAlmacen> ObtenerPorId(int id)
        {
            InventarioAlmacen inventario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM inventarioalmacen WHERE id = @inventarioalmacen"; 

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", id);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                inventario = new InventarioAlmacen
                                {
                                    Id = (int)reader["id"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    Existencia = (decimal)reader["Existencia"],
                                    PorLlegar = (decimal)reader["Porllegar"],
                                    Apartado = (decimal)reader["Apartado"],
                                    Disponible = (decimal)reader["Disponible"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Obtener por ID: {ex.Message}");
            }

            return inventario;
        }
        public async Task<InventarioAlmacen> ObtenerPorConceptoAlmacen(int idconcepto, int idalmacen)
        {
            InventarioAlmacen inventario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM inventarioalmacen WHERE idconcepto = @idconcepto AND idalmacen = @idalmacen";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        // Añadir parámetros por separado
                        selectCommand.Parameters.AddWithValue("@idconcepto", idconcepto);
                        selectCommand.Parameters.AddWithValue("@idalmacen", idalmacen);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                inventario = new InventarioAlmacen
                                {
                                    Id = (int)reader["id"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    Existencia = (decimal)reader["Existencia"],
                                    PorLlegar = (decimal)reader["Porllegar"],
                                    Apartado = (decimal)reader["Apartado"],
                                    Disponible = (decimal)reader["Disponible"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al obtener por concepto y almacén: {ex.Message}");
            }

            return inventario;
        }

        public async Task Agregar(InventarioAlmacen inventario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string insertQuery = "INSERT INTO inventarioalmacen (IDConcepto, IDAlmacen, Existencia, PorLlegar, Apartado, Disponible) VALUES (@IDConcepto, @IDAlmacen, @Existencia, @PorLlegar, @Apartado, @Disponible)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@IDConcepto", inventario.IDConcepto);
                        insertCommand.Parameters.AddWithValue("@IDAlmacen", inventario.IDAlmacen);
                        insertCommand.Parameters.AddWithValue("@Existencia", inventario.Existencia);
                        insertCommand.Parameters.AddWithValue("@PorLlegar", inventario.PorLlegar);
                        insertCommand.Parameters.AddWithValue("@Apartado", inventario.Apartado);
                        insertCommand.Parameters.AddWithValue("@Disponible", inventario.Disponible);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Agregar: {ex.Message}");
            }
        }

        public async Task Actualizar(InventarioAlmacen inventario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE inventarioalmacen SET IDConcepto = @IDConcepto, IDAlmacen = @IDAlmacen, Existencia = @existencia, Porllegar = @porLlegar, Apartado = @apartado, Disponible = @disponible WHERE id = @id";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@id", inventario.Id);
                        updateCommand.Parameters.AddWithValue("@IDConcepto", inventario.IDConcepto);
                        updateCommand.Parameters.AddWithValue("@IDAlmacen", inventario.IDAlmacen);
                        updateCommand.Parameters.AddWithValue("@existencia", inventario.Existencia);
                        updateCommand.Parameters.AddWithValue("@porLlegar", inventario.PorLlegar);
                        updateCommand.Parameters.AddWithValue("@apartado", inventario.Apartado);
                        updateCommand.Parameters.AddWithValue("@disponible", inventario.Disponible);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Actualizar: {ex.Message}");
            }
        }

        public async Task Eliminar(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string deleteQuery = "DELETE FROM inventarioalmacen WHERE id = @id";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@id", id);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Eliminar: {ex.Message}");
            }
        }


        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<vinventarioalmacen> inventarioalmacen, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo de Inventario Almacén");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:H1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Inventario Almacén";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:H2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:H3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "Des_concepto";
                    worksheet.Cells[5, 2].Value = "Nombre_almacen";
                    worksheet.Cells[5, 3].Value = "Existencia";
                    worksheet.Cells[5, 4].Value = "PorLlegar";
                    worksheet.Cells[5, 5].Value = "Apartado";
                    worksheet.Cells[5, 6].Value = "Disponible";
                    worksheet.Cells[5, 7].Value = "IDConcepto";
                    worksheet.Cells[5, 8].Value = "IDAlmacen";
                

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:H5"])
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
                    foreach (var requi in inventarioalmacen)
                    {
            
                        worksheet.Cells[row, 1].Value = requi.Des_concepto;
                        worksheet.Cells[row, 2].Value = requi.Nombre_almacen;
                        worksheet.Cells[row, 3].Value = requi.Existencia;
                        worksheet.Cells[row, 4].Value = requi.PorLlegar;
                        worksheet.Cells[row, 5].Value = requi.Apartado;
                        worksheet.Cells[row, 6].Value = requi.Disponible;
                        worksheet.Cells[row, 7].Value = requi.IDConcepto;
                        worksheet.Cells[row, 8].Value = requi.IDAlmacen;
                  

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
                throw new Exception("Error al generar el catálogo de Requisiciones en Excel", ex);
            }
        }



        public async Task<IEnumerable<vinventarioalmacen>> ObtenerListadoFiltradoPorAlmacen(string nombreAlmacen)
        {
            var inventarioFiltrado = new List<vinventarioalmacen>();

            try
            {
               
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Definir la consulta con el filtro por nombre del almacén
                    var query = @"
                SELECT Des_concepto, Nombre_almacen, Existencia, PorLlegar, Apartado, Disponible, IDConcepto, IDAlmacen
                FROM vinventarioalmacen
                WHERE Nombre_almacen = @NombreAlmacen";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Agregar el parámetro de filtro a la consulta
                        command.Parameters.AddWithValue("@NombreAlmacen", nombreAlmacen);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            // se lee los datos de la consulta y llena la lista de inventario filtrado
                            while (await reader.ReadAsync())
                            {
                                inventarioFiltrado.Add(new vinventarioalmacen
                                {
                                    Des_concepto = reader["Des_concepto"].ToString(),
                                    Nombre_almacen = reader["Nombre_almacen"].ToString(),
                                    Existencia = reader.GetInt32("Existencia"),
                                    PorLlegar = reader.GetInt32("PorLlegar"),
                                    Apartado = reader.GetInt32("Apartado"),
                                    Disponible = reader.GetInt32("Disponible"),
                                    IDConcepto = reader.GetInt32("IDConcepto"),
                                    IDAlmacen = reader.GetInt32("IDAlmacen")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                throw new Exception("Error al obtener el inventario filtrado por almacén", ex);
            }

            return inventarioFiltrado;
        }




        public async Task<IEnumerable<vinventarioalmacen>> ObtenerListadoFiltradoPorAlmacen(int IDAlmacen)
        {
            var inventarioFiltrado = new List<vinventarioalmacen>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var query = @"
                SELECT Des_concepto, Nombre_almacen, Existencia, PorLlegar, Apartado, Disponible, IDConcepto, IDAlmacen
                FROM vinventarioalmacen
                WHERE IDAlmacen = @IDAlmacen";  // Filtrando por IDAlmacen

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IDAlmacen", IDAlmacen);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                inventarioFiltrado.Add(new vinventarioalmacen
                                {
                                    Des_concepto = reader["Des_concepto"].ToString(),
                                    Nombre_almacen = reader["Nombre_almacen"].ToString(),
                                    Existencia = reader.GetInt32("Existencia"),
                                    PorLlegar = reader.GetInt32("PorLlegar"),
                                    Apartado = reader.GetInt32("Apartado"),
                                    Disponible = reader.GetInt32("Disponible"),
                                    IDConcepto = reader.GetInt32("IDConcepto"),
                                    IDAlmacen = reader.GetInt32("IDAlmacen")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener el inventario filtrado por almacén", ex);
            }

            return inventarioFiltrado;
        }




        public async Task<IEnumerable<vinventarioalmacen>> ObtenerInventarioPorAlmacenAsync(string inventario)
        {
            var ruta = new List<vinventarioalmacen>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vinventarioalmacen WHERE Nombre_almacen = @Nombre_almacen";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Nombre_almacen", inventario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                ruta.Add(new vinventarioalmacen
                                {
                                 

                                    Id = (int)reader["id"],
                                    Des_concepto = (string)reader["Des_concepto"],
                                    Nombre_almacen = (string)reader["Nombre_almacen"],
                                    Existencia = (decimal)reader["Existencia"],
                                    PorLlegar = (decimal)reader["Porllegar"],
                                    Apartado = (decimal)reader["Apartado"],
                                    Disponible = (decimal)reader["Disponible"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    IDAlmacen = (int)reader["IDAlmacen"]
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener la ruta: {ex.Message}");
                throw;
            }

            return ruta;
        }


    }
}
