using AQUA_CORE.Models;
using AQUA_CORE.Models.Cfdi;
using AQUA_CORE.Models.Compras;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Document = iText.Layout.Document;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace AQUA_CORE.Servicios.Cfdi
{

    public interface IRepositorioFacturaProv
    {
        Task CrearAsync(encfacturaprov factura);
        
        Task ModificarAsync(encfacturaprov factura);
        Task<encfacturaprov> ObtenerDetalleAsync(int idFactura);
        Task EliminarAsync(int idFactura);

        //Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<encfacturaprov> facturas, string nombreEmpresa);

        IEnumerable<VEncFacturaProvSaldo> ObtenerFacturas(string consultaSql);
        IEnumerable<resumenfac> ObtenerResumen(string consultaSqlResumen);
        IEnumerable<Proveedor> ObtenerProveedores();

        Task<encfacturaprov> ObtenerFacturaProveedorAsync(int idFactura);
        Task InsertarContratoVsFacturaAsync(int idFactura, int idContrato, int idProveedor);

        Task InsertarFacturaLicitacionAsync(int idFactura, int idLicitacion, int idProveedor);
    }


    public class RepositorioFacturaProv : IRepositorioFacturaProv
    {
        private readonly string connectionString;

        public RepositorioFacturaProv (IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }


        // Obtener todas las facturas con filtros aplicados
        // Crear nueva factura
        public async Task CrearAsync(encfacturaprov factura)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"INSERT INTO EncfacturaProv 
                                (IDProveedor, NoRecepcion, Fecha, FechaRevision, FechaVencimiento, Serie, Numero, Nombre_Proveedor, Subtotal, IVA, Total, UUID, RutaXML, RutaPDF, TC, IDMoneda, Moneda, Metododepago, Estado, pagada, Formadepago, ConPagos)
                                VALUES 
                                (@IDProveedor, @NoRecepcion, @Fecha, @FechaRevision, @FechaVencimiento, @Serie, @Numero, @Nombre_Proveedor, @Subtotal, @IVA, @Total, @UUID, @RutaXML, @RutaPDF, @TC, @IDMoneda, @Moneda, @Metododepago, @Estado, @pagada, @Formadepago, @ConPagos)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Asignación de parámetros
                        command.Parameters.AddWithValue("@IDProveedor", factura.IDProveedor);
                        command.Parameters.AddWithValue("@NoRecepcion", factura.NoRecepcion);
                        command.Parameters.AddWithValue("@Fecha", factura.Fecha);
                        command.Parameters.AddWithValue("@FechaRevision", factura.FechaRevision);
                        command.Parameters.AddWithValue("@FechaVencimiento", factura.FechaVencimiento);
                        command.Parameters.AddWithValue("@Serie", factura.Serie);
                        command.Parameters.AddWithValue("@Numero", factura.Numero);
                        command.Parameters.AddWithValue("@Nombre_Proveedor", factura.Nombre_Proveedor);
                        command.Parameters.AddWithValue("@Subtotal", factura.Subtotal);
                        command.Parameters.AddWithValue("@IVA", factura.IVA);
                        command.Parameters.AddWithValue("@Total", factura.Total);
                        command.Parameters.AddWithValue("@UUID", factura.UUID);
                        command.Parameters.AddWithValue("@RutaXML", factura.RutaXML);
                        command.Parameters.AddWithValue("@RutaPDF", factura.RutaPDF);
                        command.Parameters.AddWithValue("@TC", factura.TC);
                        command.Parameters.AddWithValue("@IDMoneda", factura.IDMoneda);
                        command.Parameters.AddWithValue("@Moneda", factura.Moneda);
                        command.Parameters.AddWithValue("@Metododepago", factura.Metododepago);
                        command.Parameters.AddWithValue("@Estado", factura.Estado);
                        command.Parameters.AddWithValue("@pagada", factura.pagada);
                        command.Parameters.AddWithValue("@Formadepago", factura.Formadepago);
                        command.Parameters.AddWithValue("@ConPagos", factura.ConPagos);

                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores
                Console.WriteLine($"Error al crear factura: {ex.Message}");
            }
        }

       

      




        // Obtener el detalle de una factura por ID
        public async Task<encfacturaprov> ObtenerDetalleAsync(int idFactura)
        {
            encfacturaprov factura = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM EncfacturaProv WHERE ID = @IDFactura";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IDFactura", idFactura);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                factura = new encfacturaprov
                                {
                                    ID = Convert.ToInt32(reader["ID"]),
                                    IDProveedor = Convert.ToInt32(reader["IDProveedor"]),
                                    NoRecepcion = Convert.ToInt32(reader["NoRecepcion"]),
                                    Fecha = Convert.ToDateTime(reader["Fecha"]),
                                    FechaRevision = Convert.ToDateTime(reader["FechaRevision"]),
                                    FechaVencimiento = Convert.ToDateTime(reader["FechaVencimiento"]),
                                    Serie = reader["Serie"].ToString(),
                                    Numero = reader["Numero"].ToString(),
                                    Nombre_Proveedor = reader["Nombre_Proveedor"].ToString(),
                                    Subtotal = Convert.ToDecimal(reader["Subtotal"]),
                                    IVA = Convert.ToDecimal(reader["IVA"]),
                                    Total = Convert.ToDecimal(reader["Total"]),
                                    UUID = reader["UUID"].ToString(),
                                    RutaXML = reader["RutaXML"].ToString(),
                                    RutaPDF = reader["RutaPDF"].ToString(),
                                    TC = Convert.ToDecimal(reader["TC"]),
                                    IDMoneda = Convert.ToInt32(reader["IDMoneda"]),
                                    Moneda = reader["Moneda"].ToString(),
                                    Metododepago = reader["Metododepago"].ToString(),
                                    Estado = reader["Estado"].ToString(),
                                    pagada = Convert.ToBoolean(reader["pagada"]),
                                    Formadepago = reader["Formadepago"].ToString(),
                                    ConPagos = Convert.ToBoolean(reader["ConPagos"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores
                Console.WriteLine($"Error al obtener detalles de la factura: {ex.Message}");
            }

            return factura;
        }

        // Modificar una factura existente
        public async Task ModificarAsync(encfacturaprov factura)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"UPDATE EncfacturaProv SET 
                                 IDProveedor = @IDProveedor,
                                 NoRecepcion = @NoRecepcion,
                                 Fecha = @Fecha,
                                 
                                 WHERE ID = @ID";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Asignación de parámetros
                        command.Parameters.AddWithValue("@ID", factura.ID);
                        command.Parameters.AddWithValue("@IDProveedor", factura.IDProveedor);
                        command.Parameters.AddWithValue("@NoRecepcion", factura.NoRecepcion);
                        command.Parameters.AddWithValue("@Fecha", factura.Fecha);
                        // Otros parámetros...

                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores
                Console.WriteLine($"Error al modificar factura: {ex.Message}");
            }
        }

        // Eliminar una factura
        public async Task EliminarAsync(int idFactura)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "DELETE FROM EncfacturaProv WHERE ID = @IDFactura";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IDFactura", idFactura);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores
                Console.WriteLine($"Error al eliminar factura: {ex.Message}");
            }
        }


        public IEnumerable<VEncFacturaProvSaldo> ObtenerFacturas(string consultaSql)
        {
            List<VEncFacturaProvSaldo> facturas = new List<VEncFacturaProvSaldo>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(consultaSql, connection);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        facturas.Add(new VEncFacturaProvSaldo
                        {
                            ID = Convert.ToInt32(reader["ID"]),
                            Numero = reader["Numero"].ToString(),
                            Nombre_Proveedor = reader["Nombre_Proveedor"].ToString(),
                            // Mapea los demás campos necesarios
                        });
                    }
                }
            }
            return facturas;
        }

        public IEnumerable<resumenfac> ObtenerResumen(string consultaSqlResumen)
        {
            List<resumenfac> resumenes = new List<resumenfac>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(consultaSqlResumen, connection);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resumenes.Add(new resumenfac
                        {
                            MonedaOrigen = reader["MonedaOrigen"].ToString(),
                            Subtotal = Convert.ToDecimal(reader["Subtotal"]),
                            IVA = Convert.ToDecimal(reader["IVA"]),
                            Total = Convert.ToDecimal(reader["Total"]),
                            TotalenPesos = Convert.ToDecimal(reader["TotalenPesos"]),
                        });
                    }
                }
            }
            return resumenes;
        }

        public IEnumerable<Proveedor> ObtenerProveedores()
        {
            List<Proveedor> proveedores = new List<Proveedor>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT * FROM proveedores ORDER BY Empresa", connection);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        proveedores.Add(new Proveedor
                        {
                            IDProveedor = Convert.ToInt32(reader["IDProveedor"]),
                            Empresa = reader["Empresa"].ToString(),
                        });
                    }
                }
            }
            return proveedores;
        }



        public async Task<encfacturaprov> ObtenerFacturaProveedorAsync(int idFactura)
        {
            encfacturaprov facturaProveedor = null;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT * FROM encfacturaprov WHERE ID = @ID";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", idFactura);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            facturaProveedor = new encfacturaprov
                            {
                                ID = idFactura,
                                IDProveedor = (int)reader["IDProveedor"]
                            };
                        }
                    }
                }
            }
            return facturaProveedor;
        }



        public async Task InsertarContratoVsFacturaAsync(int idFactura, int idContrato, int idProveedor)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string insertQuery = "INSERT INTO contratovsfactura (IDFactura, IDContrato, IDProveedor) VALUES (@IDFactura, @IDContrato, @IDProveedor)";
                using (MySqlCommand command = new MySqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@IDFactura", idFactura);
                    command.Parameters.AddWithValue("@IDContrato", idContrato);
                    command.Parameters.AddWithValue("@IDProveedor", idProveedor);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

     
        public async Task InsertarFacturaLicitacionAsync(int idFactura, int idLicitacion, int idProveedor)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string insertQuery = "INSERT INTO facturalicitacion (IDFactura, IDLicitacion, IDProveedor) VALUES (@IDFactura, @IDLicitacion, @IDProveedor)";
                using (MySqlCommand command = new MySqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@IDFactura", idFactura);
                    command.Parameters.AddWithValue("@IDLicitacion", idLicitacion);
                    command.Parameters.AddWithValue("@IDProveedor", idProveedor);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }


        
    }

}
