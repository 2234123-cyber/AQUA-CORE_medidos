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

        Task ModificarAsync(CConceptos objConceptos);
        Task<CConceptos> ObtenerDetalleAsync(string idConceptos);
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

                                    Id_Concepto = (string)reader["Id_Concepto"],
                                    Descripcion = (string)reader["Descripcion"],
                                    Tipo = (TipoConcepto)Enum.Parse(typeof(TipoConcepto), reader["Tipo"].ToString()),
                                    Monto_Inicial = Convert.ToDouble(reader["Monto_Inicial"]),
                                    Rubro = (string)reader["Rubro"],
                                    Sistema = Convert.ToByte(reader["Sistema"]),
                                    Tipo_Concepto = (string)reader["Tipo_Concepto"],
                                    AplicaIVA = Convert.ToByte(reader["AplicaIVA"]),
                                    cta_cont = (string)reader["cta_cont"],
                                    vsm = Convert.ToDouble(reader["vsm"]),
                                    obsoleto = Convert.ToByte(reader["obsoleto"]),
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

        public async Task CrearAsync(CConceptos objConceptos)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO conceptoscxc (Id_Concepto, Descripcion, Tipo, Monto_Inicial, Rubro,Sistema,Tipo_Concepto,AplicaIVA,cta_cont,vsm,obsoleto,unidadsat,clavesat,porcentaje) VALUES (@Value1, @Value2, @Value3, @Value4, @Value5, @Value6, @Value7, @Value8, @Value9, @Value10, @Value11, @Value12, @Value13, @Value14)";
                    // Agregar @values según sea el caso

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        //Reemplazar con el modelo recibido de acuerdo al caso
                        insertCommand.Parameters.AddWithValue("@Value1", objConceptos.Id_Concepto);
                        insertCommand.Parameters.AddWithValue("@Value2", objConceptos.Descripcion);
                        insertCommand.Parameters.AddWithValue("@Value3", objConceptos.Tipo.ToString());
                        insertCommand.Parameters.AddWithValue("@Value4", objConceptos.Monto_Inicial);
                        insertCommand.Parameters.AddWithValue("@Value5", objConceptos.Rubro);
                        insertCommand.Parameters.AddWithValue("@Value6", objConceptos.Sistema);
                        insertCommand.Parameters.AddWithValue("@Value7", objConceptos.Tipo_Concepto);
                        insertCommand.Parameters.AddWithValue("@Value8", objConceptos.AplicaIVA);
                        insertCommand.Parameters.AddWithValue("@Value9", objConceptos.cta_cont);
                        insertCommand.Parameters.AddWithValue("@Value10", objConceptos.vsm);
                        insertCommand.Parameters.AddWithValue("@Value11", objConceptos.obsoleto);
                        insertCommand.Parameters.AddWithValue("@Value12", objConceptos.unidadsat);
                        insertCommand.Parameters.AddWithValue("@Value13", objConceptos.clavesat);
                        insertCommand.Parameters.AddWithValue("@Value14", objConceptos.porcentaje);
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

                    string updateQuery = "UPDATE conceptoscxc SET Descripcion = @Value2, Tipo = @Value3, Monto_Inicial = @Value4, Rubro = @Value5,Sistema = @Value6,Tipo_Concepto = @Value7,AplicaIVA = @Value8,cta_cont = @Value9,vsm = @Value10,obsoleto = @Value11,unidadsat = @Value12,clavesat = @Value13,porcentaje = @Value14 WHERE Id_Concepto = @Value1,";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                    
                        updateCommand.Parameters.AddWithValue("@Value1", objConceptos.Id_Concepto);
                        updateCommand.Parameters.AddWithValue("@Value2", objConceptos.Descripcion);
                        updateCommand.Parameters.AddWithValue("@Value3", objConceptos.Tipo);
                        updateCommand.Parameters.AddWithValue("@Value4", objConceptos.Monto_Inicial);
                        updateCommand.Parameters.AddWithValue("@Value5", objConceptos.Rubro);
                        updateCommand.Parameters.AddWithValue("@Value6", objConceptos.Sistema);
                        updateCommand.Parameters.AddWithValue("@Value7", objConceptos.Tipo_Concepto);
                        updateCommand.Parameters.AddWithValue("@Value8", objConceptos.AplicaIVA);
                        updateCommand.Parameters.AddWithValue("@Value9", objConceptos.cta_cont);
                        updateCommand.Parameters.AddWithValue("@Value10", objConceptos.vsm);
                        updateCommand.Parameters.AddWithValue("@Value11", objConceptos.obsoleto);
                        updateCommand.Parameters.AddWithValue("@Value12", objConceptos.unidadsat);
                        updateCommand.Parameters.AddWithValue("@Value13", objConceptos.clavesat);
                        updateCommand.Parameters.AddWithValue("@Value14", objConceptos.porcentaje);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<CConceptos> ObtenerDetalleAsync(string idConcepto)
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
                        selectCommand.Parameters.AddWithValue("@Value1", idConcepto);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                conceptoDetalle = new CConceptos

                                {
                          
                                    Id_Concepto = (string)reader["Id_Concepto"],
                                    Descripcion = (string)reader["Descripcion"],
                                    Tipo = (TipoConcepto)Enum.Parse(typeof(TipoConcepto), reader["Tipo"].ToString()),
                                    Monto_Inicial = (double)reader["Monto_Inicial"],
                                    Rubro = (string)reader["Rubro"],
                                    Sistema = (byte)reader["Sistema"],
                                    Tipo_Concepto = (string)reader["Tipo_Concepto"],
                                    AplicaIVA = (byte)reader["AplicaIVA"],
                                    cta_cont = (string)reader["cta_cont"],
                                    vsm = (double)reader["vsm"],
                                    obsoleto = (byte)reader["obsoleto"],
                                    unidadsat = (string)reader["unidadsat"],
                                    clavesat = (string)reader["clavesat"],
                                    porcentaje = (double)reader["porcentaje"],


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



