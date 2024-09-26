using AQUA_CORE.Models.Compras;
using MySql.Data.MySqlClient;

namespace AQUA_CORE.Servicios.Compras
{
    public interface IRepositorioCompras
    {
        Task<IEnumerable<VCarritoC>> ObtenerListadoV();
        Task<IEnumerable<CarritoC>> ObtenerListado();
    }
    public class RepositorioCompras : IRepositorioCompras
    {
        private readonly string connectionString;

        public RepositorioCompras(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }


        public async Task<IEnumerable<CarritoC>> ObtenerListado()
        {
            List<CarritoC> listado = new List<CarritoC>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM carritoc"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CarritoC objConceptos = new CarritoC

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDCarrito = (int)reader["IDCarrito"],
                                    Usuario = (string)reader["usuario"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = (int)reader["Cantidad"],
                                    Precio = Convert.ToDecimal("Precio"),
                                    Nota = (string)reader["Nota"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    IDProveedor = (int)reader["IDProveedor"]
                                    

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

        public async Task<IEnumerable<VCarritoC>> ObtenerListadoV()
        {
            List<VCarritoC> listado = new List<VCarritoC>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM VCarritoC"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                VCarritoC objConceptos = new VCarritoC

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    idcarrito = (int)reader["idcarrito"],
                                    concepto = (string)reader["concepto"],
                                    usuario = (string)reader["usuario"],
                                    unidad = (string)reader["unidad"],
                                    cantidad = Convert.ToDecimal("cantidad"),
                                    precio = Convert.ToDecimal("precio"),
                                    nota = (string)reader["nota"],
                                    idproveedor = (int)reader["idproveedor"]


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

    }

}
