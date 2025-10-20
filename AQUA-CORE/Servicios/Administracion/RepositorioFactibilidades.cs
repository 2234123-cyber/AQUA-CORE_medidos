using AQUA_CORE.Helpers;
using AQUA_CORE.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios.Administracion
{
    public interface IFactibilidadRepositorio
    {
        Task CrearAsync(Factibilidad factibilidad);
        Task<IEnumerable<Factibilidad>> ObtenerListadoAsync();
        Task<IEnumerable<vfactibilidades>> ObtenerListadoAsyncv();
        Task<Factibilidad> ObtenerDetalleAsync(int ID_Factibilidad);
        Task ModificarAsync(Factibilidad factibilidad);
        Task EliminarAsync(int idFactibilidad);
        Task<IEnumerable<SelectListItem>> ObtenerCombofactibilidadesAsync(int ID_Factibilidad);
        Task<List<vfactibilidades>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal);
        Task<List<vfactibilidades>> ObtenerListadovfechasyestado(DateTime fechainicio, DateTime fechafinal, string estado);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Factibilidad> factibilidad, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
        Task<bool> Suspender(int ID_Factibilidad);
        Task<bool> Activar(int ID_Factibilidad);
        Task<bool> ExisteFactibilidadParaSolicitud(int idSolicitud);
    }

    public class RepositorioFactibilidad : IFactibilidadRepositorio
    {
        private readonly string connectionString;

        public RepositorioFactibilidad(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<bool> ExisteFactibilidadParaSolicitud(int idSolicitud)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT COUNT(1) FROM factibilidades WHERE ID_Solicitud = @ID_Solicitud";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID_Solicitud", idSolicitud);
                        var result = await selectCommand.ExecuteScalarAsync();
                        int count = Convert.ToInt32(result);
                        Console.WriteLine($"DEBUG: Factibilidades encontradas para solicitud {idSolicitud}: {count}");
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al verificar factibilidad: {ex.Message}");
                return false;
            }
        }

        // Agregar este método a tu IFactibilidadRepositorio y RepositorioFactibilidad
        public async Task<Factibilidad> ObtenerPorSolicitudIdAsync(int idSolicitud)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM factibilidades WHERE ID_Solicitud = @ID_Solicitud LIMIT 1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID_Solicitud", idSolicitud);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new Factibilidad
                                {
                                    ID_Factibilidades = (int)reader["ID_Factibilidades"],
                                    ID_Solicitud = reader["ID_Solicitud"] as int?,
                                    Fecha_Inspeccion = (DateTime)reader["Fecha_inspeccion"],
                                    // ... completar con las demás propiedades
                                };
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener factibilidad por solicitud ID: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> Suspender(int ID_Factibilidad)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE factibilidades SET Estado = 'Rechazado' WHERE ID_Factibilidades = @ID_Factibilidades";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@ID_Factibilidades", ID_Factibilidad);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }

                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }

        public async Task<bool> Activar(int ID_Factibilidad)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE factibilidades SET Estado = 'Autorizado' WHERE ID_Factibilidades = @ID_Factibilidades";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@ID_Factibilidades", ID_Factibilidad);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }

        public async Task<IEnumerable<Factibilidad>> ObtenerListadoAsync()
        {
            List<Factibilidad> listado = new List<Factibilidad>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM factibilidades";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Factibilidad factibilidad = new Factibilidad
                                {
                                    ID_Factibilidades = (int)reader["ID_Factibilidades"],
                                    ID_Solicitud = reader["ID_Solicitud"] as int?,
                                    Fecha_Inspeccion = (DateTime)reader["Fecha_inspeccion"],
                                    ID_Tipo_Verificado = reader["ID_tipo_verificado"] as int?,
                                    ID_Brigada = reader["ID_Brigada"] as int?,
                                    Visita = reader["Visita"] as DateTime?,
                                    Visitas_2 = reader["Visitas_2"] as DateTime?,
                                    ID_Diametro_Toma = reader["ID_Diametro_Toma"] as int?,
                                    Capacidad_Cisterna = reader["Capacidad_Cisterna"] as int?,
                                    Derivacion = reader["Derivacion"] as int?,
                                    Capacidad_Alberca = reader["Capacidad_Alberca"] as int?,
                                    Capacidad_Tinaco = reader["Capacidad_Tinaco"] as int?,
                                    Latitud_GPS = reader["Latitud_GPS"] as decimal?, // Cambiado a decimal
                                    Longitud_GPS = reader["Longitud_GPS"] as decimal?, // Cambiado a decimal
                                    Estado = reader["Estado"] as string,  // Cambiado a string
                                    ID_FuenteAbastecimiento = (int)reader["ID_FuenteAbastecimiento"],
                                    Observaciones = reader["Observaciones"] as string,
                                };


                                listado.Add(factibilidad);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de factibilidades: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<vfactibilidades>> ObtenerListadoAsyncv()
        {
            List<vfactibilidades> listado = new List<vfactibilidades>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vfactibilidades";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vfactibilidades factibilid = new vfactibilidades
                                {
                                    ID_Factibilidades = GetSafeInt(reader, "ID_Factibilidades"),
                                    ID_Solicitud = GetSafeInt(reader, "ID_Solicitud"),
                                    Fecha_Inspeccion = GetSafeDateTime(reader, "Fecha_Inspeccion"),
                                    ID_Tipo_Verificado = GetSafeInt(reader, "ID_Tipo_Verificado"),
                                    Descripcion = GetSafeString(reader, "Descripcion"),
                                    ID_Brigada = GetSafeInt(reader, "ID_Brigada"),
                                    NOMBRE = GetSafeString(reader, "NOMBRE"),
                                    Visita = GetSafeNullableDateTime(reader, "Visita"),
                                    Visitas_2 = GetSafeNullableDateTime(reader, "Visitas_2"),
                                    ID_Diametro_Toma = GetSafeInt(reader, "ID_Diametro_Toma"),
                                    Definicion = GetSafeString(reader, "Definicion"),
                                    Capacidad_Cisterna = GetSafeInt(reader, "Capacidad_Cisterna"),
                                    Derivacion = GetSafeInt(reader, "Derivacion"),
                                    Capacidad_Alberca = GetSafeInt(reader, "Capacidad_Alberca"),
                                    Capacidad_Tinaco = GetSafeInt(reader, "Capacidad_Tinaco"),
                                    Latitud_GPS = GetSafeDecimal(reader, "Latitud_GPS"),
                                    Longitud_GPS = GetSafeDecimal(reader, "Longitud_GPS"),
                                    Estado = GetSafeString(reader, "Estado"),
                                    ID_FuenteAbastecimiento = GetSafeInt(reader, "ID_FuenteAbastecimiento"),
                                    Fuente = GetSafeString(reader, "Fuente"),
                                    Observaciones = GetSafeString(reader, "Observaciones"),
                                };

                                listado.Add(factibilid);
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

        // Métodos auxiliares para manejo seguro de datos
        private int GetSafeInt(MySqlDataReader reader, string columnName)
        {
            return reader[columnName] != DBNull.Value ? Convert.ToInt32(reader[columnName]) : 0;
        }

        private decimal GetSafeDecimal(MySqlDataReader reader, string columnName)
        {
            return reader[columnName] != DBNull.Value ? Convert.ToDecimal(reader[columnName]) : 0;
        }

        private string GetSafeString(MySqlDataReader reader, string columnName)
        {
            return reader[columnName] != DBNull.Value ? Convert.ToString(reader[columnName]) : string.Empty;
        }

        private DateTime GetSafeDateTime(MySqlDataReader reader, string columnName)
        {
            return reader[columnName] != DBNull.Value ? Convert.ToDateTime(reader[columnName]) : DateTime.MinValue;
        }

        private DateTime? GetSafeNullableDateTime(MySqlDataReader reader, string columnName)
        {
            return reader[columnName] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader[columnName]) : null;
        }


        public async Task<Factibilidad> ObtenerDetalleAsync(int ID_Factibilidad)
        {
            Factibilidad factibilidaddetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM factibilidades WHERE ID_Factibilidades = @ID_Factibilidades";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID_Factibilidades", ID_Factibilidad);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                factibilidaddetalle = new Factibilidad
                                {
                                    ID_Factibilidades = reader.GetIntOrDefault("ID_Factibilidades"),
                                    ID_Solicitud = reader.GetIntOrDefault("ID_Solicitud"),

                                    // Si Fecha_Inspeccion puede ser NULL en BD, que el modelo sea DateTime?
                                    // y usa el helper nullable. Si NO puede ser NULL, usa GetDateTimeOrDefault.
                                    Fecha_Inspeccion = reader.GetNullableDateTime("Fecha_inspeccion"), // <-- DateTime?

                                    ID_Tipo_Verificado = reader.GetIntOrDefault("ID_tipo_verificado"),
                                    ID_Brigada = reader.GetIntOrDefault("ID_Brigada"),

                                    Visita = reader.GetNullableDateTime("Visita"),
                                    Visitas_2 = reader.GetNullableDateTime("Visitas_2"),

                                    ID_Diametro_Toma = reader.GetNullableInt("ID_Diametro_Toma"),
                                    Capacidad_Cisterna = reader.GetNullableInt("Capacidad_Cisterna"),
                                    Derivacion = reader.GetNullableInt("Derivacion"),
                                    Capacidad_Alberca = reader.GetNullableInt("Capacidad_Alberca"),
                                    Capacidad_Tinaco = reader.GetNullableInt("Capacidad_Tinaco"),

                                    Latitud_GPS = reader.GetNullableDecimal("Latitud_GPS"),
                                    Longitud_GPS = reader.GetNullableDecimal("Longitud_GPS"),

                                    Estado = reader.GetStringOrEmpty("Estado"),

                                    // Si es obligatoria, usa GetIntOrDefault; si puede venir null, mantén int? en el modelo.
                                    ID_FuenteAbastecimiento = reader.GetNullableInt("ID_FuenteAbastecimiento"),

                                    Observaciones = reader.GetStringOrEmpty("Observaciones")
                                };
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de la solicitud: {ex.Message}");
            }

            return factibilidaddetalle;
        }


        public async Task CrearAsync(Factibilidad factibilidad)
        {
            try
            {
                // Validar que no exista ya una factibilidad para esta solicitud
                bool existeFactibilidad = await ExisteFactibilidadParaSolicitud(factibilidad.ID_Solicitud.Value);
                Console.WriteLine($"DEBUG: Validando factibilidad para solicitud {factibilidad.ID_Solicitud}. Existe: {existeFactibilidad}");

                if (existeFactibilidad)
                {
                    throw new InvalidOperationException($"Ya existe una factibilidad para la solicitud {factibilidad.ID_Solicitud}. No se puede crear otra.");
                }

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = @"INSERT INTO factibilidades (ID_Solicitud, Fecha_inspeccion, ID_tipo_verificado,  ID_Brigada,  Visita, Visitas_2, ID_Diametro_Toma,  Capacidad_Cisterna, Derivacion, Capacidad_Alberca, Capacidad_Tinaco, Latitud_GPS, Longitud_GPS, Estado, ID_FuenteAbastecimiento, Observaciones) 
                                   VALUES (@ID_Solicitud, @Fecha_inspeccion, @ID_tipo_verificado, @ID_Brigada,  @Visita, @Visitas_2, @ID_Diametro_Toma,  @Capacidad_Cisterna, @Derivacion, @Capacidad_Alberca, @Capacidad_Tinaco, @Latitud_GPS, @Longitud_GPS, @Estado, @ID_FuenteAbastecimiento, @Observaciones)";


                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@ID_Solicitud", factibilidad.ID_Solicitud);

                        insertCommand.Parameters.AddWithValue("@Fecha_inspeccion", factibilidad.Fecha_Inspeccion);
                        insertCommand.Parameters.AddWithValue("@ID_tipo_verificado", factibilidad.ID_Tipo_Verificado);

                        insertCommand.Parameters.AddWithValue("@ID_Brigada", factibilidad.ID_Brigada);

                        insertCommand.Parameters.AddWithValue("@Visita", factibilidad.Visita);
                        insertCommand.Parameters.AddWithValue("@Visitas_2", factibilidad.Visitas_2);
                        insertCommand.Parameters.AddWithValue("@ID_Diametro_Toma", factibilidad.ID_Diametro_Toma);

                        insertCommand.Parameters.AddWithValue("@Capacidad_Cisterna", factibilidad.Capacidad_Cisterna);
                        insertCommand.Parameters.AddWithValue("@Derivacion", factibilidad.Derivacion);
                        insertCommand.Parameters.AddWithValue("@Capacidad_Alberca", factibilidad.Capacidad_Alberca);
                        insertCommand.Parameters.AddWithValue("@Capacidad_Tinaco", factibilidad.Capacidad_Tinaco);

                        insertCommand.Parameters.AddWithValue("@Latitud_GPS", factibilidad.Latitud_GPS);
                        insertCommand.Parameters.AddWithValue("@Longitud_GPS", factibilidad.Longitud_GPS);

                        insertCommand.Parameters.AddWithValue("@Estado", factibilidad.Estado);
                        insertCommand.Parameters.AddWithValue("@ID_FuenteAbastecimiento", factibilidad.ID_FuenteAbastecimiento);
                        insertCommand.Parameters.AddWithValue("@Observaciones", factibilidad.Observaciones);

                        await insertCommand.ExecuteNonQueryAsync();
                        Console.WriteLine($"DEBUG: Factibilidad creada exitosamente para solicitud {factibilidad.ID_Solicitud}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear factibilidad: {ex.Message}");
                throw;
            }
        }


        public async Task ModificarAsync(Factibilidad factibilidad)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE factibilidades SET 
                                   ID_Solicitud = @ID_Solicitud, 
                                   Fecha_Inspeccion = @Fecha_Inspeccion, 
                                   ID_Tipo_Verificado = @ID_Tipo_Verificado, 
                                   ID_Brigada = @ID_Brigada, 
                                   Visita = @Visita, 
                                   Visitas_2 = @Visitas_2, 
                                   ID_Diametro_Toma = @ID_Diametro_Toma,   
                                   Capacidad_Cisterna = @Capacidad_Cisterna, 
                                   Derivacion = @Derivacion, 
                                   Capacidad_Alberca = @Capacidad_Alberca, 
                                   Capacidad_Tinaco = @Capacidad_Tinaco, 
                                   Latitud_GPS = @Latitud_GPS, 
                                   Longitud_GPS = @Longitud_GPS,
                                   Estado = @Estado,
                                   ID_FuenteAbastecimiento = @ID_FuenteAbastecimiento,
                                   Observaciones = @Observaciones


                               WHERE ID_Factibilidades = @ID_Factibilidades";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@ID_Factibilidades", factibilidad.ID_Factibilidades);
                        updateCommand.Parameters.AddWithValue("@ID_Solicitud", factibilidad.ID_Solicitud);
                        updateCommand.Parameters.AddWithValue("@Fecha_Inspeccion", factibilidad.Fecha_Inspeccion);
                        updateCommand.Parameters.AddWithValue("@ID_Tipo_Verificado", factibilidad.ID_Tipo_Verificado);
                        updateCommand.Parameters.AddWithValue("@ID_Brigada", factibilidad.ID_Brigada);
                        updateCommand.Parameters.AddWithValue("@Visita", factibilidad.Visita);
                        updateCommand.Parameters.AddWithValue("@Visitas_2", factibilidad.Visitas_2);
                        updateCommand.Parameters.AddWithValue("@ID_Diametro_Toma", factibilidad.ID_Diametro_Toma);
                        updateCommand.Parameters.AddWithValue("@Capacidad_Cisterna", factibilidad.Capacidad_Cisterna);
                        updateCommand.Parameters.AddWithValue("@Derivacion", factibilidad.Derivacion);
                        updateCommand.Parameters.AddWithValue("@Capacidad_Alberca", factibilidad.Capacidad_Alberca);
                        updateCommand.Parameters.AddWithValue("@Capacidad_Tinaco", factibilidad.Capacidad_Tinaco);
                        updateCommand.Parameters.AddWithValue("@Latitud_GPS", factibilidad.Latitud_GPS);
                        updateCommand.Parameters.AddWithValue("@Longitud_GPS", factibilidad.Longitud_GPS);
                        updateCommand.Parameters.AddWithValue("@Estado", factibilidad.Estado);
                        updateCommand.Parameters.AddWithValue("@ID_FuenteAbastecimiento", factibilidad.ID_FuenteAbastecimiento);
                        updateCommand.Parameters.AddWithValue("@Observaciones", factibilidad.Observaciones);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar factibilidad: {ex.Message}");
            }
        }
        public async Task EliminarAsync(int ID_Factibilidad)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string deleteQuery = "DELETE FROM factibilidades WHERE ID_Factibilidad = @ID_Factibilidad";

                using var deleteCommand = new MySqlCommand(deleteQuery, connection);
                deleteCommand.Parameters.AddWithValue("@ID_Factibilidad", ID_Factibilidad);
                await deleteCommand.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar la factibilidad: {ex.Message}");
            }
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerCombofactibilidadesAsync(int ID_Factibilidad)
        {
            List<SelectListItem> listado = new List<SelectListItem>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT ID_Factibilidades, ID_Solicitud FROM factibilidades";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem
                                {
                                    Value = reader["ID_Factibilidades"].ToString(),
                                    Text = reader["ID_Solicitud"].ToString(),
                                    Selected = (int)reader["ID_Factibilidades"] == ID_Factibilidad
                                };

                                listado.Add(option);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener combo de solicitudes: {ex.Message}");
            }

            return listado;
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Factibilidad> factibilidad, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Solicitudes");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:G1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Solicitudes";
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
                    worksheet.Cells[5, 2].Value = "Numero de solicitud";
                    worksheet.Cells[5, 3].Value = "Fecha inspeccion";
                    worksheet.Cells[5, 4].Value = "Tipo verificado";
                    worksheet.Cells[5, 5].Value = "Estado";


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

                    // Rellenar la hoja de trabajo con los datos de las solicitudes
                    int row = 6;
                    foreach (var solicitud in factibilidad)
                    {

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
                throw new Exception("Error al generar el catálogo de solicitudes en Excel", ex);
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

        public async Task<List<vfactibilidades>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal)
        {

            List<vfactibilidades> listado = new List<vfactibilidades>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vfactibilidades where fecha_inspeccion>=@fechainicio and fecha_inspeccion<=@fechafinal";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@fechainicio", fechainicio);
                        selectCommand.Parameters.AddWithValue("@fechafinal", fechafinal);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vfactibilidades Factibilidad = new vfactibilidades
                                {

                                    ID_Factibilidades = (int)reader["ID_Factibilidades"],
                                    ID_Solicitud = (int)reader["ID_Solicitud"],
                                    Fecha_Inspeccion = (DateTime)reader["Fecha_Inspeccion"],
                                    Descripcion = reader["Descripcion"] as string,
                                    NOMBRE = reader["NOMBRE"] as string,
                                    Visita = (DateTime)reader["Visita"],
                                    Visitas_2 = (DateTime)reader["Visitas_2"],
                                    Definicion = reader["Definicion"] as string,
                                    Capacidad_Cisterna = (int)reader["Capacidad_Cisterna"],
                                    Derivacion = (int)reader["Derivacion"],
                                    Capacidad_Alberca = (int)reader["Capacidad_Alberca"],
                                    Capacidad_Tinaco = (int)reader["Capacidad_Tinaco"],
                                    Latitud_GPS = (decimal)reader["Latitud_GPS"],
                                    Longitud_GPS = (decimal)reader["Longitud_GPS"],
                                    Estado = reader["Estado"] as string,
                                    //Fuente = reader["Descripcion"] as string,
                                    Fuente = (string)reader["Fuente"],
                                    Observaciones = reader["Observaciones"] as string,


                                };

                                listado.Add(Factibilidad);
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

        public async Task<List<vfactibilidades>> ObtenerListadovfechasyestado(DateTime fechainicio, DateTime fechafinal, string estado)
        {

            List<vfactibilidades> listado = new List<vfactibilidades>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vfactibilidades where Fecha_Inspeccion>=@fechainicio and Fecha_Inspeccion<=@fechafinal and Estado=@Estado";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@fechainicio", fechainicio);
                        selectCommand.Parameters.AddWithValue("@fechafinal", fechafinal);
                        selectCommand.Parameters.AddWithValue("@Estado", estado);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vfactibilidades Factibilidad = new vfactibilidades
                                {

                                    ID_Factibilidades = (int)reader["ID_Factibilidades"],
                                    ID_Solicitud = (int)reader["ID_Solicitud"],
                                    Fecha_Inspeccion = (DateTime)reader["Fecha_Inspeccion"],
                                    Descripcion = reader["Descripcion"] as string,
                                    NOMBRE = reader["NOMBRE"] as string,
                                    Visita = (DateTime)reader["Visita"],
                                    Visitas_2 = (DateTime)reader["Visitas_2"],
                                    Definicion = reader["Definicion"] as string,
                                    Capacidad_Cisterna = (int)reader["Capacidad_Cisterna"],
                                    Derivacion = (int)reader["Derivacion"],
                                    Capacidad_Alberca = (int)reader["Capacidad_Alberca"],
                                    Capacidad_Tinaco = (int)reader["Capacidad_Tinaco"],
                                    Latitud_GPS = (decimal)reader["Latitud_GPS"],
                                    Longitud_GPS = (decimal)reader["Longitud_GPS"],
                                    Estado = reader["Estado"] as string,
                                    //Fuente = reader["Descripcion"] as string,
                                    Fuente = (string)reader["Fuente"],
                                    Observaciones = reader["Observaciones"] as string,


                                };

                                listado.Add(Factibilidad);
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