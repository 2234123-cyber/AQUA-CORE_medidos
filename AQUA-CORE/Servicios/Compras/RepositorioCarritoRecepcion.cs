using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios.Compras
{

    public interface IRepositorioCarritoRecepcion
    {
        Task CrearAsync(carritorecepcion objcarritorecepcion);
        Task<IEnumerable<carritorecepcion>> ObtenerListado();




    }

    public class RepositorioCarritoRecepcion : IRepositorioCarritoRecepcion
    {
        private readonly string connectionString;

        public RepositorioCarritoRecepcion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<carritorecepcion>> ObtenerListado()
        {
            List<carritorecepcion> listado = new List<carritorecepcion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM carritorecepcion"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                carritorecepcion objrecepcion = new carritorecepcion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDCarrito = (int)reader["IDCarrito"],
                                    IDOrdenC = (int)reader["IDOrdenC"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = (decimal)reader["Cantidad"],
                                    Costo = (decimal)reader["Costo"],
                                    Importe = (decimal)reader["Importe"],
                                    Nota = (string)reader["Nota"],
                                    Usuario = (string)reader["Usuario"],
                                    IDDetExterna = (int)reader["IDDetExterna"],
                                    

                                };

                                listado.Add(objrecepcion);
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

        public async Task CrearAsync(carritorecepcion carritorecepcion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO carritorecepcion (IDOrdenC, IDConcepto, Cantidad,Costo,Importe,Nota,Usuario,IDDetExterna) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                 
                    insertCommand.Parameters.AddWithValue("@Value2", carritorecepcion.IDOrdenC);
                    insertCommand.Parameters.AddWithValue("@Value3", carritorecepcion.IDConcepto);
                    insertCommand.Parameters.AddWithValue("@Value4", carritorecepcion.Cantidad);
                    insertCommand.Parameters.AddWithValue("@Value5", carritorecepcion.Costo);
                    insertCommand.Parameters.AddWithValue("@Value6", carritorecepcion.Importe);
                    insertCommand.Parameters.AddWithValue("@Value7", carritorecepcion.Nota);
                    insertCommand.Parameters.AddWithValue("@Value8", carritorecepcion.Usuario);
                    insertCommand.Parameters.AddWithValue("@Value9", carritorecepcion.IDDetExterna);
   
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }




    }

}



