using AQUA_CORE.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.IO;

namespace AQUA_CORE.Servicios
{
    public interface IRepositoriofuenteAbastecimiento
    {
        Task CrearAsync(fuenteAbastecimiento fuenteAbastecimiento);
        Task<IEnumerable<fuenteAbastecimiento>> ObtenerListado();
        Task<IEnumerable<SelectListItem>> ObtenerCombo(int idSeleccionado);
        Task ModificarAsync(fuenteAbastecimiento fuenteAbastecimiento);
        Task<fuenteAbastecimiento> ObtenerDetalleAsync(string idFuenteAbastecimiento);
        Task EliminarAsync(int idFuenteAbastecimiento);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
        Task<byte[]> GenerarCatalogoExcelAsync(IEnumerable<fuenteAbastecimiento> fuentes, string nombreEmpresa);
        Task<fuenteAbastecimiento> ObtenerDetalleAsynci(int idFuenteAbastecimiento);
    }

    public class RepositoriofuenteAbastecimiento : IRepositoriofuenteAbastecimiento
    {
        private readonly string connectionString;

        public RepositoriofuenteAbastecimiento(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<fuenteAbastecimiento>> ObtenerListado()
        {
            var listado = new List<fuenteAbastecimiento>();

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                const string selectQuery = @"SELECT id, nombre, concesion, fechacreacion, volumen, medida, 
                                                    Flujovolumen, medidaflujo, Estatus
                                             FROM fuenteabastecimiento";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                using var reader = await selectCommand.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    listado.Add(new fuenteAbastecimiento
                    {
                        id = reader.GetInt32(reader.GetOrdinal("id")),
                        nombre = reader["nombre"]?.ToString(),
                        concesion = reader["concesion"]?.ToString(),
                        fechacreacion = reader.GetDateTime(reader.GetOrdinal("fechacreacion")),
                        volumen = reader.GetInt32(reader.GetOrdinal("volumen")),
                        medida = reader["medida"]?.ToString(),
                        Flujovolumen = reader.GetDecimal(reader.GetOrdinal("Flujovolumen")),
                        medidaflujo = reader["medidaflujo"]?.ToString(),
                        Estatus = reader["Estatus"]?.ToString(),
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de fuentes: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerCombo(int idSeleccionado)
        {
            var listado = new List<SelectListItem>();

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                const string selectQuery = @"SELECT id, nombre FROM fuenteabastecimiento ORDER BY nombre";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                using var reader = await selectCommand.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var id = reader.GetInt32(reader.GetOrdinal("id"));
                    listado.Add(new SelectListItem
                    {
                        Value = id.ToString(),
                        Text = reader["nombre"]?.ToString(),
                        Selected = id == idSeleccionado
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener combo: {ex.Message}");
            }

            return listado;
        }

        public async Task CrearAsync(fuenteAbastecimiento fuenteAbastecimiento)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                const string insertQuery = @"INSERT INTO fuenteabastecimiento(nombre, concesion, fechacreacion, volumen, medida, Flujovolumen, medidaflujo, Estatus)VALUES(@nombre, @concesion, @fechacreacion, @volumen, @medida, @Flujovolumen, @medidaflujo, @Estatus)";

                using var insertCommand = new MySqlCommand(insertQuery, connection);
                insertCommand.Parameters.AddWithValue("@nombre", fuenteAbastecimiento.nombre);
                insertCommand.Parameters.AddWithValue("@concesion", fuenteAbastecimiento.concesion);
                insertCommand.Parameters.AddWithValue("@fechacreacion", fuenteAbastecimiento.fechacreacion);
                insertCommand.Parameters.AddWithValue("@volumen", fuenteAbastecimiento.volumen);
                insertCommand.Parameters.AddWithValue("@medida", fuenteAbastecimiento.medida);
                insertCommand.Parameters.AddWithValue("@Flujovolumen", fuenteAbastecimiento.Flujovolumen);
                insertCommand.Parameters.AddWithValue("@medidaflujo", fuenteAbastecimiento.medidaflujo);
                insertCommand.Parameters.AddWithValue("@Estatus", fuenteAbastecimiento.Estatus);

                await insertCommand.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear fuente: {ex.Message}");
                throw;
            }
        }

        public async Task ModificarAsync(fuenteAbastecimiento fuenteAbastecimiento)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                // FIX: se eliminó columna inexistente y se corrigió WHERE por id
                const string updateQuery = @"
UPDATE fuenteabastecimiento
SET nombre = @nombre,
    concesion = @concesion,
    fechacreacion = @fechacreacion,
    volumen = @volumen,
    medida = @medida,
    Flujovolumen = @Flujovolumen,
    medidaflujo = @medidaflujo,
    Estatus = @Estatus
WHERE id = @id;";

                using var updateCommand = new MySqlCommand(updateQuery, connection);
                updateCommand.Parameters.AddWithValue("@id", fuenteAbastecimiento.id);
                updateCommand.Parameters.AddWithValue("@nombre", fuenteAbastecimiento.nombre);
                updateCommand.Parameters.AddWithValue("@concesion", fuenteAbastecimiento.concesion);
                updateCommand.Parameters.AddWithValue("@fechacreacion", fuenteAbastecimiento.fechacreacion);
                updateCommand.Parameters.AddWithValue("@volumen", fuenteAbastecimiento.volumen);
                updateCommand.Parameters.AddWithValue("@medida", fuenteAbastecimiento.medida);
                updateCommand.Parameters.AddWithValue("@Flujovolumen", fuenteAbastecimiento.Flujovolumen);
                updateCommand.Parameters.AddWithValue("@medidaflujo", fuenteAbastecimiento.medidaflujo);
                updateCommand.Parameters.AddWithValue("@Estatus", fuenteAbastecimiento.Estatus);

                await updateCommand.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar fuente: {ex.Message}");
                throw;
            }
        }

        public async Task EliminarAsync(int idfuenteAbastecimiento)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                const string deleteQuery = @"DELETE FROM fuenteabastecimiento WHERE id = @id";

                using var deleteCommand = new MySqlCommand(deleteQuery, connection);
                deleteCommand.Parameters.AddWithValue("@id", idfuenteAbastecimiento);
                await deleteCommand.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar fuente: {ex.Message}");
                throw;
            }
        }

        // Mantengo tu firma: string idFuenteAbastecimiento
        public async Task<fuenteAbastecimiento> ObtenerDetalleAsync(string idfuenteAbastecimiento)
        {
            fuenteAbastecimiento fuenteDetalle = null;

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                const string selectQuery = @"
SELECT id, nombre, concesion, fechacreacion, volumen, medida, Flujovolumen, medidaflujo, Estatus
FROM fuenteabastecimiento
WHERE id = @id";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                // Si es numérico, lo pasamos como Int32; si no, como string (MySQL puede castear si aplica)
                if (int.TryParse(idfuenteAbastecimiento, out var idParsed))
                    selectCommand.Parameters.Add("@id", MySqlDbType.Int32).Value = idParsed;
                else
                    selectCommand.Parameters.AddWithValue("@id", idfuenteAbastecimiento);

                using var reader = await selectCommand.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    fuenteDetalle = new fuenteAbastecimiento
                    {
                        id = reader.GetInt32(reader.GetOrdinal("id")),
                        nombre = reader["nombre"]?.ToString(),
                        concesion = reader["concesion"]?.ToString(),
                        fechacreacion = reader.GetDateTime(reader.GetOrdinal("fechacreacion")),
                        volumen = reader.GetInt32(reader.GetOrdinal("volumen")),
                        medida = reader["medida"]?.ToString(),
                        Flujovolumen = reader.GetDecimal(reader.GetOrdinal("Flujovolumen")),
                        medidaflujo = reader["medidaflujo"]?.ToString(),
                        Estatus = reader["Estatus"]?.ToString(),
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de fuente: {ex.Message}");
            }

            return fuenteDetalle;
        }

        // Tu overload por int
        public async Task<fuenteAbastecimiento> ObtenerDetalleAsynci(int idfuenteAbastecimiento)
        {
            fuenteAbastecimiento fuenteDetalle = null;

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                const string selectQuery = @"
SELECT id, nombre, concesion, fechacreacion, volumen, medida, Flujovolumen, medidaflujo, Estatus
FROM fuenteabastecimiento
WHERE id = @id";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                selectCommand.Parameters.AddWithValue("@id", idfuenteAbastecimiento);

                using var reader = await selectCommand.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    fuenteDetalle = new fuenteAbastecimiento
                    {
                        id = reader.GetInt32(reader.GetOrdinal("id")),
                        nombre = reader["nombre"]?.ToString(),
                        concesion = reader["concesion"]?.ToString(),
                        fechacreacion = reader.GetDateTime(reader.GetOrdinal("fechacreacion")),
                        volumen = reader.GetInt32(reader.GetOrdinal("volumen")),
                        medida = reader["medida"]?.ToString(),
                        Flujovolumen = reader.GetDecimal(reader.GetOrdinal("Flujovolumen")),
                        medidaflujo = reader["medidaflujo"]?.ToString(),
                        Estatus = reader["Estatus"]?.ToString(),
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de fuente: {ex.Message}");
            }

            return fuenteDetalle;
        }

        public async Task<byte[]> ObtenerLogotipoEmpresaAsync()
        {
            byte[] logotipo = null;

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                const string selectQuery = @"SELECT Logo_Empresa FROM empresa LIMIT 1";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                using var reader = await selectCommand.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    logotipo = reader["Logo_Empresa"] as byte[];
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el logotipo de la empresa: {ex.Message}");
            }

            return logotipo ?? Array.Empty<byte>();
        }

        public async Task<string> ObtenerNombreEmpresaAsync()
        {
            string nombreEmpresa = null;

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                const string selectQuery = @"SELECT Nombre_Empresa FROM empresa LIMIT 1";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                using var reader = await selectCommand.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    nombreEmpresa = reader["Nombre_Empresa"]?.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el nombre de la empresa: {ex.Message}");
            }

            return nombreEmpresa ?? string.Empty;
        }

        public Task<byte[]> GenerarCatalogoExcelAsync(IEnumerable<fuenteAbastecimiento> fuentes, string nombreEmpresa)
        {
            // Si no deseas implementar por ahora:
            throw new NotImplementedException();

            // Si lo quieres implementado, dímelo y te pego la versión con ClosedXML aquí mismo.
        }
    }
}
