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
using static AQUA_CORE.Servicios.RepositorioOrdenes;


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
       
        Task<bool> Suspender(int id);

        Task<bool> Activar(int id);


        //IEnumerable<vordenestrabajo> ObtenerOrdenesFiltradas(DateTime fechaInicio, DateTime fechaFinal, string filtro, string valorFiltro);

        //Task<IEnumerable<vordenestrabajo>> ObtenerListadoOrdenes(DateTime fechaInicio, DateTime fechaFin, int idBrigada);

        IEnumerable<vordenestrabajo> ObtenerOrdenesPorBrigada(DateTime fechaInicio, DateTime fechaFinal, int brigadaId);
        //public string ObtenerNombreBrigadaPorId(int brigadaId);

        IEnumerable<vordenestrabajo> ObtenerOrdenesPorZona(DateTime fechaInicio, DateTime fechaFinal, string colonia);

        IEnumerable<vordenestrabajo> ObtenerOrdenesPorRangoFecha(DateTime fechaInicio, DateTime fechaFinal);

        Task<vordenestrabajo> ObtenerOrdenPorIdAsync(int id);

        Task<List<EstadisticaTipoQuejaDto>> ObtenerEstadisticasTipoQuejaAsync(DateTime fechaInicio, DateTime fechaFinal, int? idDepartamento);

        Task<List<EstadisticaRangosAtrasoDto>> ObtenerEstadisticasRangosAtrasoAsync(DateTime fechaInicio, DateTime fechaFinal, int? idDepartamento);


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
                                //ultFechapago = reader["ultFechapago"] != DBNull.Value ? Convert.ToDateTime(reader["ultFechapago"]).ToString("yyyy-MM-dd") : "",
                                ultFechapago = reader["ultFechapago"] != DBNull.Value && DateTime.TryParse(reader["ultFechapago"].ToString(), out DateTime fechaPago)
    ? fechaPago.ToString("yyyy-MM-dd")
    : "",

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

      


    


        public IEnumerable<vordenestrabajo> ObtenerOrdenesPorBrigada(DateTime fechaInicio, DateTime fechaFinal, int brigadaId)
        {
            var listaOrdenes = new List<vordenestrabajo>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"SELECT * FROM vordenestrabajo 
                             WHERE Fecha >= @fechaInicio AND Fecha <= @fechaFinal 
                             AND id_brigada = @brigadaId";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@fechaInicio", fechaInicio);
                        command.Parameters.AddWithValue("@fechaFinal", fechaFinal);
                        command.Parameters.AddWithValue("@brigadaId", brigadaId);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                listaOrdenes.Add(new vordenestrabajo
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
                                    MontodeudaActual = reader["MontodeudaActual"] != DBNull.Value ? (decimal)reader["MontodeudaActual"] : 0m,
                                    Resultado = reader["Resultado"] as string,
                                    Observacion = reader["Observacion"] != DBNull.Value ? reader["Observacion"].ToString() : null,
                                    Fecha = reader["Fecha"] != DBNull.Value ? (DateTime)reader["Fecha"] : DateTime.MinValue,
                                    FechaEjecucion = reader["FechaEjecucion"] != DBNull.Value ? (DateTime)reader["FechaEjecucion"] : DateTime.MinValue,
                                    Esfactibilidad = Convert.ToBoolean(reader["Esfactibilidad"]),
                                    Status = reader["Status"] as string,
                                    Atendio = reader["Atendio"] as string
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener órdenes por brigada: {ex.Message}");
            }

            return listaOrdenes;
        }


        public IEnumerable<vordenestrabajo> ObtenerOrdenesPorZona(DateTime fechaInicio, DateTime fechaFinal, string colonia)
        {
            var listaOrdenes = new List<vordenestrabajo>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"SELECT * FROM vordenestrabajo 
                             WHERE Fecha >= @fechaInicio AND Fecha <= @fechaFinal 
                             AND Colonia = @colonia";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@fechaInicio", fechaInicio);
                        command.Parameters.AddWithValue("@fechaFinal", fechaFinal);
                        command.Parameters.AddWithValue("@colonia", colonia);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                listaOrdenes.Add(new vordenestrabajo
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
                                    MontodeudaActual = reader["MontodeudaActual"] != DBNull.Value ? (decimal)reader["MontodeudaActual"] : 0m,
                                    Resultado = reader["Resultado"] as string,
                                    Observacion = reader["Observacion"] != DBNull.Value ? reader["Observacion"].ToString() : null,
                                    Fecha = reader["Fecha"] != DBNull.Value ? (DateTime)reader["Fecha"] : DateTime.MinValue,
                                    FechaEjecucion = reader["FechaEjecucion"] != DBNull.Value ? (DateTime)reader["FechaEjecucion"] : DateTime.MinValue,
                                    Esfactibilidad = Convert.ToBoolean(reader["Esfactibilidad"]),
                                    Status = reader["Status"] as string,
                                    Atendio = reader["Atendio"] as string
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener órdenes por zona: {ex.Message}");
            }

            return listaOrdenes;
        }



        public IEnumerable<vordenestrabajo> ObtenerOrdenesPorRangoFecha(DateTime fechaInicio, DateTime fechaFinal)
        {
            var listaOrdenes = new List<vordenestrabajo>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"SELECT * FROM vordenestrabajo 
                             WHERE Fecha >= @fechaInicio AND Fecha <= @fechaFinal";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@fechaInicio", fechaInicio);
                        command.Parameters.AddWithValue("@fechaFinal", fechaFinal);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                listaOrdenes.Add(new vordenestrabajo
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
                                    MontodeudaActual = reader["MontodeudaActual"] != DBNull.Value ? (decimal)reader["MontodeudaActual"] : 0m,
                                    Resultado = reader["Resultado"] as string,
                                    Observacion = reader["Observacion"] != DBNull.Value ? reader["Observacion"].ToString() : null,
                                    Fecha = reader["Fecha"] != DBNull.Value ? (DateTime)reader["Fecha"] : DateTime.MinValue,
                                    FechaEjecucion = reader["FechaEjecucion"] != DBNull.Value ? (DateTime)reader["FechaEjecucion"] : DateTime.MinValue,
                                    Esfactibilidad = Convert.ToBoolean(reader["Esfactibilidad"]),
                                    Status = reader["Status"] as string,
                                    Atendio = reader["Atendio"] as string
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener órdenes por rango de fecha: {ex.Message}");
            }

            // Agregar un log para saber qué datos se han obtenido
            Console.WriteLine($"Órdenes obtenidas: {listaOrdenes.Count()}");

            return listaOrdenes;
        }


        public async Task<vordenestrabajo> ObtenerOrdenPorIdAsync(int id)
        {
            vordenestrabajo orden = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync(); // <- async aquí
                    string query = "SELECT * FROM vordenestrabajo WHERE id = @id";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (MySqlDataReader reader = await command.ExecuteReaderAsync()) // <- async aquí
                        {
                            if (await reader.ReadAsync())
                            {
                                orden = new vordenestrabajo
                                {
                                    id = (int)reader["id"],
                                    NoOrden = (int)reader["NoOrden"],
                                    Nombree = reader["Nombre"] as string,
                                    Direccion = reader["Direccion"] as string,
                                    Cuenta = (int)reader["Cuenta"],
                                    Colonia = reader["Colonia"] as string,
                                    Comunidad = reader["Comunidad"] as string,
                                    Municipio = reader["Municipio"] as string,
                                    id_brigada = reader["id_brigada"] != DBNull.Value ? (int)reader["id_brigada"] : 0,
                                    Tarea = reader["Tarea"] as string,
                                    idProblema = reader["idProblema"] != DBNull.Value ? (int)reader["idProblema"] : 0,
                                    id_fuente = reader["id_fuente"] != DBNull.Value ? (int)reader["id_fuente"] : 0,
                                    id_ubmedidor = reader["id_ubmedidor"] != DBNull.Value ? (int)reader["id_ubmedidor"] : 0,
                                    id_materialcalle = reader["id_materialcalle"] != DBNull.Value ? (int)reader["id_materialcalle"] : 0,
                                    id_materialbanqueta = reader["id_materialbanqueta"] != DBNull.Value ? (int)reader["id_materialbanqueta"] : 0,
                                    id_materialtoma = reader["id_materialtoma"] != DBNull.Value ? (int)reader["id_materialtoma"] : 0,
                                    id_departamento = reader["id_departamento"] != DBNull.Value ? (int)reader["id_departamento"] : 0,
                                    id_marcamedidor = reader["id_marcamedidor"] != DBNull.Value ? (int)reader["id_marcamedidor"] : 0,
                                    ultFechapago = reader["ultFechapago"] != DBNull.Value ? Convert.ToDateTime(reader["ultFechapago"]).ToString("yyyy-MM-dd") : "",
                                    MontodeudaActual = reader["MontodeudaActual"] != DBNull.Value ? (decimal)reader["MontodeudaActual"] : 0m,
                                    Resultado = reader["Resultado"] as string,
                                    Observacion = reader["Observacion"] as string,
                                    Brigada = reader["Brigada"] as string,
                                    Problema = reader["Problema"] as string,
                                    Departamento = reader["Departamento"] as string,
                                    Automovil = reader["Automovil"] as string,
                                    MarcaMedidor = reader["MarcaMedidor"] as string,
                                    Ubicacion_Medidor = reader["Ubicacion_Medidor"] as string,
                                    Fuente = reader["Fuente"] as string,
                                    Fecha = reader["Fecha"] != DBNull.Value ? (DateTime)reader["Fecha"] : DateTime.MinValue,
                                    FechaEjecucion = reader["FechaEjecucion"] != DBNull.Value ? (DateTime)reader["FechaEjecucion"] : DateTime.MinValue,
                                    Esfactibilidad = reader["Esfactibilidad"] != DBNull.Value && Convert.ToBoolean(reader["Esfactibilidad"]),
                                    Status = reader["Status"] as string,
                                    Atendio = reader["Atendio"] as string
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener orden por ID: {ex.Message}");
            }

            return orden;
        }


        // para transportar datos de la consulta de SQL a la aplicación (contendor)
        public class EstadisticaTipoQuejaDto
        {
            public string Departamento { get; set; }
            public int IdProblema { get; set; }
            public string Problema { get; set; }
            public int Recibidas { get; set; }
            public int CumplidasEnTiempo { get; set; }
            public int CumplidasFueraTiempo { get; set; }
            public int NoRealizadas { get; set; }
        }




        public async Task<List<EstadisticaTipoQuejaDto>> ObtenerEstadisticasTipoQuejaAsync(DateTime fechaInicio, DateTime fechaFinal, int? idDepartamento)
        {
            var lista = new List<EstadisticaTipoQuejaDto>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    using (var command = new MySqlCommand(ConstruirConsultaEstadisticas(idDepartamento), connection))
                    {
                        command.Parameters.AddWithValue("@fechaInicio", fechaInicio);
                        command.Parameters.AddWithValue("@fechaFinal", fechaFinal);

                        if (idDepartamento.HasValue)
                            command.Parameters.AddWithValue("@idDepartamento", idDepartamento.Value);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                lista.Add(MapearEstadistica(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener estadísticas: {ex.Message}");
            }

            return lista;
        }



        private string ConstruirConsultaEstadisticas(int? idDepartamento)
        {
            string filtroDepto = idDepartamento.HasValue ? "AND v.id_departamento = @idDepartamento" : "";

            return $@"
        SELECT 
            d.NombreDepartamento AS Departamento,
            v.idProblema,
            c.Descripcion AS Problema,
            COUNT(v.id) AS Recibidas,
            SUM(CASE 
                    WHEN v.FechaEjecucion IS NOT NULL 
                         AND DATEDIFF(v.FechaEjecucion, v.Fecha) <= c.Dias_normal 
                    THEN 1 ELSE 0 
                END) AS CumplidasEnTiempo,
            SUM(CASE 
                    WHEN v.FechaEjecucion IS NOT NULL 
                         AND DATEDIFF(v.FechaEjecucion, v.Fecha) > c.Dias_normal 
                    THEN 1 ELSE 0 
                END) AS CumplidasFueraTiempo,
            SUM(CASE 
                    WHEN v.FechaEjecucion IS NULL OR v.FechaEjecucion = '0000-00-00 00:00:00' 
                    THEN 1 ELSE 0 
                END) AS NoRealizadas
        FROM 
            vordenestrabajo v
        LEFT JOIN 
            conceptos_ordenesservicio c ON v.idProblema = c.ID
        LEFT JOIN 
            c_departamentos d ON v.id_departamento = d.idDepartamento
        WHERE 
            v.Fecha BETWEEN @fechaInicio AND @fechaFinal
            {filtroDepto}
        GROUP BY 
            d.NombreDepartamento, v.idProblema, c.Descripcion
        ORDER BY 
            d.NombreDepartamento, c.Descripcion;";
        }


        private EstadisticaTipoQuejaDto MapearEstadistica(MySqlDataReader reader)
        {
            return new EstadisticaTipoQuejaDto
            {
                Departamento = reader["Departamento"]?.ToString(),
                IdProblema = Convert.ToInt32(reader["idProblema"]),
                Problema = reader["Problema"]?.ToString(),
                Recibidas = Convert.ToInt32(reader["Recibidas"]),
                CumplidasEnTiempo = Convert.ToInt32(reader["CumplidasEnTiempo"]),
                CumplidasFueraTiempo = Convert.ToInt32(reader["CumplidasFueraTiempo"]),
                NoRealizadas = Convert.ToInt32(reader["NoRealizadas"])
            };
        }



        // para transportar datos de la consulta de SQL a la aplicación (contendor)

        //public class EstadisticaRangosAtrasoDto
        //{
        //    public string Departamento { get; set; }
        //    public int IdProblema { get; set; }
        //    public string Problema { get; set; }
        //    public int EnTiempo { get; set; }
        //    public int Dias1a7 { get; set; }
        //    public int Dias8a15 { get; set; }
        //    public int Dias16a21 { get; set; }
        //    public int Dias22a30 { get; set; }
        //    public int Mas30 { get; set; }
        //    public int NoRealizadas { get; set; }
        //    public int Total { get; set; }
        //}


        public class EstadisticaRangosAtrasoDto
        {
            public string Departamento { get; set; }
            public int IdProblema { get; set; }
            public string Problema { get; set; }

            public int EnTiempo { get; set; }
            public int Rango1_7 { get; set; }
            public int Rango8_15 { get; set; }
            public int Rango16_21 { get; set; }
            public int Rango22_30 { get; set; }
            public int RangoMas30 { get; set; }
            public int NoRealizadas { get; set; }

            public int Total { get; set; }
        }




        public async Task<List<EstadisticaRangosAtrasoDto>> ObtenerEstadisticasRangosAtrasoAsync(DateTime fechaInicio, DateTime fechaFinal, int? idDepartamento)
        {
            var lista = new List<EstadisticaRangosAtrasoDto>();

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                using var command = new MySqlCommand(ConstruirConsultaRangos(idDepartamento), connection);
                command.Parameters.AddWithValue("@fechaInicio", fechaInicio);
                command.Parameters.AddWithValue("@fechaFinal", fechaFinal);
                if (idDepartamento.HasValue)
                    command.Parameters.AddWithValue("@idDepartamento", idDepartamento.Value);

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    lista.Add(MapearEstadisticaRangos(reader));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener estadísticas por rangos: {ex.Message}");
            }

            return lista;
        }


        private string ConstruirConsultaRangos(int? idDepartamento)
        {
            string filtroDepto = idDepartamento.HasValue ? "AND v.id_departamento = @idDepartamento" : "";

            return $@"
SELECT 
    d.NombreDepartamento AS Departamento,
    v.idProblema,
    c.Descripcion AS Problema,
    SUM(CASE WHEN v.FechaEjecucion IS NOT NULL AND DATEDIFF(v.FechaEjecucion, v.Fecha) <= c.Dias_normal THEN 1 ELSE 0 END) AS EnTiempo,
    SUM(CASE WHEN v.FechaEjecucion IS NOT NULL AND DATEDIFF(v.FechaEjecucion, v.Fecha) > c.Dias_normal AND DATEDIFF(v.FechaEjecucion, v.Fecha) <= c.Dias_normal + 7 THEN 1 ELSE 0 END) AS Rango1_7,
    SUM(CASE WHEN v.FechaEjecucion IS NOT NULL AND DATEDIFF(v.FechaEjecucion, v.Fecha) > c.Dias_normal + 7 AND DATEDIFF(v.FechaEjecucion, v.Fecha) <= c.Dias_normal + 15 THEN 1 ELSE 0 END) AS Rango8_15,
    SUM(CASE WHEN v.FechaEjecucion IS NOT NULL AND DATEDIFF(v.FechaEjecucion, v.Fecha) > c.Dias_normal + 15 AND DATEDIFF(v.FechaEjecucion, v.Fecha) <= c.Dias_normal + 21 THEN 1 ELSE 0 END) AS Rango16_21,
    SUM(CASE WHEN v.FechaEjecucion IS NOT NULL AND DATEDIFF(v.FechaEjecucion, v.Fecha) > c.Dias_normal + 21 AND DATEDIFF(v.FechaEjecucion, v.Fecha) <= c.Dias_normal + 30 THEN 1 ELSE 0 END) AS Rango22_30,
    SUM(CASE WHEN v.FechaEjecucion IS NOT NULL AND DATEDIFF(v.FechaEjecucion, v.Fecha) > c.Dias_normal + 30 THEN 1 ELSE 0 END) AS RangoMas30,
    SUM(CASE WHEN v.FechaEjecucion IS NULL OR v.FechaEjecucion = '0000-00-00 00:00:00' THEN 1 ELSE 0 END) AS NoRealizadas,
    COUNT(v.id) AS Total
FROM 
    vordenestrabajo v
LEFT JOIN 
    conceptos_ordenesservicio c ON v.idProblema = c.ID
LEFT JOIN 
    c_departamentos d ON v.id_departamento = d.idDepartamento
WHERE 
    v.Fecha BETWEEN @fechaInicio AND @fechaFinal
    {filtroDepto}
GROUP BY 
    d.NombreDepartamento, v.idProblema, c.Descripcion
ORDER BY 
    d.NombreDepartamento, c.Descripcion;";
        }


        private EstadisticaRangosAtrasoDto MapearEstadisticaRangos(MySqlDataReader reader)
        {
            return new EstadisticaRangosAtrasoDto
            {
                Departamento = reader["Departamento"].ToString(),
                IdProblema = Convert.ToInt32(reader["idProblema"]),
                Problema = reader["Problema"].ToString(),
                EnTiempo = Convert.ToInt32(reader["EnTiempo"]),
                Rango1_7 = Convert.ToInt32(reader["Rango1_7"]),
                Rango8_15 = Convert.ToInt32(reader["Rango8_15"]),
                Rango16_21 = Convert.ToInt32(reader["Rango16_21"]),
                Rango22_30 = Convert.ToInt32(reader["Rango22_30"]),
                RangoMas30 = Convert.ToInt32(reader["RangoMas30"]),
                NoRealizadas = Convert.ToInt32(reader["NoRealizadas"]),
                Total = Convert.ToInt32(reader["Total"])
            };
        }











    }
}

