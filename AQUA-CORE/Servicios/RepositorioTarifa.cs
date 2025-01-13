using AQUA_CORE.Models;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using static AQUA_CORE.Models.CConceptos;
using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioTarifa
    {
        Task CrearAsync(CTarifa objtarifa);
        Task<IEnumerable<CTarifa>> ObtenerListado();
        Task<IEnumerable<VistaTarifa>> ObtenerListadoV();

        Task ModificarAsync(CTarifa objtarifa);
        Task<CTarifa> ObtenerDetalleAsync(string id);
        Task<CTarifa> ObtenerDetalleAsynci(int id);
        Task EliminarAsync(string id);

        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<VistaTarifa> tarifa, string nombreEmpresa);

        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
        Task<IEnumerable<VistaTarifa>> ObtenerConceptoPorRubroAsync(string tarifa);
        Task<IEnumerable<SelectListItem>> ObtenerComboXusuario(int idusuario);

    }

    public class RepositorioTarifa : IRepositorioTarifa
    {
        private readonly string connectionString;

        public RepositorioTarifa(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }


        public async Task<IEnumerable<CTarifa>> ObtenerListado()
        {
            List<CTarifa> listado = new List<CTarifa>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_tarifas"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CTarifa objtarifa = new CTarifa

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    id_tarifa = (int)reader["id_tarifa"],
                                    descripcion_Tarifa = (string)reader["descripcion_Tarifa"],
                                    consumo_minimo = Convert.ToInt16(reader["consumo_minimo"]),
                                    medido = reader.GetBoolean(reader.GetOrdinal("medido")),
                                    Memoria = (int)reader["Memoria"],
                                    recargos = reader.GetBoolean(reader.GetOrdinal("recargos")),
                                    Porcentaje_Recargo = Convert.ToDouble(reader["Porcentaje_Recargo"]),
                                    Tipo_Usuario = (int)reader["Tipo_Usuario"],
                                    Alerta_Captura = (int)reader["Alerta_Captura"],
                                    alcantarillado = reader.GetBoolean(reader.GetOrdinal("alcantarillado")),
                                    alcantarillado_pporcentaje = reader.GetBoolean(reader.GetOrdinal("alcantarillado_pporcentaje")),
                                    Porcentaje_Alcantarillado = (int)reader["Porcentaje_Alcantarillado"],
                                    alcantarillado_porcuota = reader.GetBoolean(reader.GetOrdinal("alcantarillado_porcuota")),
                                    alcantarillado_cuota = Convert.ToDouble(reader["alcantarillado_cuota"]),
                                    saneamiento = reader.GetBoolean(reader.GetOrdinal("saneamiento")),
                                    saneamiento_pporcentaje = reader.GetBoolean(reader.GetOrdinal("saneamiento_pporcentaje")),
                                    Porcentaje_Saneamiento = (int)reader["Porcentaje_Saneamiento"],
                                    saneamiento_pcuota = reader.GetBoolean(reader.GetOrdinal("saneamiento_pcuota")),
                                    saneamiento_cuota = Convert.ToDouble(reader["saneamiento_cuota"]),
                                    recargos_consumo = reader.GetBoolean(reader.GetOrdinal("recargos_consumo")),
                                    recargos_todo = reader.GetBoolean(reader.GetOrdinal("recargos_todo")),
                                    IVA = reader.GetBoolean(reader.GetOrdinal("IVA")),
                                    Porcentaje_Iva = (int)reader["Porcentaje_Iva"],
                                    iva_consumo = reader.GetBoolean(reader.GetOrdinal("iva_consumo")),
                                    iva_alcantarillado = reader.GetBoolean(reader.GetOrdinal("iva_alcantarillado")),
                                    iva_saneamiento = reader.GetBoolean(reader.GetOrdinal("iva_saneamiento")),
                                    iva_recargo = reader.GetBoolean(reader.GetOrdinal("iva_recargo")),
                                    v_uma_agua = Convert.ToDouble(reader["v_uma_agua"]),
                                    v_uma_drenaje = Convert.ToDouble(reader["v_uma_drenaje"]),
                                    v_uma_saneamiento = Convert.ToDouble(reader["v_uma_saneamiento"])

                                };

                                listado.Add(objtarifa);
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


        public async Task<IEnumerable<VistaTarifa>> ObtenerListadoV()
        {
            List<VistaTarifa> listado = new List<VistaTarifa>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vista_tarifa"; // Reemplaza con el nombre de tu vista o tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                VistaTarifa objtarifa = new VistaTarifa
                                {
                                    id_tarifa = (int)reader["id_tarifa"],
                                    descripcion_Tarifa = reader["descripcion_Tarifa"] as string,
                                    consumo_minimo = Convert.ToInt16(reader["consumo_minimo"]),
                                    medido = reader.GetBoolean(reader.GetOrdinal("medido")),
                                    Memoria = (int)reader["Memoria"],
                                    recargos = reader.GetBoolean(reader.GetOrdinal("recargos")),
                                    Porcentaje_Recargo = Convert.ToDouble(reader["Porcentaje_Recargo"]),
                                    Tipo_Usuario = reader["Tipo_Usuario"] as string,
                                    Alerta_Captura = (int)reader["Alerta_Captura"],
                                    alcantarillado = reader.GetBoolean(reader.GetOrdinal("alcantarillado")),
                                    alcantarillado_pporcentaje = reader.GetBoolean(reader.GetOrdinal("alcantarillado_pporcentaje")),
                                    Porcentaje_Alcantarillado = (int)reader["Porcentaje_Alcantarillado"],
                                    alcantarillado_porcuota = reader.GetBoolean(reader.GetOrdinal("alcantarillado_porcuota")),
                                    alcantarillado_cuota = Convert.ToDouble(reader["alcantarillado_cuota"]),
                                    saneamiento = reader.GetBoolean(reader.GetOrdinal("saneamiento")),
                                    saneamiento_pporcentaje = reader.GetBoolean(reader.GetOrdinal("saneamiento_pporcentaje")),
                                    Porcentaje_Saneamiento = (int)reader["Porcentaje_Saneamiento"],
                                    saneamiento_pcuota = reader.GetBoolean(reader.GetOrdinal("saneamiento_pcuota")),
                                    saneamiento_cuota = Convert.ToDouble(reader["saneamiento_cuota"]),
                                    recargos_consumo = reader.GetBoolean(reader.GetOrdinal("recargos_consumo")),
                                    recargos_todo = reader.GetBoolean(reader.GetOrdinal("recargos_todo")),
                                    IVA = reader.GetBoolean(reader.GetOrdinal("IVA")),
                                    Porcentaje_Iva = (int)reader["Porcentaje_Iva"],
                                    iva_consumo = reader.GetBoolean(reader.GetOrdinal("iva_consumo")),
                                    iva_alcantarillado = reader.GetBoolean(reader.GetOrdinal("iva_alcantarillado")),
                                    iva_saneamiento = reader.GetBoolean(reader.GetOrdinal("iva_saneamiento")),
                                    iva_recargo = reader.GetBoolean(reader.GetOrdinal("iva_recargo")),
                                    v_uma_agua = Convert.ToDouble(reader["v_uma_agua"]),
                                    v_uma_drenaje = Convert.ToDouble(reader["v_uma_drenaje"]),
                                    v_uma_saneamiento = Convert.ToDouble(reader["v_uma_saneamiento"])
                                };

                                listado.Add(objtarifa);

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


        public async Task<IEnumerable<VistaTarifa>> ObtenerConceptoPorRubroAsync(string tarifa)
        {
            var conceptos = new List<VistaTarifa>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vista_tarifa WHERE tipo_usuario = @usuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@usuario", tarifa);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                conceptos.Add(new VistaTarifa
                                {
                                    id_tarifa = (int)reader["id_tarifa"],
                                    descripcion_Tarifa = (string)reader["descripcion_Tarifa"],
                                    consumo_minimo = Convert.ToInt16(reader["consumo_minimo"]),
                                    medido = reader.GetBoolean(reader.GetOrdinal("medido")),
                                    Memoria = (int)reader["Memoria"],
                                    recargos = reader.GetBoolean(reader.GetOrdinal("recargos")),
                                    Porcentaje_Recargo = Convert.ToDouble(reader["Porcentaje_Recargo"]),
                                    Tipo_Usuario = (string)reader["Tipo_Usuario"],
                                    Alerta_Captura = (int)reader["Alerta_Captura"],
                                    alcantarillado = reader.GetBoolean(reader.GetOrdinal("alcantarillado")),
                                    alcantarillado_pporcentaje = reader.GetBoolean(reader.GetOrdinal("alcantarillado_pporcentaje")),
                                    Porcentaje_Alcantarillado = (int)reader["Porcentaje_Alcantarillado"],
                                    alcantarillado_porcuota = reader.GetBoolean(reader.GetOrdinal("alcantarillado_porcuota")),
                                    alcantarillado_cuota = Convert.ToDouble(reader["alcantarillado_cuota"]),
                                    saneamiento = reader.GetBoolean(reader.GetOrdinal("saneamiento")),
                                    saneamiento_pporcentaje = reader.GetBoolean(reader.GetOrdinal("saneamiento_pporcentaje")),
                                    Porcentaje_Saneamiento = (int)reader["Porcentaje_Saneamieto"],
                                    saneamiento_pcuota = reader.GetBoolean(reader.GetOrdinal("saneamiento_pcuota")),
                                    saneamiento_cuota = Convert.ToDouble(reader["saneamiento_cuota"]),
                                    recargos_consumo = reader.GetBoolean(reader.GetOrdinal("recargos_consumo")),
                                    recargos_todo = reader.GetBoolean(reader.GetOrdinal("recargos_todo")),
                                    IVA = reader.GetBoolean(reader.GetOrdinal("IVA")),
                                    Porcentaje_Iva = (int)reader["Porcentaje_Iva"],
                                    iva_consumo = reader.GetBoolean(reader.GetOrdinal("iva_consumo")),
                                    iva_alcantarillado = reader.GetBoolean(reader.GetOrdinal("iva_alcantarillado")),
                                    iva_saneamiento = reader.GetBoolean(reader.GetOrdinal("iva_saneamiento")),
                                    iva_recargo = reader.GetBoolean(reader.GetOrdinal("iva_recargo")),
                                    v_uma_agua = Convert.ToDouble(reader["v_uma_agua"]),
                                    v_uma_drenaje = Convert.ToDouble(reader["v_uma_drenaje"]),
                                    v_uma_saneamiento = Convert.ToDouble(reader["v_uma_saneamiento"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener Concepto: {ex.Message}");
                throw;
            }

            return conceptos;
        }



        public async Task CrearAsync(CTarifa objtarifa)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO c_tarifas (descripcion_Tarifa, consumo_minimo, medido, Memoria, recargos, Porcentaje_Recargo, tipo_usuario, Alerta_Captura, alcantarillado, alcantarillado_pporcentaje, Porcentaje_Alcantarillado, alcantarillado_porcuota, alcantarillado_cuota, saneamiento, saneamiento_pporcentaje, Porcentaje_Saneamiento, saneamiento_pcuota, saneamiento_cuota, recargos_consumo, recargos_todo, IVA, Porcentaje_Iva, iva_consumo, iva_alcantarillado, iva_saneamiento, iva_recargo, v_uma_agua, v_uma_drenaje, v_uma_saneamiento) VALUES (@Value2, @Value3, @Value4, @Value5, @Value6, @Value7, @Value8, @Value9, @Value10, @Value11, @Value12, @Value13,@Value14,@Value15,@Value16,@Value17,@Value18,@Value19,@Value20,@Value21,@Value22,@Value23,@Value24,@Value25,@Value26,@Value27,@Value28,@Value29,@Value30)";


                    // Usar la conexión y comando
                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        // Asignar los valores de los parámetros a partir del objeto `objtarifa`
                        insertCommand.Parameters.AddWithValue("@Value2", objtarifa.descripcion_Tarifa);
                        insertCommand.Parameters.AddWithValue("@Value3", objtarifa.consumo_minimo);
                        insertCommand.Parameters.AddWithValue("@Value4", objtarifa.medido);
                        insertCommand.Parameters.AddWithValue("@Value5", objtarifa.Memoria);
                        insertCommand.Parameters.AddWithValue("@Value6", objtarifa.recargos);
                        insertCommand.Parameters.AddWithValue("@Value7", objtarifa.Porcentaje_Recargo);
                        insertCommand.Parameters.AddWithValue("@Value8", objtarifa.Tipo_Usuario);
                        insertCommand.Parameters.AddWithValue("@Value9", objtarifa.Alerta_Captura);
                        insertCommand.Parameters.AddWithValue("@Value10", objtarifa.alcantarillado);
                        insertCommand.Parameters.AddWithValue("@Value11", objtarifa.alcantarillado_pporcentaje);
                        insertCommand.Parameters.AddWithValue("@Value12", objtarifa.Porcentaje_Alcantarillado);
                        insertCommand.Parameters.AddWithValue("@Value13", objtarifa.alcantarillado_porcuota);
                        insertCommand.Parameters.AddWithValue("@Value14", objtarifa.alcantarillado_cuota);
                        insertCommand.Parameters.AddWithValue("@Value15", objtarifa.saneamiento);
                        insertCommand.Parameters.AddWithValue("@Value16", objtarifa.saneamiento_pporcentaje);
                        insertCommand.Parameters.AddWithValue("@Value17", objtarifa.Porcentaje_Saneamiento);
                        insertCommand.Parameters.AddWithValue("@Value18", objtarifa.saneamiento_pcuota);
                        insertCommand.Parameters.AddWithValue("@Value19", objtarifa.saneamiento_cuota);
                        insertCommand.Parameters.AddWithValue("@Value20", objtarifa.recargos_consumo);
                        insertCommand.Parameters.AddWithValue("@Value21", objtarifa.recargos_todo);
                        insertCommand.Parameters.AddWithValue("@Value22", objtarifa.IVA);
                        insertCommand.Parameters.AddWithValue("@Value23", objtarifa.Porcentaje_Iva);
                        insertCommand.Parameters.AddWithValue("@Value24", objtarifa.iva_consumo);
                        insertCommand.Parameters.AddWithValue("@Value25", objtarifa.iva_alcantarillado);
                        insertCommand.Parameters.AddWithValue("@Value26", objtarifa.iva_saneamiento);
                        insertCommand.Parameters.AddWithValue("@Value27", objtarifa.iva_recargo);
                        insertCommand.Parameters.AddWithValue("@Value28", objtarifa.v_uma_agua);
                        insertCommand.Parameters.AddWithValue("@Value29", objtarifa.v_uma_drenaje);
                        insertCommand.Parameters.AddWithValue("@Value30", objtarifa.v_uma_saneamiento);

                       
                        await insertCommand.ExecuteNonQueryAsync();
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear Tarifa: {ex.Message}");
                throw;
            }

        }


        public async Task ModificarAsync(CTarifa objtarifa)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE c_tarifas SET descripcion_Tarifa = @Value2, consumo_minimo = @Value3, medido = @Value4, Memoria = @Value5,recargos = @Value6,Porcentaje_Recargo = @Value7,Tipo_Usuario = @Value8,Alerta_Captura = @Value9,alcantarillado = @Value10,alcantarillado_pporcentaje = @Value11,Porcentaje_Alcantarillado = @Value12,alcantarillado_porcuota = @Value13,alcantarillado_cuota = @Value14, saneamiento = @Value15,saneamiento_pporcentaje = @Value16,Porcentaje_Saneamiento = @Value17,saneamiento_pcuota = @Value18,saneamiento_cuota = @Value19,recargos_consumo = @Value20,recargos_todo = @Value21,IVA = @Value22,Porcentaje_Iva = @Value23,iva_consumo = @Value24,iva_alcantarillado = @Value25,iva_saneamiento = @Value26,iva_recargo = @Value27,v_uma_agua = @Value28,v_uma_drenaje = @Value29,v_uma_saneamiento = @Value30 WHERE id_tarifa = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objtarifa.id_tarifa);
                        updateCommand.Parameters.AddWithValue("@Value2", objtarifa.descripcion_Tarifa);
                        updateCommand.Parameters.AddWithValue("@Value3", objtarifa.consumo_minimo);
                        updateCommand.Parameters.AddWithValue("@Value4", objtarifa.medido);
                        updateCommand.Parameters.AddWithValue("@Value5", objtarifa.Memoria);
                        updateCommand.Parameters.AddWithValue("@Value6", objtarifa.recargos);
                        updateCommand.Parameters.AddWithValue("@Value7", objtarifa.Porcentaje_Recargo);
                        updateCommand.Parameters.AddWithValue("@Value8", objtarifa.Tipo_Usuario);
                        updateCommand.Parameters.AddWithValue("@Value9", objtarifa.Alerta_Captura);
                        updateCommand.Parameters.AddWithValue("@Value10", objtarifa.alcantarillado);
                        updateCommand.Parameters.AddWithValue("@Value11", objtarifa.alcantarillado_pporcentaje);
                        updateCommand.Parameters.AddWithValue("@Value12", objtarifa.Porcentaje_Alcantarillado);
                        updateCommand.Parameters.AddWithValue("@Value13", objtarifa.alcantarillado_porcuota);
                        updateCommand.Parameters.AddWithValue("@Value14", objtarifa.alcantarillado_cuota);
                        updateCommand.Parameters.AddWithValue("@Value15", objtarifa.saneamiento);
                        updateCommand.Parameters.AddWithValue("@Value16", objtarifa.saneamiento_pporcentaje);
                        updateCommand.Parameters.AddWithValue("@Value17", objtarifa.Porcentaje_Saneamiento);
                        updateCommand.Parameters.AddWithValue("@Value18", objtarifa.saneamiento_pcuota);
                        updateCommand.Parameters.AddWithValue("@Value19", objtarifa.saneamiento_cuota);
                        updateCommand.Parameters.AddWithValue("@Value20", objtarifa.recargos_consumo);
                        updateCommand.Parameters.AddWithValue("@Value21", objtarifa.recargos_todo);
                        updateCommand.Parameters.AddWithValue("@Value22", objtarifa.IVA);
                        updateCommand.Parameters.AddWithValue("@Value23", objtarifa.Porcentaje_Iva);
                        updateCommand.Parameters.AddWithValue("@Value24", objtarifa.iva_consumo);
                        updateCommand.Parameters.AddWithValue("@Value25", objtarifa.iva_alcantarillado);
                        updateCommand.Parameters.AddWithValue("@Value26", objtarifa.iva_saneamiento);
                        updateCommand.Parameters.AddWithValue("@Value27", objtarifa.iva_recargo);
                        updateCommand.Parameters.AddWithValue("@Value28", objtarifa.v_uma_agua);
                        updateCommand.Parameters.AddWithValue("@Value29", objtarifa.v_uma_drenaje);
                        updateCommand.Parameters.AddWithValue("@Value30", objtarifa.v_uma_saneamiento);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<CTarifa> ObtenerDetalleAsync(string id)
        {
            CTarifa conceptoDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_tarifas WHERE id_tarifa = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                conceptoDetalle = new CTarifa

                                {

                                    id_tarifa = (int)reader["id_tarifa"],
                                    descripcion_Tarifa = (string)reader["descripcion_Tarifa"],
                                    consumo_minimo = Convert.ToInt16(reader["consumo_minimo"]),
                                    medido = reader.GetBoolean(reader.GetOrdinal("medido")),
                                    Memoria = (int)reader["Memoria"],
                                    recargos = reader.GetBoolean(reader.GetOrdinal("recargos")),
                                    Porcentaje_Recargo = Convert.ToDouble(reader["Porcentaje_Recargo"]),
                                    Tipo_Usuario = (int)reader["Tipo_Usuario"],
                                    Alerta_Captura = (int)reader["Alerta_Captura"],
                                    alcantarillado = reader.GetBoolean(reader.GetOrdinal("alcantarillado")),
                                    alcantarillado_pporcentaje = reader.GetBoolean(reader.GetOrdinal("alcantarillado_pporcentaje")),
                                    Porcentaje_Alcantarillado = (int)reader["Porcentaje_Alcantarillado"],
                                    alcantarillado_porcuota = reader.GetBoolean(reader.GetOrdinal("alcantarillado_porcuota")),
                                    alcantarillado_cuota = Convert.ToDouble(reader["alcantarillado_cuota"]),
                                    saneamiento = reader.GetBoolean(reader.GetOrdinal("saneamiento")),
                                    saneamiento_pporcentaje = reader.GetBoolean(reader.GetOrdinal("saneamiento_pporcentaje")),
                                    Porcentaje_Saneamiento = (int)reader["Porcentaje_Saneamiento"],
                                    saneamiento_pcuota = reader.GetBoolean(reader.GetOrdinal("saneamiento_pcuota")),
                                    saneamiento_cuota = Convert.ToDouble(reader["saneamiento_cuota"]),
                                    recargos_consumo = reader.GetBoolean(reader.GetOrdinal("recargos_consumo")),
                                    recargos_todo = reader.GetBoolean(reader.GetOrdinal("recargos_todo")),
                                    IVA = reader.GetBoolean(reader.GetOrdinal("IVA")),
                                    Porcentaje_Iva = (int)reader["Porcentaje_Iva"],
                                    iva_consumo = reader.GetBoolean(reader.GetOrdinal("iva_consumo")),
                                    iva_alcantarillado = reader.GetBoolean(reader.GetOrdinal("iva_alcantarillado")),
                                    iva_saneamiento = reader.GetBoolean(reader.GetOrdinal("iva_saneamiento")),
                                    iva_recargo = reader.GetBoolean(reader.GetOrdinal("iva_recargo")),
                                    v_uma_agua = Convert.ToDouble(reader["v_uma_agua"]),
                                    v_uma_drenaje = Convert.ToDouble(reader["v_uma_drenaje"]),
                                    v_uma_saneamiento = Convert.ToDouble(reader["v_uma_saneamiento"])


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

            return conceptoDetalle;
        }

        public async Task<CTarifa> ObtenerDetalleAsynci(int id)
        {
            CTarifa conceptoDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_tarifas WHERE id_tarifa = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                conceptoDetalle = new CTarifa

                                {

                                    id_tarifa = (int)reader["id_tarifa"],
                                    descripcion_Tarifa = (string)reader["descripcion_Tarifa"],
                                    consumo_minimo = Convert.ToInt16(reader["consumo_minimo"]),
                                    medido = reader.GetBoolean(reader.GetOrdinal("medido")),
                                    Memoria = (int)reader["Memoria"],
                                    recargos = reader.GetBoolean(reader.GetOrdinal("recargos")),
                                    Porcentaje_Recargo = Convert.ToDouble(reader["Porcentaje_Recargo"]),
                                    Tipo_Usuario = (int)reader["Tipo_Usuario"],
                                    Alerta_Captura = (int)reader["Alerta_Captura"],
                                    alcantarillado = reader.GetBoolean(reader.GetOrdinal("alcantarillado")),
                                    alcantarillado_pporcentaje = reader.GetBoolean(reader.GetOrdinal("alcantarillado_pporcentaje")),
                                    Porcentaje_Alcantarillado = (int)reader["Porcentaje_Alcantarillado"],
                                    alcantarillado_porcuota = reader.GetBoolean(reader.GetOrdinal("alcantarillado_porcuota")),
                                    alcantarillado_cuota = Convert.ToDouble(reader["alcantarillado_cuota"]),
                                    saneamiento = reader.GetBoolean(reader.GetOrdinal("saneamiento")),
                                    saneamiento_pporcentaje = reader.GetBoolean(reader.GetOrdinal("saneamiento_pporcentaje")),
                                    Porcentaje_Saneamiento = (int)reader["Porcentaje_Saneamiento"],
                                    saneamiento_pcuota = reader.GetBoolean(reader.GetOrdinal("saneamiento_pcuota")),
                                    saneamiento_cuota = Convert.ToDouble(reader["saneamiento_cuota"]),
                                    recargos_consumo = reader.GetBoolean(reader.GetOrdinal("recargos_consumo")),
                                    recargos_todo = reader.GetBoolean(reader.GetOrdinal("recargos_todo")),
                                    IVA = reader.GetBoolean(reader.GetOrdinal("IVA")),
                                    Porcentaje_Iva = (int)reader["Porcentaje_Iva"],
                                    iva_consumo = reader.GetBoolean(reader.GetOrdinal("iva_consumo")),
                                    iva_alcantarillado = reader.GetBoolean(reader.GetOrdinal("iva_alcantarillado")),
                                    iva_saneamiento = reader.GetBoolean(reader.GetOrdinal("iva_saneamiento")),
                                    iva_recargo = reader.GetBoolean(reader.GetOrdinal("iva_recargo")),
                                    v_uma_agua = Convert.ToDouble(reader["v_uma_agua"]),
                                    v_uma_drenaje = Convert.ToDouble(reader["v_uma_drenaje"]),
                                    v_uma_saneamiento = Convert.ToDouble(reader["v_uma_saneamiento"])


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

            return conceptoDetalle;
        }

        public async Task EliminarAsync(string id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM c_tarifas WHERE id_tarifa = @Value1";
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



        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<VistaTarifa> tarifa, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo de Tarifa");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:AD1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Tarifa";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:AD2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    
                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:AD3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "ID Tarifa";
                    worksheet.Cells[5, 2].Value = "Descripción de Tarifa";
                    worksheet.Cells[5, 3].Value = "Consumo Mínimo";
                    worksheet.Cells[5, 4].Value = "Medido";
                    worksheet.Cells[5, 5].Value = "Memoria";
                    worksheet.Cells[5, 6].Value = "Recargos";
                    worksheet.Cells[5, 7].Value = "Porcentaje de Recargo";
                    worksheet.Cells[5, 8].Value = "Tipo de Usuario";
                    worksheet.Cells[5, 9].Value = "Alerta de Captura";
                    worksheet.Cells[5, 10].Value = "Alcantarillado";
                    worksheet.Cells[5, 11].Value = "Alcantarillado %";
                    worksheet.Cells[5, 12].Value = "Porcentaje de Alcantarillado";
                    worksheet.Cells[5, 13].Value = "Alcantarillado por Cuota";
                    worksheet.Cells[5, 14].Value = "Alcantarillado Cuota";
                    worksheet.Cells[5, 15].Value = "Saneamiento";
                    worksheet.Cells[5, 16].Value = "Saneamiento %";
                    worksheet.Cells[5, 17].Value = "Porcentaje de Saneamiento";
                    worksheet.Cells[5, 18].Value = "Saneamiento por Cuota";
                    worksheet.Cells[5, 19].Value = "Saneamiento Cuota";
                    worksheet.Cells[5, 20].Value = "Recargos Consumo";
                    worksheet.Cells[5, 21].Value = "Recargos Todo";
                    worksheet.Cells[5, 22].Value = "IVA";
                    worksheet.Cells[5, 23].Value = "Porcentaje de IVA";
                    worksheet.Cells[5, 24].Value = "IVA Consumo";
                    worksheet.Cells[5, 25].Value = "IVA Alcantarillado";
                    worksheet.Cells[5, 26].Value = "IVA Saneamiento";
                    worksheet.Cells[5, 27].Value = "IVA Recargo";
                    worksheet.Cells[5, 28].Value = "UMA Agua";
                    worksheet.Cells[5, 29].Value = "UMA Drenaje";
                    worksheet.Cells[5, 30].Value = "UMA Saneamiento";


                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:AD5"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }

                    // se Rellena la hoja de trabajo con los datos de la vista de comunidades
                    int row = 6; // Empieza en la fila 6
                    foreach (var tarifas in tarifa)
                    {
                        worksheet.Cells[row, 1].Value = tarifas.id_tarifa;
                        worksheet.Cells[row, 2].Value = tarifas.descripcion_Tarifa;
                        worksheet.Cells[row, 3].Value = tarifas.consumo_minimo;
                        worksheet.Cells[row, 4].Value = tarifas.medido;
                        worksheet.Cells[row, 5].Value = tarifas.Memoria;
                        worksheet.Cells[row, 6].Value = tarifas.recargos;
                        worksheet.Cells[row, 7].Value = tarifas.Porcentaje_Recargo;
                        worksheet.Cells[row, 8].Value = tarifas.Tipo_Usuario;
                        worksheet.Cells[row, 9].Value = tarifas.Alerta_Captura;
                        worksheet.Cells[row, 10].Value = tarifas.alcantarillado;
                        worksheet.Cells[row, 11].Value = tarifas.alcantarillado_pporcentaje;
                        worksheet.Cells[row, 12].Value = tarifas.Porcentaje_Alcantarillado;
                        worksheet.Cells[row, 13].Value = tarifas.alcantarillado_porcuota;
                        worksheet.Cells[row, 14].Value = tarifas.alcantarillado_cuota;
                        worksheet.Cells[row, 15].Value = tarifas.saneamiento;
                        worksheet.Cells[row, 16].Value = tarifas.saneamiento_pporcentaje;
                        worksheet.Cells[row, 17].Value = tarifas.Porcentaje_Saneamiento;
                        worksheet.Cells[row, 18].Value = tarifas.saneamiento_pcuota;
                        worksheet.Cells[row, 19].Value = tarifas.saneamiento_cuota;
                        worksheet.Cells[row, 20].Value = tarifas.recargos_consumo;
                        worksheet.Cells[row, 21].Value = tarifas.recargos_todo;
                        worksheet.Cells[row, 22].Value = tarifas.IVA;
                        worksheet.Cells[row, 23].Value = tarifas.Porcentaje_Iva;
                        worksheet.Cells[row, 24].Value = tarifas.iva_consumo;
                        worksheet.Cells[row, 25].Value = tarifas.iva_alcantarillado;
                        worksheet.Cells[row, 26].Value = tarifas.iva_saneamiento;
                        worksheet.Cells[row, 27].Value = tarifas.iva_recargo;
                        worksheet.Cells[row, 28].Value = tarifas.v_uma_agua;
                        worksheet.Cells[row, 29].Value = tarifas.v_uma_drenaje;
                        worksheet.Cells[row, 30].Value = tarifas.v_uma_saneamiento;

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
                throw new Exception("Error al generar el catálogo de Tarifa en Excel", ex);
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

        public async Task<IEnumerable<SelectListItem>> ObtenerComboXusuario(int idusuario)
        {
            List<SelectListItem> listado = new List<SelectListItem>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vista_tarifa WHERE tipo_usuario = @usuario;";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@usuario", idusuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                               
                                SelectListItem option = new SelectListItem
                                {
                                    Value = reader["id_tarifa"].ToString(),  
                                    Text = reader["descripcion_Tarifa"] as string
                                };

                                listado.Add(option);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener combo de clientes: {ex.Message}");
            }

           
            return listado;
        }

    }

}



