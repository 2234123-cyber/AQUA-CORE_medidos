using AQUA_CORE.Models;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using Document = iText.Layout.Document;



namespace AQUA_CORE.Servicios.Compras
{

    public interface IRepositorioMovimientosKardex
    {

        Task CrearAsync(MovimientosKardex objMovimientosKardex);
        Task<IEnumerable<MovimientosKardex>> ObtenerListado(int idAlmacen, int idConcepto);

       
    }

    public class RepositorioMovimientosKardex : IRepositorioMovimientosKardex
    {

        private readonly string connectionString;

        public RepositorioMovimientosKardex(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }



        //public async Task<IEnumerable<MovimientosKardex>> ObtenerListado(int idConcepto, int idAlmacen)
        //{
        //    List<MovimientosKardex> listado = new List<MovimientosKardex>();
        //    try
        //    {
        //        using (MySqlConnection connection = new MySqlConnection(connectionString))
        //        {
        //            await connection.OpenAsync();
        //            string selectQuery = "SELECT * FROM movimientoskardex WHERE IDConcepto = @idConcepto AND IDAlmacen = @idAlmacen";
        //            using (var selectCommand = new MySqlCommand(selectQuery, connection))
        //            {
        //                selectCommand.Parameters.AddWithValue("@idConcepto", idConcepto);
        //                selectCommand.Parameters.AddWithValue("@idAlmacen", idAlmacen);

        //                using (var reader = await selectCommand.ExecuteReaderAsync())
        //                {
        //                    while (await reader.ReadAsync())
        //                    {
        //                        MovimientosKardex objMovimientosKardex = new MovimientosKardex
        //                        {
        //                            IDMovimiento = (int)reader["IDMovimiento"],
        //                            Fecha = (DateTime)reader["Fecha"],
        //                            IDConcepto = (int)reader["IDConcepto"],
        //                            Accion = (string)reader["Accion"],
        //                            cantidad = (decimal)reader["cantidad"],
        //                            Documento = (string)reader["Documento"],
        //                            NoDocumento = (int)reader["NoDocumento"],
        //                            Lote = (string)reader["Lote"],
        //                            IDAlmacen = (int)reader["IDAlmacen"],
        //                            TipoOperacion = (string)reader["TipoOperacion"],
        //                            acumulado = (decimal)reader["acumulado"],
        //                            observacion = (string)reader["observacion"],
        //                            Usuario = (string)reader["Usuario"]
        //                        };
        //                        listado.Add(objMovimientosKardex);
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
        //    }
        //    return listado;
        //}




        public async Task<IEnumerable<MovimientosKardex>> ObtenerListado(int idConcepto, int idAlmacen)
        {
            List<MovimientosKardex> listado = new List<MovimientosKardex>();
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = @"
                    SELECT mk.*, c.Descripcion AS DescripcionConcepto, a.Nombre_almacen AS NombreAlmacen
                    FROM movimientoskardex mk
                    JOIN conceptoscxc c ON mk.IDConcepto = c.Id_Concepto
                    JOIN c_almacenes a ON mk.IDAlmacen = a.IDAlmacenes
                    WHERE mk.IDConcepto = @idConcepto
                    AND mk.IDAlmacen = @idAlmacen order by idmovimiento desc";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@idConcepto", idConcepto);
                        selectCommand.Parameters.AddWithValue("@idAlmacen", idAlmacen);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                MovimientosKardex objMovimientosKardex = new MovimientosKardex
                                {
                                    IDMovimiento = (int)reader["IDMovimiento"],
                                    FechaMovimiento = (DateTime)reader["FechaMovimiento"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Accion = (string)reader["Accion"],
                                    Cantidad = (decimal)reader["Cantidad"],
                                    Documento = (string)reader["Documento"],
                                    NoDocumento = (int)reader["NoDocumento"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    TipoOperacion = (string)reader["TipoOperacion"],
                    
                                    Existencia = (decimal)reader["Existencia"],
                                    Apartado = (decimal)reader["Apartado"],
                                    PorLlegar = (decimal)reader["PorLlegar"],
                                    observacion = (string)reader["observacion"],
                                    Usuario = (string)reader["Usuario"],
                                    DescripcionConcepto = (string)reader["DescripcionConcepto"], // atributo consulta
                                    NombreAlmacen = (string)reader["NombreAlmacen"] // atributo consulta
                                };
                                listado.Add(objMovimientosKardex);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
            }
            return listado;
        }




        public async Task CrearAsync(MovimientosKardex objMovimientosKardex)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO movimientoskardex ( FechaMovimiento, IDConcepto, Accion, cantidad,Documento,NoDocumento,IDAlmacen,TipoOperacion,Existencia,Apartado,PorLlegar,observacion,Usuario,Acumulado) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9,@Value10,@Value11,@Value12,@Value13,@Value14,@Value15)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objMovimientosKardex.FechaMovimiento);
                    insertCommand.Parameters.AddWithValue("@Value3", objMovimientosKardex.IDConcepto);
                    insertCommand.Parameters.AddWithValue("@Value4", objMovimientosKardex.Accion);
                    insertCommand.Parameters.AddWithValue("@Value5", objMovimientosKardex.Cantidad);
                    insertCommand.Parameters.AddWithValue("@Value6", objMovimientosKardex.Documento);
                    insertCommand.Parameters.AddWithValue("@Value7", objMovimientosKardex.NoDocumento);
                    insertCommand.Parameters.AddWithValue("@Value8", objMovimientosKardex.IDAlmacen);
                    insertCommand.Parameters.AddWithValue("@Value9", objMovimientosKardex.TipoOperacion);
                    //insertCommand.Parameters.AddWithValue("@Value10", objMovimientosKardex.Lote);
                    insertCommand.Parameters.AddWithValue("@Value10", objMovimientosKardex.Existencia);
                    insertCommand.Parameters.AddWithValue("@Value11", objMovimientosKardex.Apartado);
                    insertCommand.Parameters.AddWithValue("@Value12", objMovimientosKardex.PorLlegar);
                    insertCommand.Parameters.AddWithValue("@Value13", objMovimientosKardex.observacion);
                    insertCommand.Parameters.AddWithValue("@Value14", objMovimientosKardex.Usuario);
                    insertCommand.Parameters.AddWithValue("@Value15", objMovimientosKardex.Acumulado);
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }

    }
}
