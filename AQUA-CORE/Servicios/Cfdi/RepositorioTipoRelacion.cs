using AQUA_CORE.Models;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using AQUA_CORE.Models.caja;
using OfficeOpenXml;
using AQUA_CORE.Models.Padron;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioTipoRelacion
    {
        Task CrearAsync(CTiporelacion objRelacion);
        Task<IEnumerable<CTiporelacion>> ObtenerListado();
        Task<CTiporelacion> ObtenerDetalleAsync(int IdtipoRelacion);
        Task ModificarAsync(CTiporelacion objRelacion);
        Task EliminarAsync(int IdtipoRelacion);
        
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CTiporelacion> relacion, string nombreEmpresa);
    }

    public class RepositorioTipoRelacion : IRepositorioTipoRelacion
    {
        private readonly string connectionString;

        public RepositorioTipoRelacion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CTiporelacion>> ObtenerListado()
        {
            List<CTiporelacion> listado = new List<CTiporelacion>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_tiporelacion order by IdtipoRelacion";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CTiporelacion objRelacion = new CTiporelacion
                                {
                                    IdtipoRelacion = (int)reader["IdtipoRelacion"],
                                    ClaveTipoRelacion = (string)reader["ClaveTipoRelacion"],
                                    Descripcion = (string)reader["Descripcion"],
                                  

                                };

                                listado.Add(objRelacion);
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

        public async Task<CTiporelacion> ObtenerDetalleAsync(int IdtipoRelacion)
        {
            CTiporelacion RelacionDetalle = null!;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_tiporelacion WHERE IdtipoRelacion = @IdtipoRelacion";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IdtipoRelacion", IdtipoRelacion);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                RelacionDetalle = new CTiporelacion
                                {
                                    IdtipoRelacion = (int)reader["IdtipoRelacion"],
                                    ClaveTipoRelacion = (string)reader["ClaveTipoRelacion"],
                                    Descripcion = (string)reader["Descripcion"],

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

            return RelacionDetalle;
        }

        public async Task CrearAsync(CTiporelacion objRelacion)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO c_tiporelacion (ClaveTipoRelacion, Descripcion ) VALUES ( @ClaveTipoRelacion, @Descripcion )";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@ClaveTipoRelacion", objRelacion.ClaveTipoRelacion);
                        insertCommand.Parameters.AddWithValue("@Descripcion", objRelacion.Descripcion);
                       
                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear el Tipo de Relacion: {ex.Message}");
            }
        }

        public async Task ModificarAsync(CTiporelacion objRelacion)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE c_tiporelacion SET ClaveTipoRelacion = @ClaveTipoRelacion, Descripcion = @Descripcion WHERE IdtipoRelacion = @IdtipoRelacion";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IdtipoRelacion", objRelacion.IdtipoRelacion);
                        updateCommand.Parameters.AddWithValue("@ClaveTipoRelacion", objRelacion.ClaveTipoRelacion);
                        updateCommand.Parameters.AddWithValue("@Descripcion", objRelacion.Descripcion);
                       
                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        public async Task EliminarAsync(int IdtipoRelacion)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM c_tiporelacion WHERE IdtipoRelacion = @IdtipoRelacion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@IdtipoRelacion", IdtipoRelacion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el Tipo Relacion: {ex.Message}");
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
        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<CTiporelacion> relacion, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Cajas");

                    // Encabezado
                    worksheet.Cells["A1"].Value = "Listado de Tipo Relacion";
                    worksheet.Cells["A2"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Value = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "IdtipoRelacion";
                    worksheet.Cells[5, 2].Value = "ClaveTipoRelacion";
                    worksheet.Cells[5, 3].Value = "Descripcion";
                   

                    // Estilo
                    worksheet.Cells["A1:C1"].Style.Font.Bold = true;
                    worksheet.Cells["A5:C5"].Style.Font.Bold = true;

                    // Datos
                    int row = 6;
                    foreach (var bancos in relacion)
                    {
                        worksheet.Cells[row, 1].Value = bancos.IdtipoRelacion;
                        worksheet.Cells[row, 2].Value = bancos.ClaveTipoRelacion;
                        worksheet.Cells[row, 3].Value = bancos.Descripcion;
                        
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





