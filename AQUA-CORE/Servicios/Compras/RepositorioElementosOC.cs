using AQUA_CORE.Models;
using MySql.Data.MySqlClient;

namespace AQUA_CORE.Servicios.Compras
{
    public interface IRepositorioElementosOC
    {
        Task CrearAsync(elementosoc elementos);
        Task<IEnumerable<elementosoc>> DocSiguienteRequi(int id);
        Task<IEnumerable<elementosoc>> DocAnteriorRequi(int id);

        Task<IEnumerable<elementosrecep>> DocSiguienteRecep(int id);
        Task<IEnumerable<elementosrecep>> DocAnteriorOC(int id);
        Task CrearReceAsync(elementosrecep objDetrequisicion);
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




        //public async Task<IEnumerable<elementosrecep>> DocSiguienteRecep(int id)
        //{
        //    List<elementosrecep> listado = new List<elementosrecep>();

        //    try
        //    {

        //        using (MySqlConnection connection = new MySqlConnection(connectionString))
        //        {
        //            await connection.OpenAsync();



        //            string selectQuery = "select e.* from detrecepcion as d inner join elementosrecep as e on d.iddetrecepcion=e.iddetrecepcion where e.idordencompra=" + id + " and d.status!='Cancelado'"; // Reemplaza con el nombre de tu tabla


        //            using (var selectCommand = new MySqlCommand(selectQuery, connection))
        //            {
        //                using (var reader = await selectCommand.ExecuteReaderAsync())
        //                {
        //                    while (await reader.ReadAsync())
        //                    {
        //                        elementosrecep objDetrequisicion = new elementosrecep

        //                        {
        //                            id = (int)reader["id"],                              
        //                            iddetordencompra = (int)reader["iddetordencompra"],
        //                            idordencompra = (int)reader["idordencompra"],
        //                            iddetrecepcion = (int)reader["iddetrecepcion"],
        //                            idrecepcion = (int)reader["idrecepcion"]


        //                        };

        //                        listado.Add(objDetrequisicion);
        //                    }
        //                }
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        // Manejo de excepciones
        //        Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
        //    }

        //    return listado;
        //}



        public async Task<IEnumerable<elementosrecep>> DocSiguienteRecep(int id)
        {
            List<elementosrecep> listado = new List<elementosrecep>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = @"
                SELECT e.* 
                FROM detrecepcion AS d 
                INNER JOIN elementosrecep AS e 
                ON d.iddetrecepcion = e.iddetrecepcion 
                WHERE e.idordencompra = @id 
                AND d.status != 'Cancelado'";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                elementosrecep objDetrequisicion = new elementosrecep
                                {
                                    id = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0,
                                    iddetordencompra = reader["iddetordencompra"] != DBNull.Value ? Convert.ToInt32(reader["iddetordencompra"]) : 0,
                                    idordencompra = reader["idordencompra"] != DBNull.Value ? Convert.ToInt32(reader["idordencompra"]) : 0,
                                    iddetrecepcion = reader["iddetrecepcion"] != DBNull.Value ? Convert.ToInt32(reader["iddetrecepcion"]) : 0,
                                    idrecepcion = reader["idrecepcion"] != DBNull.Value ? Convert.ToInt32(reader["idrecepcion"]) : 0
                                };

                                listado.Add(objDetrequisicion);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
                throw; // Re-lanza la excepción.
            }

            return listado;
        }





        public async Task<IEnumerable<elementosrecep>> DocAnteriorOC(int id)
        {
            List<elementosrecep> listado = new List<elementosrecep>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT e.* " +
                                         "FROM detrecepcion AS d " +
                                         "INNER JOIN elementosrecep AS e ON d.IDDetRecepcion = e.IDDetRecepcion " +
                                         "WHERE e.IDRecepcion = " + id +
                                         " AND d.status != 'Cancelado'";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                elementosrecep objDetrequisicion = new elementosrecep

                                {
                                    id = (int)reader["id"],
                                    iddetordencompra = (int)reader["iddetordencompra"],
                                    idordencompra = (int)reader["idordencompra"],
                                    iddetrecepcion = (int)reader["iddetrecepcion"],
                                    idrecepcion = (int)reader["idrecepcion"]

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

        public async Task CrearReceAsync(elementosrecep objDetrequisicion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO elementosrecep (idordencompra, iddetordencompra,idrecepcion,iddetrecepcion) VALUES ( @Value2, @Value3, @Value4, @Value5)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                   
                    insertCommand.Parameters.AddWithValue("@Value2", objDetrequisicion.idordencompra);
                    insertCommand.Parameters.AddWithValue("@Value3", objDetrequisicion.iddetordencompra);
                    insertCommand.Parameters.AddWithValue("@Value4", objDetrequisicion.iddetrecepcion);
                    insertCommand.Parameters.AddWithValue("@Value5", objDetrequisicion.idrecepcion);

                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }

    }
}
