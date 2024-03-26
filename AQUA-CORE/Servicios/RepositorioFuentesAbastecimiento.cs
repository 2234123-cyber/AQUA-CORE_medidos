using AQUA_CORE.Models;
using MySqlConnector;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioFuentesAbastecimiento
    {
        Task CrearAsync(FuentesAbastecimiento objFuentesAbastecimiento);
        Task<IEnumerable<FuentesAbastecimiento>> ObtenerListado();
        Task ModificarAsync(FuentesAbastecimiento objFuentesAbastecimiento);
        Task<FuentesAbastecimiento> ObtenerDetalleAsync(string idFuentesAbastecimiento);
        Task EliminarAsync(string id);

    }

    public class RepositorioFuentesAbastecimiento : IRepositorioFuentesAbastecimiento
    {
        private readonly string connectionString;

        public RepositorioFuentesAbastecimiento(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        //Método ObtenerListado
        public async Task<IEnumerable<FuentesAbastecimiento>> ObtenerListado()
        {
            List<FuentesAbastecimiento> listado = new List<FuentesAbastecimiento>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM fuentesabastecimiento";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                FuentesAbastecimiento objFuentesAbastecimiento = new FuentesAbastecimiento
                                {
                                    id_fuente = (string)reader["id_ruta"],
                                    NombreFuenteAbastecimiento = (string)reader["NombreFuenteAbastecimiento"],
                                    MetrosCubicos = (string)reader["MetrosCubicos"],
                                   
                                };

                                listado.Add(objFuentesAbastecimiento);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de fuentes: {ex.Message}");
            }

            return listado;
        }
        public async Task CrearAsync(FuentesAbastecimiento objFuentesAbastecimiento)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO FuentesAbastecimiento (id_fuente, NombreFuenteAbastecimiento, MetrosCubicos) " +
                                         "VALUES (@id_fuente, @NombreFuenteAbastecimiento, @MetrosCubicos)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@id_fuente", objFuentesAbastecimiento.id_fuente);
                        insertCommand.Parameters.AddWithValue("@NombreFuenteAbastecimiento", objFuentesAbastecimiento.NombreFuenteAbastecimiento);
                        insertCommand.Parameters.AddWithValue("@MetrosCubicos", objFuentesAbastecimiento.MetrosCubicos);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear fuente: {ex.Message}");
            }
        }

        public async Task ModificarAsync(FuentesAbastecimiento objFuentesAbastecimiento)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE fuentesabastecimiento SET FuentesAbastecimmiento = @Nombre, id_region = @IdRegion, TomaLec = @TomaLec, " +
                                         "Captura = @Captura, Calculo = @Calculo, Aplicacion = @Aplicacion, " +
                                         "Cierre = @Cierre, N_Usuarios = @NUsuarios WHERE id_ruta = @Id";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@id_fuente", objFuentesAbastecimiento.id_fuente);
                        updateCommand.Parameters.AddWithValue("@NombreFuenteAbastecimiento", objFuentesAbastecimiento.NombreFuenteAbastecimiento);
                        updateCommand.Parameters.AddWithValue("@MetrosCubicos", objFuentesAbastecimiento.MetrosCubicos.ToString());
                       

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar fuente: {ex.Message}");
            }
        }





        public async Task EliminarAsync(string idFuentesAbastecimiento)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM fuentesabastecimiento WHERE id_fuente = @Id";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Id", idFuentesAbastecimiento);

                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar fuente: {ex.Message}");
            }
        }



        public async Task<FuentesAbastecimiento> ObtenerDetalleAsync(string idFuentesAbastecimiento)
        {
            FuentesAbastecimiento fuenteDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM fuentesabastecimiento WHERE id_fuente = @Id";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Id", idFuentesAbastecimiento);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                fuenteDetalle = new FuentesAbastecimiento
                                {
                                    id_fuente = (string)reader["id_fuente"],
                                    NombreFuenteAbastecimiento = (string)reader["NombreFuenteAbastecimiento"],
                                    MetrosCubicos = (string)reader["MetrosCubicos"],
                                   
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de fuente: {ex.Message}");
            }

            return fuenteDetalle;
        }



    }
}


