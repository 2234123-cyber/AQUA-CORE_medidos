using AQUA_CORE.Models;
using MySqlConnector;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioAlgoritmos
    {
        Task CrearAsync(Algoritmos objAlgoritmos);
        Task<IEnumerable<Algoritmos>> ObtenerListado();

    }

    public class RepositorioAlgoritmo : IRepositorioAlgoritmos
    {
        private readonly string connectionString;

        public RepositorioAlgoritmo(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Algoritmos>> ObtenerListado()
        {
            List<Algoritmos> listado = new List<Algoritmos>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM ALGORITMOS"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Algoritmos objAlgoritmos = new Algoritmos
                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    clave = (int)reader["clave"],
                                    Descripcion = (string)reader["Descrip"],
                                    Accion = (string)reader["Accion"],
                                    NodeMeses = (int)reader["nodemeses"],
                                    CambiarEstado = (int)reader["cambiarestadoa"],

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

        public async Task CrearAsync(Algoritmos objAlgoritmos)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO ALGORITMOS (clave, Descrip, Accion, nodemeses, cambiarest adoa) VALUES (@Value1, @Value2, @Value3, @Value4, @Value5)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    insertCommand.Parameters.AddWithValue("@Value1", objAlgoritmos.clave);
                    insertCommand.Parameters.AddWithValue("@Value2", objAlgoritmos.Descripcion);
                    insertCommand.Parameters.AddWithValue("@Value3", objAlgoritmos.Accion);
                    insertCommand.Parameters.AddWithValue("@Value4", objAlgoritmos.NodeMeses);
                    insertCommand.Parameters.AddWithValue("@Value5", objAlgoritmos.CambiarEstado);
                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }
    }

}




