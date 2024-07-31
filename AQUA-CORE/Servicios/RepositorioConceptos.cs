using AQUA_CORE.Models;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;
using static AQUA_CORE.Models.CConceptos;
using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioConceptos
    {
        Task CrearAsync(CConceptos objConceptos);
        Task<IEnumerable<CConceptos>> ObtenerListado();
        Task<IEnumerable<vista_conceptos>> ObtenerListadoV();


        Task ModificarAsync(CConceptos objConceptos);
        Task<CConceptos> ObtenerDetalleAsync(string id);
        Task EliminarAsync(string id);

        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();

    }

    public class RepositorioConcepto : IRepositorioConceptos
    {
        private readonly string connectionString;

        public RepositorioConcepto(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }


        public async Task<IEnumerable<CConceptos>> ObtenerListado()
        {
            List<CConceptos> listado = new List<CConceptos>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM conceptoscxc"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CConceptos objConceptos = new CConceptos

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    Id_Concepto = (int)reader["Id_Concepto"],
                                    Descripcion = (string)reader["Descripcion"],                        
                                    Monto_Inicial = Convert.ToDouble(reader["Monto_Inicial"]),
                                    Rubro = (string)reader["Rubro"],
                                    Sistema = reader.GetBoolean(reader.GetOrdinal("Sistema")),
                                    Tipo_Concepto = (string)reader["Tipo_Concepto"],
                                    AplicaIVA = reader.GetBoolean(reader.GetOrdinal("AplicaIVA")),
                                    cta_cont = (string)reader["cta_cont"],
                                    vsm = Convert.ToDouble(reader["vsm"]),
                                    obsoleto = reader.GetBoolean(reader.GetOrdinal("obsoleto")),
                                    unidadsat = (string)reader["unidadsat"],
                                    clavesat = (string)reader["clavesat"],
                                    porcentaje = Convert.ToDouble(reader["porcentaje"])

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


        public async Task<IEnumerable<vista_conceptos>> ObtenerListadoV()
        {
            List<vista_conceptos> listado = new List<vista_conceptos>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vista_conceptos"; // Reemplaza con el nombre de tu vista o tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vista_conceptos objConceptos = new vista_conceptos
                                {
                                    Id_Concepto = (int)reader["Id_Concepto"],

                                    Descripcion_concepto = reader["Descripcion_concepto"] as string,
                                    Monto_Inicial = Convert.ToDouble(reader["Monto_Inicial"]),
                                    Descripcion_rubro = reader["Descripcion_rubro"] as string,
                                    Sistema = reader.GetBoolean(reader.GetOrdinal("Sistema")),
                                    descripicion_TC = reader["descripicion_TC"] as string,
                                    AplicaIVA = reader.GetBoolean(reader.GetOrdinal("AplicaIVA")),
                                    cta_cont = reader["cta_cont"] as string,
                                    vsm = Convert.ToDouble(reader["vsm"]),
                                    obsoleto = reader.GetBoolean(reader.GetOrdinal("obsoleto")),
                                    unidadsat = reader["unidadsat"] as string,
                                    clavesat = reader["clavesat"] as string,
                                    porcentaje = Convert.ToDouble(reader["porcentaje"])
                                };

                                listado.Add(objConceptos);

                                // Depuración: Imprimir datos recuperados
                                //Console.WriteLine($"Id_Concepto: {objConceptos.Id_Concepto}, Descripcion_concepto: {objConceptos.Descripcion_concepto}, Monto_Inicial: {objConceptos.Monto_Inicial}");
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



        public async Task CrearAsync(CConceptos objConceptos)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO conceptoscxc (Descripcion, Monto_Inicial, Rubro,Sistema,Tipo_Concepto,AplicaIVA,cta_cont,vsm,obsoleto,unidadsat,clavesat,porcentaje) VALUES (@Value2, @Value3, @Value4, @Value5, @Value6, @Value7, @Value8, @Value9, @Value10, @Value11, @Value12, @Value13)";
                    // Agregar @values según sea el caso

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        //Reemplazar con el modelo recibido de acuerdo al caso
                        //insertCommand.Parameters.AddWithValue("@Value1", objConceptos.Id_Concepto);
                        insertCommand.Parameters.AddWithValue("@Value2", objConceptos.Descripcion);
                        insertCommand.Parameters.AddWithValue("@Value3", objConceptos.Monto_Inicial);
                        insertCommand.Parameters.AddWithValue("@Value4", objConceptos.Rubro);
                        insertCommand.Parameters.AddWithValue("@Value5", objConceptos.Sistema);
                        insertCommand.Parameters.AddWithValue("@Value6", objConceptos.Tipo_Concepto);
                        insertCommand.Parameters.AddWithValue("@Value7", objConceptos.AplicaIVA);
                        insertCommand.Parameters.AddWithValue("@Value8", objConceptos.cta_cont);
                        insertCommand.Parameters.AddWithValue("@Value9", objConceptos.vsm);
                        insertCommand.Parameters.AddWithValue("@Value10", objConceptos.obsoleto);
                        insertCommand.Parameters.AddWithValue("@Value11", objConceptos.unidadsat);
                        insertCommand.Parameters.AddWithValue("@Value12", objConceptos.clavesat);
                        insertCommand.Parameters.AddWithValue("@Value13", objConceptos.porcentaje);
                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear Concepto: {ex.Message}");
                throw;
            }

        }


        public async Task ModificarAsync(CConceptos objConceptos)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE conceptoscxc SET Descripcion = @Value2, Monto_Inicial = @Value3, Rubro = @Value4, Sistema = @Value5,Tipo_Concepto = @Value6,AplicaIVA = @Value7,cta_cont = @Value8,vsm = @Value9,obsoleto = @Value10,unidadsat = @Value11,clavesat = @Value12,porcentaje = @Value13 WHERE Id_Concepto = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                    
                        updateCommand.Parameters.AddWithValue("@Value1", objConceptos.Id_Concepto);
                        updateCommand.Parameters.AddWithValue("@Value2", objConceptos.Descripcion);
                        updateCommand.Parameters.AddWithValue("@Value3", objConceptos.Monto_Inicial);
                        updateCommand.Parameters.AddWithValue("@Value4", objConceptos.Rubro);
                        updateCommand.Parameters.AddWithValue("@Value5", objConceptos.Sistema);
                        updateCommand.Parameters.AddWithValue("@Value6", objConceptos.Tipo_Concepto);
                        updateCommand.Parameters.AddWithValue("@Value7", objConceptos.AplicaIVA);
                        updateCommand.Parameters.AddWithValue("@Value8", objConceptos.cta_cont);
                        updateCommand.Parameters.AddWithValue("@Value9", objConceptos.vsm);
                        updateCommand.Parameters.AddWithValue("@Value10", objConceptos.obsoleto);
                        updateCommand.Parameters.AddWithValue("@Value11", objConceptos.unidadsat);
                        updateCommand.Parameters.AddWithValue("@Value12", objConceptos.clavesat);
                        updateCommand.Parameters.AddWithValue("@Value13", objConceptos.porcentaje);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<CConceptos> ObtenerDetalleAsync(string id)
        {
            CConceptos conceptoDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM conceptoscxc WHERE Id_Concepto = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                conceptoDetalle = new CConceptos

                                {

                                    Id_Concepto = (int)reader["Id_Concepto"],
                                    Descripcion = (string)reader["Descripcion"],
                                    Monto_Inicial = (double)reader["Monto_Inicial"],
                                    Rubro = (string)reader["Rubro"],
                                    Sistema = reader.GetBoolean(reader.GetOrdinal("Sistema")),
                                    Tipo_Concepto = (string)reader["Tipo_Concepto"],
                                    AplicaIVA = reader.GetBoolean(reader.GetOrdinal("AplicaIVA")),
                                    cta_cont = (string)reader["cta_cont"],
                                    vsm = (double)reader["vsm"],
                                    obsoleto = reader.GetBoolean(reader.GetOrdinal("obsoleto")),
                                    unidadsat = (string)reader["unidadsat"],
                                    clavesat = (string)reader["clavesat"],
                                    porcentaje = (double)reader["porcentaje"]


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

        public async Task EliminarAsync(string Id_Concepto)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM conceptoscxc WHERE Id_Concepto = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", Id_Concepto);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{Id_Concepto}' no existe.");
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





    }

}



