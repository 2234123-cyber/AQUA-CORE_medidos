using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using MySql.Data.MySqlClient;

namespace AQUA_CORE.Servicios.Compras
{
    public interface IRepositorioResumenT
    {
        
        Task<List<ResumenT>> ObtenerTotalesCarrito(string usuario);
        Task<List<ResumenT>> ObtenerTotalesCarritoR(string usuario);
        Task<List<ResumenT>> ObtenerTotalesCarritoRecep(string usuario);
        Task<List<ResumenT>> ObtenerTotalesRequi(int idrequi);
        Task<List<ResumenT>> ObtenerTotalesCompra(int idcompra);
        Task<List<ResumenT>> ObtenerTotalesDevolucion(int iddevo);
        Task<List<ResumenT>> ObtenerTotalesRecepcion(int idrecep);

        Task<List<ResumenTV>> ObtenerTotalesCarritoV(string usuario);
    }
    public class RepositorioResumenTotales : IRepositorioResumenT
    {
        private readonly string connectionString;

        public RepositorioResumenTotales(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }
        public async Task<List<ResumenT>> ObtenerTotalesRequi(int idrequi)
        {
            List<ResumenT> resumenes = new List<ResumenT>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "select subtotal, iva, total from encrequisicion where idrequisicion=" + idrequi;

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", idrequi);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var resumenT = new ResumenT
                                {
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("Total"))
                                };

                                resumenes.Add(resumenT);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener totales del carrito: {ex.Message}");
            }

            return resumenes;
        }

        public async Task<List<ResumenT>> ObtenerTotalesCarrito(string id)
        {
            List<ResumenT> resumenes = new List<ResumenT>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT SUM(subquery.importe) AS Subtotal, SUM(subquery.importeiva) AS IVA, SUM(subquery.importetotal) AS Total FROM (SELECT (c.precio * c.cantidad) AS importe, CASE WHEN cx.aplicaiva THEN ((c.precio * c.cantidad) * 0.16) ELSE 0 END AS importeiva, ((c.precio * c.cantidad) + CASE WHEN cx.aplicaiva THEN ((c.precio * c.cantidad) * 0.16) ELSE 0 END) AS importetotal FROM carritoc AS c INNER JOIN conceptoscxc AS cx ON cx.Id_Concepto = c.IDConcepto WHERE c.usuario = @id) AS subquery;";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var resumenT = new ResumenT
                                {
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("Total"))
                                };

                                resumenes.Add(resumenT);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener totales del carrito: {ex.Message}");
            }

            return resumenes;
        }



        public async Task<List<ResumenTV>> ObtenerTotalesCarritoV(string id)
        {
            List<ResumenTV> resumenes = new List<ResumenTV>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = @"
                SELECT 
                    SUM(subquery.importe) AS Subtotal, 
                    SUM(subquery.importeiva) AS IVA, 
                    SUM(subquery.importetotal) AS Total 
                FROM 
                    (SELECT 
                        (c.precio * c.cantidad) AS importe, 
                        CASE WHEN cx.aplicaiva THEN ((c.precio * c.cantidad) * 0.16) ELSE 0 END AS importeiva, 
                        ((c.precio * c.cantidad) + CASE WHEN cx.aplicaiva THEN ((c.precio * c.cantidad) * 0.16) ELSE 0 END) AS importetotal 
                    FROM 
                        carritov AS c 
                    INNER JOIN 
                        conceptoscxc AS cx ON cx.Id_Concepto = c.IDConcepto 
                    WHERE 
                        c.usuario = @id) AS subquery;";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var resumenT = new ResumenTV
                                {
                                    Subtotal = !reader.IsDBNull(reader.GetOrdinal("Subtotal")) ? reader.GetDecimal(reader.GetOrdinal("Subtotal")) : 0,
                                    IVA = !reader.IsDBNull(reader.GetOrdinal("IVA")) ? reader.GetDecimal(reader.GetOrdinal("IVA")) : 0,
                                    Total = !reader.IsDBNull(reader.GetOrdinal("Total")) ? reader.GetDecimal(reader.GetOrdinal("Total")) : 0
                                };

                                resumenes.Add(resumenT);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener totales del carrito: {ex.Message}");
            }

            return resumenes;
        }



        public async Task<List<ResumenT>> ObtenerTotalesCarritoR(string id)
        {
            List<ResumenT> resumenes = new List<ResumenT>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT SUM(subquery.importe) AS Subtotal, SUM(subquery.importeiva) AS IVA, " +
                        "SUM(subquery.importetotal) AS Total FROM (SELECT (c.costo * c.cantidad) AS importe, " +
                        "CASE WHEN cx.aplicaiva THEN ((c.costo * c.cantidad) * 0.16) ELSE 0 END AS importeiva, " +
                        "((c.costo * c.cantidad) + CASE WHEN cx.aplicaiva THEN ((c.costo * c.cantidad) * 0.16) ELSE 0 END)" +
                        " AS importetotal FROM carritorequi AS c INNER JOIN conceptoscxc AS cx ON cx.Id_Concepto = c.IDConcepto" +
                        " WHERE c.usuario = @id) AS subquery;";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var resumenT = new ResumenT
                                {
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("Total"))
                                };

                                resumenes.Add(resumenT);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener totales del carrito: {ex.Message}");
            }

            return resumenes;
        }

        public async Task<List<ResumenT>> ObtenerTotalesCarritoRecep(string id)
        {
            List<ResumenT> resumenes = new List<ResumenT>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT SUM(subquery.importe) AS Subtotal, SUM(subquery.importeiva) AS IVA," +
                        " SUM(subquery.importetotal) AS Total FROM (SELECT (c.Costo * c.Cantidad) AS importe, " +
                        "CASE WHEN cx.aplicaiva THEN ((c.Costo * c.Cantidad) * 0.16) ELSE 0 END AS importeiva, " +
                        "((c.Costo * c.Cantidad) + CASE WHEN cx.aplicaiva THEN ((c.Costo * c.Cantidad) * 0.16) ELSE 0 END) " +
                        "AS importetotal FROM carritorecepcion AS c INNER JOIN conceptoscxc AS cx ON cx.Id_Concepto = c.IDConcepto WHERE c.usuario = @id) " +
                        "AS subquery;";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var resumenT = new ResumenT
                                {
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("Total"))
                                };

                                resumenes.Add(resumenT);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener totales del carrito: {ex.Message}");
            }

            return resumenes;
        }


        public async Task<List<ResumenT>> ObtenerTotalesCompra(int idcompra)
        {
            List<ResumenT> resumenes = new List<ResumenT>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "select subtotal, iva, total from encordencompra where idordencompra=" + idcompra;

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", idcompra);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var resumenT = new ResumenT
                                {
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("Total"))
                                };

                                resumenes.Add(resumenT);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener totales del carrito: {ex.Message}");
            }

            return resumenes;
        }




        public async Task<List<ResumenT>> ObtenerTotalesDevolucion(int iddevo)
        {
            List<ResumenT> resumenes = new List<ResumenT>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "select subtotal, iva, total from encdevolucion where iddevolucion=" + iddevo;

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", iddevo);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var resumenT = new ResumenT
                                {
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("Total"))
                                };

                                resumenes.Add(resumenT);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener totales del carrito: {ex.Message}");
            }

            return resumenes;
        }



        public async Task<List<ResumenT>> ObtenerTotalesRecepcion(int idrecep)
        {
            List<ResumenT> resumenes = new List<ResumenT>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "select subtotal, iva, total from encrecepcion where idrecepcion=" + idrecep;

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", idrecep);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var resumenT = new ResumenT
                                {
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("Total"))
                                };

                                resumenes.Add(resumenT);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener totales del carrito: {ex.Message}");
            }

            return resumenes;
        }

    }
}
