using AQUA_CORE.Models;
using MySqlConnector;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioRutas
    {
        Task CrearAsync(Rutas objRutas);
        Task<IEnumerable<Rutas>> ObtenerListado();
        Task ModificarAsync(Rutas objRutas);
        Task<Rutas> ObtenerDetalleAsync(string idRutas);
        Task EliminarAsync(string id);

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
                                    Id = (string)reader["id_ruta"],
                                    Nombre = (string)reader["Ruta"],
                                    IdRegion = (string)reader["id_region"],
                                    TomaLec = (TomaLecEnum)Enum.Parse(typeof(TomaLecEnum), (string)reader["TomaLec"]),
                                    Captura = (CapturaEnum)Enum.Parse(typeof(CapturaEnum), (string)reader["Captura"]),
                                    Calculo = (CalculoEnum)Enum.Parse(typeof(CalculoEnum), (string)reader["Calculo"]),
                                    Aplicacion = (AplicacionEnum)Enum.Parse(typeof(AplicacionEnum), (string)reader["Aplicacion"]),
                                    Cierre = (CierreEnum)Enum.Parse(typeof(CierreEnum), (string)reader["Cierre"]),
                                    NUsuarios = Convert.ToDouble(reader["N_Usuarios"])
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
        //create 
        public async Task CrearAsync(Rutas objRutas)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO rutas (id_ruta, Ruta, id_region, TomaLec, Captura, Calculo, Aplicacion, Cierre, N_Usuarios) " +
                                         "VALUES (@Id, @Nombre, @IdRegion, @TomaLec, @Captura, @Calculo, @Aplicacion, @Cierre, @NUsuarios)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Id", objRutas.Id);
                        insertCommand.Parameters.AddWithValue("@Nombre", objRutas.Nombre);
                        insertCommand.Parameters.AddWithValue("@IdRegion", objRutas.IdRegion);
                        insertCommand.Parameters.AddWithValue("@TomaLec", objRutas.TomaLec.ToString());
                        insertCommand.Parameters.AddWithValue("@Captura", objRutas.Captura.ToString());
                        insertCommand.Parameters.AddWithValue("@Calculo", objRutas.Calculo.ToString());
                        insertCommand.Parameters.AddWithValue("@Aplicacion", objRutas.Aplicacion.ToString());
                        insertCommand.Parameters.AddWithValue("@Cierre", objRutas.Cierre.ToString());
                        insertCommand.Parameters.AddWithValue("@NUsuarios", objRutas.NUsuarios);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear ruta: {ex.Message}");
            }
        }
        public async Task ModificarAsync(Rutas objRutas)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE rutas SET Ruta = @Nombre, id_region = @IdRegion, TomaLec = @TomaLec, " +
                                         "Captura = @Captura, Calculo = @Calculo, Aplicacion = @Aplicacion, " +
                                         "Cierre = @Cierre, N_Usuarios = @NUsuarios WHERE id_ruta = @Id";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Nombre", objRutas.Nombre);
                        updateCommand.Parameters.AddWithValue("@IdRegion", objRutas.IdRegion);
                        updateCommand.Parameters.AddWithValue("@TomaLec", objRutas.TomaLec.ToString());
                        updateCommand.Parameters.AddWithValue("@Captura", objRutas.Captura.ToString());
                        updateCommand.Parameters.AddWithValue("@Calculo", objRutas.Calculo.ToString());
                        updateCommand.Parameters.AddWithValue("@Aplicacion", objRutas.Aplicacion.ToString());
                        updateCommand.Parameters.AddWithValue("@Cierre", objRutas.Cierre.ToString());
                        updateCommand.Parameters.AddWithValue("@NUsuarios", objRutas.NUsuarios);
                        updateCommand.Parameters.AddWithValue("@Id", objRutas.Id);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }





        public async Task EliminarAsync(string idRutas)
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



        public async Task<Rutas> ObtenerDetalleAsync(string idRutas)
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
                                    Id = (string)reader["id_ruta"],
                                    Nombre = (string)reader["Ruta"],
                                    IdRegion = (string)reader["id_region"],
                                    TomaLec = (TomaLecEnum)Enum.Parse(typeof(TomaLecEnum), (string)reader["TomaLec"]),
                                    Captura = (CapturaEnum)Enum.Parse(typeof(CapturaEnum), (string)reader["Captura"]),
                                    Calculo = (CalculoEnum)Enum.Parse(typeof(CalculoEnum), (string)reader["Calculo"]),
                                    Aplicacion = (AplicacionEnum)Enum.Parse(typeof(AplicacionEnum), (string)reader["Aplicacion"]),
                                    Cierre = (CierreEnum)Enum.Parse(typeof(CierreEnum), (string)reader["Cierre"]),
                                    NUsuarios = Convert.ToDouble(reader["N_Usuarios"])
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


