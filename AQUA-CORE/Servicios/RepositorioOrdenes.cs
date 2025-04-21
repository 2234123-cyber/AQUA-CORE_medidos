using MySqlConnector;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using System;
using AQUA_CORE.Models;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using AQUA_CORE.Models.solicitudes;
using System;
using System.Data;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Text;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioOrdenes
    {
        Task CrearAsync(Ordenestrabajo ordenestrabajo);
        Task<IEnumerable<Ordenestrabajo>> ObtenerListado();
        Task<IEnumerable<vordenestrabajo>> ObtenerListadov();
        Task<IEnumerable<vordenestrabajo>> ObtenerListadovPorFechas(DateTime fechaInicio, DateTime fechaFin);
        Task<IEnumerable<vordenestrabajo>> FiltrarOrdenes(OrdenesFiltroViewModel filtro);

        Task<Ordenestrabajo> ObtenerDetalleAsync(int id);
        Task ModificarAsync(Ordenestrabajo orden);
        Task EditarResultado(Ordenestrabajo orden);
        Task EliminarAsync(int id);
        Task<IEnumerable<SelectListItem>> ObtenerComboOrdenesAsync(int id);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Solicitud> solicitudes, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
        Task<bool> Suspender(int id);

        Task<bool> Activar(int id);
        
    }

    public class RepositorioOrdenes : IRepositorioOrdenes
    {
        private readonly string connectionString;

        public RepositorioOrdenes(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<bool> Suspender(int id)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE ordenestrabajo SET Status = 'Cancelado' WHERE id = @id";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@id", id);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }

                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }

        public async Task<bool> Activar(int id)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE ordenestrabajo SET Status = 'Aceptado' WHERE id = @id";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@id", id);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }



        public async Task<IEnumerable<Ordenestrabajo>> ObtenerListado()
        {
            List<Ordenestrabajo> listado = new List<Ordenestrabajo>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM ordenestrabajo";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var orden = new Ordenestrabajo
                                {
                                    id = (int)reader["id"],
                                    NoOrden = (int)reader["NoOrden"],
                                    Nombree = reader["Nombre"] as string,
                                    Direccion = reader["Direccion"] as string,
                                    Cuenta = (int)reader["Cuenta"],
                                    Colonia = reader["Colonia"] as string,
                                    Comunidad = reader["Comunidad"] as string,
                                    Municipio = reader["Municipio"] as string,
                                    id_brigada = (int)reader["id_brigada"],
                                    Tarea = reader["Tarea"] as string,
                                    idProblema = (int)reader["idProblema"],
                                    id_fuente = (int)reader["id_fuente"],
                                    id_ubmedidor = (int)reader["id_ubmedidor"],
                                    id_materialcalle = (int)reader["id_materialcalle"],
                                    id_materialbanqueta = (int)reader["id_materialbanqueta"],
                                    id_materialtoma = (int)reader["id_materialtoma"],
                                    id_departamento = (int)reader["id_departamento"],
                                    id_marcamedidor = (int)reader["id_marcamedidor"],
                                    ultFechapago = reader["ultFechapago"] as string,
                                    MontodeudaActual = reader["MontodeudaActual"] != DBNull.Value ? (decimal)reader["MontodeudaActual"] : 0m, // Asegúrate de tratarlo como decimal
                                    Resultado = reader["Resultado"] as string,
                                    Observacion = reader["Observacion"] as string,
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaEjecucion = (DateTime)reader["FechaEjecucion"],
                                    Esfactibilidad = Convert.ToBoolean((ulong)reader["Esfactibilidad"]),
                                    Status = reader["Status"] as string,
                                    Atendio = reader["Atendio"] as string,
                                };

                                listado.Add(orden);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de órdenes: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<vordenestrabajo>> ObtenerListadov()
        {
            var listado = new List<vordenestrabajo>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM vordenestrabajo order by Fecha desc limit 200";

                    using (var command = new MySqlCommand(selectQuery, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var orden = new vordenestrabajo
                            {
                                id = Convert.ToInt32(reader["id"]),
                                NoOrden = Convert.ToInt32(reader["NoOrden"]),
                                Nombree = reader["Nombre"] as string,
                                Direccion = reader["Direccion"] as string,
                                Cuenta = Convert.ToInt32(reader["Cuenta"]),
                                Colonia = reader["Colonia"] as string,
                                Comunidad = reader["Comunidad"] as string,
                                Municipio = reader["Municipio"] as string,
                                id_brigada = reader["id_brigada"] != DBNull.Value ? Convert.ToInt32(reader["id_brigada"]) : 0,
                                Tarea = reader["Tarea"] as string,
                                idProblema = reader["idProblema"] != DBNull.Value ? Convert.ToInt32(reader["idProblema"]) : 0,
                                id_fuente = reader["id_fuente"] != DBNull.Value ? Convert.ToInt32(reader["id_fuente"]) : 0,
                                id_ubmedidor = reader["id_ubmedidor"] != DBNull.Value ? Convert.ToInt32(reader["id_ubmedidor"]) : 0,
                                id_materialcalle = reader["id_materialcalle"] != DBNull.Value ? Convert.ToInt32(reader["id_materialcalle"]) : 0,
                                id_materialbanqueta = reader["id_materialbanqueta"] != DBNull.Value ? Convert.ToInt32(reader["id_materialbanqueta"]) : 0,
                                id_materialtoma = reader["id_materialtoma"] != DBNull.Value ? Convert.ToInt32(reader["id_materialtoma"]) : 0,
                                id_departamento = reader["id_departamento"] != DBNull.Value ? Convert.ToInt32(reader["id_departamento"]) : 0,
                                id_marcamedidor = reader["id_marcamedidor"] != DBNull.Value ? Convert.ToInt32(reader["id_marcamedidor"]) : 0,
                                ultFechapago = reader["ultFechapago"] != DBNull.Value ? Convert.ToDateTime(reader["ultFechapago"]).ToString("yyyy-MM-dd") : "",
                                MontodeudaActual = reader["MontodeudaActual"] != DBNull.Value ? Convert.ToDecimal(reader["MontodeudaActual"]) : 0,
                                Resultado = reader["Resultado"] as string,
                                Observacion = reader["Observacion"] as string,
                                Fecha = reader["Fecha"] != DBNull.Value ? (DateTime)reader["Fecha"] : default,
                                FechaEjecucion = reader["FechaEjecucion"] != DBNull.Value ? (DateTime)reader["FechaEjecucion"] : default,
                                Esfactibilidad = reader["Esfactibilidad"] != DBNull.Value ? Convert.ToBoolean(reader["Esfactibilidad"]) : false,
                                Status = reader["Status"] as string,
                                Banqueta = reader["Banqueta"] as string,
                                Toma = reader["Toma"] as string,
                                Departamento = reader["Departamento"] as string,
                                Clave_Departamento = reader["Clave_Departamento"] as string
                            };

                            listado.Add(orden);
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

        public async Task<IEnumerable<vordenestrabajo>> ObtenerListadovPorFechas(DateTime fechaInicio, DateTime fechaFin)
        {
            var listado = new List<vordenestrabajo>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = @"SELECT * FROM vordenestrabajo 
                                   WHERE Fecha BETWEEN @fechaInicio AND @fechaFin";

                    using (var command = new MySqlCommand(selectQuery, connection))
                    {
                        command.Parameters.AddWithValue("@fechaInicio", fechaInicio.Date);
                        command.Parameters.AddWithValue("@fechaFin", fechaFin.Date);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var orden = new vordenestrabajo
                                {
                                    id = Convert.ToInt32(reader["id"]),
                                    NoOrden = Convert.ToInt32(reader["NoOrden"]),
                                    Nombree = reader["Nombre"] as string,
                                    Direccion = reader["Direccion"] as string,
                                    Cuenta = Convert.ToInt32(reader["Cuenta"]),
                                    Colonia = reader["Colonia"] as string,
                                    Comunidad = reader["Comunidad"] as string,
                                    Municipio = reader["Municipio"] as string,
                                    id_brigada = reader["id_brigada"] != DBNull.Value ? Convert.ToInt32(reader["id_brigada"]) : 0,
                                    Tarea = reader["Tarea"] as string,
                                    idProblema = reader["idProblema"] != DBNull.Value ? Convert.ToInt32(reader["idProblema"]) : 0,
                                    id_fuente = reader["id_fuente"] != DBNull.Value ? Convert.ToInt32(reader["id_fuente"]) : 0,
                                    id_ubmedidor = reader["id_ubmedidor"] != DBNull.Value ? Convert.ToInt32(reader["id_ubmedidor"]) : 0,
                                    id_materialcalle = reader["id_materialcalle"] != DBNull.Value ? Convert.ToInt32(reader["id_materialcalle"]) : 0,
                                    id_materialbanqueta = reader["id_materialbanqueta"] != DBNull.Value ? Convert.ToInt32(reader["id_materialbanqueta"]) : 0,
                                    id_materialtoma = reader["id_materialtoma"] != DBNull.Value ? Convert.ToInt32(reader["id_materialtoma"]) : 0,
                                    id_departamento = reader["id_departamento"] != DBNull.Value ? Convert.ToInt32(reader["id_departamento"]) : 0,
                                    id_marcamedidor = reader["id_marcamedidor"] != DBNull.Value ? Convert.ToInt32(reader["id_marcamedidor"]) : 0,
                                    ultFechapago = reader["ultFechapago"] != DBNull.Value ? Convert.ToDateTime(reader["ultFechapago"]).ToString("yyyy-MM-dd") : "",
                                    MontodeudaActual = reader["MontodeudaActual"] != DBNull.Value ? Convert.ToDecimal(reader["MontodeudaActual"]) : 0,
                                    Resultado = reader["Resultado"] as string,
                                    Observacion = reader["Observacion"] as string,
                                    Fecha = reader["Fecha"] != DBNull.Value ? (DateTime)reader["Fecha"] : default,
                                    FechaEjecucion = reader["FechaEjecucion"] != DBNull.Value ? (DateTime)reader["FechaEjecucion"] : default,
                                    Esfactibilidad = reader["Esfactibilidad"] != DBNull.Value ? Convert.ToBoolean(reader["Esfactibilidad"]) : false,
                                    Status = reader["Status"] as string,
                                    Banqueta = reader["Banqueta"] as string,
                                    Toma = reader["Toma"] as string,
                                    Departamento = reader["Departamento"] as string,
                                    Clave_Departamento = reader["Clave_Departamento"] as string
                                };

                                listado.Add(orden);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado por fechas: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<vordenestrabajo>> FiltrarOrdenes(OrdenesFiltroViewModel filtro)
        {
            var listado = new List<vordenestrabajo>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var query = new StringBuilder("SELECT * FROM vordenestrabajo WHERE 1=1");

                    if (filtro.NoOrden.HasValue)
                        query.Append(" AND NoOrden = @NoOrden");

                    if (filtro.id_brigada.HasValue)
                        query.Append(" AND id_brigada = @id_brigada");

                    if (filtro.idProblema.HasValue)
                        query.Append(" AND idProblema = @idProblema");


                    if (filtro.id_automovil.HasValue)
                        query.Append(" AND id_automovil = @idAutomovil");

                    if (filtro.id_departamento.HasValue)
                        query.Append(" AND id_departamento = @id_departamento");

                    if (!string.IsNullOrEmpty(filtro.Status))
                        query.Append(" AND Status = @Status");

                    if (filtro.FechaInicio.HasValue && filtro.FechaFin.HasValue)
                        query.Append(" AND Fecha BETWEEN @FechaInicio AND @FechaFin");

                    using (var command = new MySqlCommand(query.ToString(), connection))
                    {
                        if (filtro.NoOrden.HasValue)
                            command.Parameters.AddWithValue("@NoOrden", filtro.NoOrden);



                        if (filtro.id_brigada.HasValue)
                            command.Parameters.AddWithValue("@id_brigada", filtro.id_brigada);

                        if (filtro.idProblema.HasValue)
                            command.Parameters.AddWithValue("@idProblema", filtro.idProblema);

                        if (filtro.id_automovil.HasValue)
                            command.Parameters.AddWithValue("@idAutomovil", filtro.id_automovil);

                        if (filtro.id_departamento.HasValue)
                            command.Parameters.AddWithValue("@id_departamento", filtro.id_departamento);

                        if (!string.IsNullOrEmpty(filtro.Status))
                            command.Parameters.AddWithValue("@Status", filtro.Status);

                        if (filtro.FechaInicio.HasValue && filtro.FechaFin.HasValue)
                        {
                            command.Parameters.AddWithValue("@FechaInicio", filtro.FechaInicio.Value.Date);
                            command.Parameters.AddWithValue("@FechaFin", filtro.FechaFin.Value.Date);
                        }

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var orden = new vordenestrabajo
                                {
                                    id = Convert.ToInt32(reader["id"]),
                                    NoOrden = Convert.ToInt32(reader["NoOrden"]),
                                    Nombree = reader["Nombre"] as string,
                                    Direccion = reader["Direccion"] as string,
                                    Cuenta = Convert.ToInt32(reader["Cuenta"]),
                                    Colonia = reader["Colonia"] as string,
                                    Comunidad = reader["Comunidad"] as string,
                                    Municipio = reader["Municipio"] as string,
                                    id_brigada = reader["id_brigada"] != DBNull.Value ? Convert.ToInt32(reader["id_brigada"]) : 0,
                                    Tarea = reader["Tarea"] as string,
                                    idProblema = reader["idProblema"] != DBNull.Value ? Convert.ToInt32(reader["idProblema"]) : 0,
                                    id_fuente = reader["id_fuente"] != DBNull.Value ? Convert.ToInt32(reader["id_fuente"]) : 0,
                                    id_ubmedidor = reader["id_ubmedidor"] != DBNull.Value ? Convert.ToInt32(reader["id_ubmedidor"]) : 0,
                                    id_materialcalle = reader["id_materialcalle"] != DBNull.Value ? Convert.ToInt32(reader["id_materialcalle"]) : 0,
                                    id_materialbanqueta = reader["id_materialbanqueta"] != DBNull.Value ? Convert.ToInt32(reader["id_materialbanqueta"]) : 0,
                                    id_materialtoma = reader["id_materialtoma"] != DBNull.Value ? Convert.ToInt32(reader["id_materialtoma"]) : 0,
                                    id_departamento = reader["id_departamento"] != DBNull.Value ? Convert.ToInt32(reader["id_departamento"]) : 0,
                                    id_marcamedidor = reader["id_marcamedidor"] != DBNull.Value ? Convert.ToInt32(reader["id_marcamedidor"]) : 0,
                                    ultFechapago = reader["ultFechapago"] != DBNull.Value ? Convert.ToDateTime(reader["ultFechapago"]).ToString("yyyy-MM-dd") : "",
                                    MontodeudaActual = reader["MontodeudaActual"] != DBNull.Value ? Convert.ToDecimal(reader["MontodeudaActual"]) : 0,
                                    Resultado = reader["Resultado"] as string,
                                    Observacion = reader["Observacion"] as string,
                                    Fecha = reader["Fecha"] != DBNull.Value ? (DateTime)reader["Fecha"] : default,
                                    FechaEjecucion = reader["FechaEjecucion"] != DBNull.Value ? (DateTime)reader["FechaEjecucion"] : default,
                                    Esfactibilidad = reader["Esfactibilidad"] != DBNull.Value ? Convert.ToBoolean(reader["Esfactibilidad"]) : false,
                                    Status = reader["Status"] as string,
                                    Banqueta = reader["Banqueta"] as string,
                                    Toma = reader["Toma"] as string,
                                    Departamento = reader["Departamento"] as string,
                                    Clave_Departamento = reader["Clave_Departamento"] as string
                                };

                                listado.Add(orden);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al filtrar órdenes: {ex.Message}");
            }

            return listado;
        }


        public async Task<Ordenestrabajo> ObtenerDetalleAsync(int id)
        {
            Ordenestrabajo ordenestrabajo = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM ordenestrabajo WHERE id = @id";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                ordenestrabajo = new Ordenestrabajo
                                {
                                    id = (int)reader["id"],
                                    NoOrden = (int)reader["NoOrden"],
                                    Nombree = reader["Nombre"] as string,
                                    Direccion = reader["Direccion"] as string,
                                    Cuenta = (int)reader["Cuenta"],
                                    Colonia = reader["Colonia"] as string,
                                    Comunidad = reader["Comunidad"] as string,
                                    Municipio = reader["Municipio"] as string,
                                    id_brigada = (int)reader["id_brigada"],
                                    Tarea = reader["Tarea"] as string,
                                    idProblema = (int)reader["idProblema"],
                                    id_fuente = (int)reader["id_fuente"],
                                    id_ubmedidor = (int)reader["id_ubmedidor"],
                                    id_automovil = (int)reader["id_automovil"],
                                    id_materialcalle = (int)reader["id_materialcalle"],
                                    id_materialbanqueta = (int)reader["id_materialbanqueta"],
                                    id_materialtoma = (int)reader["id_materialtoma"],
                                    id_departamento = (int)reader["id_departamento"],
                                    id_marcamedidor = (int)reader["id_marcamedidor"],
                                    ultFechapago = reader["ultFechapago"] as string,
                                    MontodeudaActual = reader["MontodeudaActual"] != DBNull.Value ? (decimal)reader["MontodeudaActual"] : 0m,  // Asegura que sea decimal
                                    Resultado = reader["Resultado"] as string,
                                    Observacion = reader["Observacion"] as string,
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaEjecucion = (DateTime)reader["FechaEjecucion"],
                                    Esfactibilidad = reader["Esfactibilidad"] != DBNull.Value && (bool)reader["Esfactibilidad"], // Corrección aquí
                                    Status = reader["Status"] as string,
                                    Atendio = reader["Atendio"] as string,
                                };

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de la orden: {ex.Message}");
            }

            return ordenestrabajo;
        }



        public async Task CrearAsync(Ordenestrabajo orden)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = @"INSERT INTO ordenestrabajo 
                                (NoOrden, Nombre, Direccion, Cuenta, Colonia, Comunidad, Municipio, id_brigada, Tarea, idProblema, id_fuente, id_ubmedidor, 
                                 id_materialcalle, id_materialbanqueta, id_materialtoma, id_departamento, id_marcamedidor, ultFechapago, MontodeudaActual, 
                                 Resultado, Observacion, Fecha, FechaEjecucion, Esfactibilidad, Status, Atendio, id_automovil)
                                VALUES 
                                (@NoOrden, @Nombre, @Direccion, @Cuenta, @Colonia, @Comunidad, @Municipio, @id_brigada, @Tarea, @idProblema, @id_fuente, @id_ubmedidor, 
                                 @id_materialcalle, @id_materialbanqueta, @id_materialtoma, @id_departamento, @id_marcamedidor, @ultFechapago, @MontodeudaActual, 
                                 @Resultado, @Observacion, @Fecha, @FechaEjecucion, @Esfactibilidad, @Status, @Atendio, @id_automovil)";

                    orden.Fecha = DateTime.Now;
                    string cadenaFecha = orden.Fecha.Value.Year.ToString() + "/" + orden.Fecha.Value.Month.ToString() + "/" + orden.Fecha.Value.Day.ToString();

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        // Añadiendo los parámetros directamente, sin manejo de DBNull.Value
                        insertCommand.Parameters.AddWithValue("@NoOrden", orden.NoOrden);
                        insertCommand.Parameters.AddWithValue("@Nombre", orden.Nombree);
                        insertCommand.Parameters.AddWithValue("@Direccion", orden.Direccion);
                        insertCommand.Parameters.AddWithValue("@Cuenta", orden.Cuenta);  // No manejamos DBNull.Value
                        insertCommand.Parameters.AddWithValue("@Colonia", orden.Colonia);
                        insertCommand.Parameters.AddWithValue("@Comunidad", orden.Comunidad);
                        insertCommand.Parameters.AddWithValue("@Municipio", orden.Municipio);
                        insertCommand.Parameters.AddWithValue("@id_brigada", orden.id_brigada);
                        insertCommand.Parameters.AddWithValue("@Tarea", orden.Tarea);
                        insertCommand.Parameters.AddWithValue("@idProblema", orden.idProblema);
                        insertCommand.Parameters.AddWithValue("@id_fuente", orden.id_fuente);
                        insertCommand.Parameters.AddWithValue("@id_ubmedidor", orden.id_ubmedidor);
                        insertCommand.Parameters.AddWithValue("@id_automovil", orden.id_automovil);
                        insertCommand.Parameters.AddWithValue("@id_materialcalle", orden.id_materialcalle);
                        insertCommand.Parameters.AddWithValue("@id_materialbanqueta", orden.id_materialbanqueta);
                        insertCommand.Parameters.AddWithValue("@id_materialtoma", orden.id_materialtoma);
                        insertCommand.Parameters.AddWithValue("@id_departamento", orden.id_departamento);
                        insertCommand.Parameters.AddWithValue("@id_marcamedidor", orden.id_marcamedidor);
                        insertCommand.Parameters.AddWithValue("@ultFechapago", orden.ultFechapago);
                        insertCommand.Parameters.AddWithValue("@MontodeudaActual", orden.MontodeudaActual);
                        insertCommand.Parameters.AddWithValue("@Resultado", orden.Resultado);
                        insertCommand.Parameters.AddWithValue("@Observacion", orden.Observacion);
                        insertCommand.Parameters.AddWithValue("@Fecha", cadenaFecha);
                        insertCommand.Parameters.AddWithValue("@FechaEjecucion", cadenaFecha);
                        insertCommand.Parameters.AddWithValue("@Esfactibilidad", orden.Esfactibilidad);
                        insertCommand.Parameters.AddWithValue("@Status", orden.Status);
                        insertCommand.Parameters.AddWithValue("@Atendio", orden.Atendio);


                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear la orden: {ex.Message}");
            }
        }

        
        public async Task ModificarAsync(Ordenestrabajo orden){
        try
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = @"UPDATE ordenestrabajo SET 
                                    NoOrden = @NoOrden, 
                                    Nombre = @Nombre, 
                                    Direccion = @Direccion, 
                                    Cuenta = @Cuenta, 
                                    Colonia = @Colonia, 
                                    Comunidad = @Comunidad, 
                                    Municipio = @Municipio, 
                                    id_brigada = @id_brigada, 
                                    Tarea = @Tarea, 
                                    idProblema = @idProblema, 
                                    id_fuente = @id_fuente, 
                                    id_ubmedidor = @id_ubmedidor, 
                                    id_materialcalle = @id_materialcalle, 
                                    id_materialbanqueta = @id_materialbanqueta, 
                                    id_materialtoma = @id_materialtoma, 
                                    id_departamento = @id_departamento, 
                                    id_marcamedidor = @id_marcamedidor, 
                               
                                 
                                  
                                    Esfactibilidad = @Esfactibilidad,
                                    Status =  @Status,
                                    Atendio = @Atendio   

                                    WHERE id = @id";  // Asegúrate de usar el ID para identificar qué registro actualizar
                        orden.Fecha = DateTime.Now;
                        string cadenaFecha = orden.Fecha.Value.Year.ToString() + "/" + orden.Fecha.Value.Month.ToString() + "/" + orden.Fecha.Value.Day.ToString();
                        using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@NoOrden", orden.NoOrden);
                    updateCommand.Parameters.AddWithValue("@Nombre", orden.Nombree);
                    updateCommand.Parameters.AddWithValue("@Direccion", orden.Direccion);
                    updateCommand.Parameters.AddWithValue("@Cuenta", orden.Cuenta);
                    updateCommand.Parameters.AddWithValue("@Colonia", orden.Colonia);
                    updateCommand.Parameters.AddWithValue("@Comunidad", orden.Comunidad);
                    updateCommand.Parameters.AddWithValue("@Municipio", orden.Municipio);
                    updateCommand.Parameters.AddWithValue("@id_brigada", orden.id_brigada);
                    updateCommand.Parameters.AddWithValue("@Tarea", orden.Tarea);
                    updateCommand.Parameters.AddWithValue("@idProblema", orden.idProblema);
                    updateCommand.Parameters.AddWithValue("@id_fuente", orden.id_fuente);
                    updateCommand.Parameters.AddWithValue("@id_ubmedidor", orden.id_ubmedidor);
                    updateCommand.Parameters.AddWithValue("@id_materialcalle", orden.id_materialcalle);
                    updateCommand.Parameters.AddWithValue("@id_materialbanqueta", orden.id_materialbanqueta);
                    updateCommand.Parameters.AddWithValue("@id_materialtoma", orden.id_materialtoma);
                    updateCommand.Parameters.AddWithValue("@id_departamento", orden.id_departamento);
                    updateCommand.Parameters.AddWithValue("@id_marcamedidor", orden.id_marcamedidor);
                  
                    updateCommand.Parameters.AddWithValue("@Fecha", cadenaFecha);
                 
                    updateCommand.Parameters.AddWithValue("@Esfactibilidad", orden.Esfactibilidad);
                    updateCommand.Parameters.AddWithValue("@Status", orden.Status);
                    updateCommand.Parameters.AddWithValue("@id", orden.id);  // Parámetro para identificar el registro a actualizar
                    updateCommand.Parameters.AddWithValue("@Atendio", orden.Atendio);

                        await updateCommand.ExecuteNonQueryAsync();
                }
            }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al actualizar la orden: {ex.Message}");
    }
}


        //-------
        public async Task EditarResultado(Ordenestrabajo orden)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Consulta SQL corregida, eliminando la coma adicional antes del WHERE
                    string updateQuery = @"UPDATE ordenestrabajo SET id_brigada = @id_brigada, FechaEjecucion=@Fechae, Resultado = @Resultado, observacion =@Observacion,
                           id_automovil=@Automovil        WHERE id = @id";  // Correctamente colocada la cláusula WHERE

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        // Agregar parámetros
                        updateCommand.Parameters.AddWithValue("@id_brigada", orden.id_brigada);
                        updateCommand.Parameters.AddWithValue("@Resultado", orden.Resultado);
                        updateCommand.Parameters.AddWithValue("@Observacion", orden.Observacion);
                             updateCommand.Parameters.AddWithValue("@Automovil", orden.id_automovil);
                        updateCommand.Parameters.AddWithValue("@Fechae", orden.FechaEjecucion);
                        updateCommand.Parameters.AddWithValue("@id", orden.id);  // Parámetro para identificar el registro a actualizar

                        // Ejecutar la consulta
                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar la orden: {ex.Message}");
            }
        }



        public async Task EliminarAsync(int idOrden)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM ordenestrabajo WHERE id = @idOrden";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@idOrden", idOrden);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar la orden: {ex.Message}");
            }
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerComboOrdenesAsync(int idOrden)
        {
            List<SelectListItem> listado = new List<SelectListItem>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT id, NoOrden FROM ordenestrabajo";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem
                                {
                                    Value = reader["id"].ToString(),
                                    Text = reader["NoOrden"].ToString(),
                                    Selected = (int)reader["id"] == idOrden
                                };

                                listado.Add(option);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener combo de órdenes: {ex.Message}");
            }

            return listado;
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Solicitud> solicitudes, string nombreEmpresa)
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
                    worksheet.Cells[5, 2].Value = "Solicitado Por";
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

                    // Rellenar la hoja de trabajo con los datos de las solicitudes
                    int row = 6;
                    foreach (var solicitud in solicitudes)
                    {
                        worksheet.Cells[row, 1].Value = solicitud.IDSolicitud;
                        worksheet.Cells[row, 2].Value = solicitud.solicitadopor;
                        worksheet.Cells[row, 3].Value = solicitud.RFC;
                        worksheet.Cells[row, 4].Value = solicitud.id_calle;
                        worksheet.Cells[row, 5].Value = solicitud.IDColonia;
                        worksheet.Cells[row, 6].Value = solicitud.IDMunicipio;
                        worksheet.Cells[row, 7].Value = solicitud.CP;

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

    }
}

