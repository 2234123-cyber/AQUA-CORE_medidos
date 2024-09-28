using AQUA_CORE.Models;
using MySql.Data.MySqlClient;

namespace AQUA_CORE.Servicios.Compras
{
    public interface IRepositorioElementosOC
    {
        Task CrearAsync(elementosoc elementos);
        Task<IEnumerable<elementosoc>> DocSiguienteRequi(int id);
        Task<IEnumerable<elementosoc>> DocAnteriorRequi(int id);
    }
    public class RepositorioElementosOC: IRepositorioElementosOC
    {
        private readonly string connectionString;

        public RepositorioElementosOC(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }
        public async Task<IEnumerable<elementosoc>> DocSiguienteRequi(int id)
        {
            List<elementosoc> listado = new List<elementosoc>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "select e.* from detordencompra as d inner join elementosoc as e on d.iddetordencompra=e.iddetordencompra where e.idrequisicion=" + id + " and d.status!='Cancelado'"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                elementosoc objDetrequisicion = new elementosoc

                                {
                                    id = (int)reader["id"],
                                    iddetrequisicion = (int)reader["iddetrequisicion"],
                                    idrequisicion = (int)reader["idrequisicion"],
                                    iddetordencompra = (int)reader["iddetordencompra"],
                                    idordencompra = (int)reader["idordencompra"]


                                };

                                listado.Add(objDetrequisicion);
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
        public async Task<IEnumerable<elementosoc>> DocAnteriorRequi(int id)
        {
            List<elementosoc> listado = new List<elementosoc>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "select e.* from detordencompra as d inner join elementosoc as e on d.iddetordencompra=e.iddetordencompra where e.idordencompra=" + id + " and d.status!='Cancelado'"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                elementosoc objDetrequisicion = new elementosoc

                                {
                                    id = (int)reader["id"],
                                    iddetrequisicion = (int)reader["iddetrequisicion"],
                                    idrequisicion = (int)reader["idrequisicion"],
                                    iddetordencompra = (int)reader["iddetordencompra"],
                                    idordencompra = (int)reader["idordencompra"]


                                };

                                listado.Add(objDetrequisicion);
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

        public async Task CrearAsync(elementosoc objDetrequisicion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO elementosoc ( idrequisicion, iddetrequisicion, idordencompra, iddetordencompra) VALUES ( @Value2, @Value3, @Value4, @Value5)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objDetrequisicion.idrequisicion);
                    insertCommand.Parameters.AddWithValue("@Value3", objDetrequisicion.iddetrequisicion);
                    insertCommand.Parameters.AddWithValue("@Value4", objDetrequisicion.idordencompra);
                    insertCommand.Parameters.AddWithValue("@Value5", objDetrequisicion.iddetordencompra);

                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }

    }
}
