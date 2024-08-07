using AQUA_CORE.Models;
using MySqlConnector;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioRutas
    {
        Task CrearAsync(Rutas objRutas);
        Task<IEnumerable<Rutas>> ObtenerListado();
        Task<IEnumerable<vrutas>> ObtenerListadoV();
        Task ModificarAsync(Rutas objRutas);
        Task<Rutas> ObtenerDetalleAsync(int idRutas);
        Task EliminarAsync(int id);

        Task<byte[]> ObtenerLogotipoEmpresaAsync(); // Agregar este método a la interfaz
        Task<string> ObtenerNombreEmpresaAsync();
    }

    public class RepositorioRutas : IRepositorioRutas
    {
        private readonly string connectionString;

        public RepositorioRutas(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        //Método ObtenerListado
        public async Task<IEnumerable<Rutas>> ObtenerListado()
        {
            List<Rutas> listado = new List<Rutas>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM rutas";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Rutas objRutas = new Rutas
                                {
                                    id_ruta = (int)reader["id_ruta"],
                                    Ruta = (string)reader["Ruta"],
                                    id_region = (int)reader["id_region"],
                                    TomaLec = (TomaLecEnum)Enum.Parse(typeof(TomaLecEnum), (string)reader["TomaLec"]),
                                    Captura = (CapturaEnum)Enum.Parse(typeof(CapturaEnum), (string)reader["Captura"]),
                                    Calculo = (CalculoEnum)Enum.Parse(typeof(CalculoEnum), (string)reader["Calculo"]),
                                    Aplicacion = (AplicacionEnum)Enum.Parse(typeof(AplicacionEnum), (string)reader["Aplicacion"]),
                                    Cierre = (CierreEnum)Enum.Parse(typeof(CierreEnum), (string)reader["Cierre"])
                                    
                                };

                                listado.Add(objRutas);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de rutas: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<vrutas>> ObtenerListadoV()
        {
            List<vrutas> listado = new List<vrutas>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vrutas"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vrutas objComunidades = new vrutas
                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)
                                    id_ruta = (int)reader["id_ruta"],
                                    Ruta = (string)reader["Ruta"],
                                    REGION = (string)reader["REGION"],
                                    TomaLec = (vTomaLecEnum)Enum.Parse(typeof(vTomaLecEnum), (string)reader["TomaLec"]),
                                    Captura = (vCapturaEnum)Enum.Parse(typeof(vCapturaEnum), (string)reader["Captura"]),
                                    Calculo = (vCalculoEnum)Enum.Parse(typeof(vCalculoEnum), (string)reader["Calculo"]),
                                    Aplicacion = (vAplicacionEnum)Enum.Parse(typeof(vAplicacionEnum), (string)reader["Aplicacion"]),
                                    Cierre = (vCierreEnum)Enum.Parse(typeof(vCierreEnum), (string)reader["Cierre"])

                                };

                                listado.Add(objComunidades);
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



        public async Task CrearAsync(Rutas objRutas)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO rutas (Ruta, id_region,TomaLec,Captura,Calculo,Aplicacion,Cierre) VALUES (@Value2, @Value3,@Value4,@Value5,@Value6,@Value7,@Value8)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    
                    insertCommand.Parameters.AddWithValue("@Value2", objRutas.Ruta);
                    insertCommand.Parameters.AddWithValue("@Value3", objRutas.id_region);
                    insertCommand.Parameters.AddWithValue("@Value4", objRutas.TomaLec);
                    insertCommand.Parameters.AddWithValue("@Value5", objRutas.Captura);
                    insertCommand.Parameters.AddWithValue("@Value6", objRutas.Calculo);
                    insertCommand.Parameters.AddWithValue("@Value7", objRutas.Aplicacion);
                    insertCommand.Parameters.AddWithValue("@Value8", objRutas.Cierre);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarAsync(Rutas objRutas)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE rutas SET Ruta = @Value2, id_region = @Value3, TomaLec = @Value4,Captura = @Value5, Calculo = @Value6,Aplicacion = @Value7, Cierre = @Value8 WHERE id_ruta = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objRutas.id_ruta);
                        updateCommand.Parameters.AddWithValue("@Value2", objRutas.Ruta);
                        updateCommand.Parameters.AddWithValue("@Value3", objRutas.id_region);
                        updateCommand.Parameters.AddWithValue("@Value4", objRutas.TomaLec);
                        updateCommand.Parameters.AddWithValue("@Value5", objRutas.Captura);
                        updateCommand.Parameters.AddWithValue("@Value6", objRutas.Calculo);
                        updateCommand.Parameters.AddWithValue("@Value7", objRutas.Aplicacion);
                        updateCommand.Parameters.AddWithValue("@Value8", objRutas.Cierre);



                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }




        public async Task EliminarAsync(int idRutas)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM rutas WHERE id_ruta = @Id";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Id", idRutas);

                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar ruta: {ex.Message}");
            }
        }



        public async Task<Rutas> ObtenerDetalleAsync(int idRutas)
        {
            Rutas rutaDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM rutas WHERE id_ruta = @Id";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Id", idRutas);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                rutaDetalle = new Rutas
                                {
                                    id_ruta = (int)reader["id_ruta"],
                                    Ruta = (string)reader["Ruta"],
                                    id_region = (int)reader["id_region"],
                                    TomaLec = (TomaLecEnum)Enum.Parse(typeof(TomaLecEnum), (string)reader["TomaLec"]),
                                    Captura = (CapturaEnum)Enum.Parse(typeof(CapturaEnum), (string)reader["Captura"]),
                                    Calculo = (CalculoEnum)Enum.Parse(typeof(CalculoEnum), (string)reader["Calculo"]),
                                    Aplicacion = (AplicacionEnum)Enum.Parse(typeof(AplicacionEnum), (string)reader["Aplicacion"]),
                                    Cierre = (CierreEnum)Enum.Parse(typeof(CierreEnum), (string)reader["Cierre"]),
                                    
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

            return rutaDetalle;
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

                    string selectQuery = "SELECT Nombre_Empresa FROM empresa";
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


