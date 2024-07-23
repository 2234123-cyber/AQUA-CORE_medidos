using AQUA_CORE.Models;
using MySql.Data.MySqlClient;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioMunicipio
    {
        Task<IEnumerable<CMunicipio>> ObtenerListado();
        Task<CMunicipio> ObtenerDetalleAsync(int id);

    }

    public class RepositorioMunicipio : IRepositorioMunicipio
    {
        private readonly string connectionString;

        public RepositorioMunicipio(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CMunicipio>> ObtenerListado()
        {
            List<CMunicipio> listado = new List<CMunicipio>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_municipio"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CMunicipio objAlgoritmos = new CMunicipio

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    Descripcion = (string)reader["Descripcion"],
                                    

                                };

                                listado.Add(objAlgoritmos);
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

        public async Task<CMunicipio> ObtenerDetalleAsync(int id)
        {
            CMunicipio TipoConceptoDetalle = new CMunicipio();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  c_municipio WHERE IDMunicipio = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                TipoConceptoDetalle = new CMunicipio

                                {

                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    C_Municipio = (string)reader["C_Municipio"],
                                    C_Estado = (string)reader["C_Estado"],
                                    Descripcion = (string)reader["Descripcion"]

                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalles de Tipo Concepto: {ex.Message}");
                throw;
            }

            return TipoConceptoDetalle;
        }


    }
}