using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using MySql.Data.MySqlClient;

namespace AQUA_CORE.Servicios
{

    public interface IRepositorioPaises
    {
        Task CrearAsync(CPaise objPais);
        Task EliminarAsync(int idPais);
        Task ModificarAsync(CPaise objPais);
        Task<IEnumerable<CPaise>> ObtenerListado();

        Task<CPaise> ObtenerDetalleAsync(int idPais);
    }
    public class RepositorioPaises : IRepositorioPaises
    {

        private readonly string connectionString;

        public RepositorioPaises(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CPaise>> ObtenerListado()
        {
            List<CPaise> listado = new List<CPaise>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_paises"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CPaise objPais = new CPaise

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    Idpais = (int)reader["idpais"],
                                    Codigo = (string)reader["codigo"],
                                    Pais = (string)reader["pais"],

                                };

                                listado.Add(objPais);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al obtener listado: {ex.Message}");
            }

            return listado;
        }


        public async Task CrearAsync(CPaise objPais)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO c_paises (CODIGO, PAIS) VALUES (@Value1, @Value2)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    insertCommand.Parameters.AddWithValue("@Value1", objPais.Codigo);
                    insertCommand.Parameters.AddWithValue("@Value2", objPais.Pais);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }


        public async Task ModificarAsync(CPaise objPais)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE C_PAISES SET CODIGO = @Value2, PAIS = @Value3 WHERE IDPAIS = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objPais.Idpais);
                        updateCommand.Parameters.AddWithValue("@Value2", objPais.Codigo);
                        updateCommand.Parameters.AddWithValue("@Value3", objPais.Pais);



                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar el registro: {ex.Message}");
            }
        }


        public async Task<CPaise> ObtenerDetalleAsync(int idPais)
        {
            CPaise paisDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM C_PAISES WHERE IDPAIS = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", idPais);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                paisDetalle = new CPaise

                                {
                                    Idpais = (int)reader["ispais"],
                                    Codigo = (string)reader["codigo"],
                                    Pais = (string)reader["pais"]

                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener los detalles: {ex.Message}");
                throw;
            }

            return paisDetalle;
        }


        public async Task EliminarAsync(int idPais)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM C_PAISES WHERE IDPAIS = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", idPais);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{idPais}' no existe.");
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


    }
}
