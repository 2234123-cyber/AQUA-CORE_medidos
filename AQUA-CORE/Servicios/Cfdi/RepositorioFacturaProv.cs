using AQUA_CORE.Models;
using AQUA_CORE.Models.Cfdi;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Document = iText.Layout.Document;

namespace AQUA_CORE.Servicios.Cfdi
{

    public interface IRepositorioFacturaProv
    {
        Task CrearAsync(encfacturaprov factura);
        Task<IEnumerable<encfacturaprov>> ObtenerFacturasAsync(string ticket, string estado, int idProveedor);
        Task<IEnumerable<VEncFacturaProvSaldo>> ObtenerFacturaAsync(string Numero, string ProveedorFac, int idProveedor, string FacPag, string Estado,
            string searchString, string ticket, string sortOrder);
        Task<IEnumerable<encfacturaprov>> ObtenerFacturasConFiltrosAsync(string numero, int idProveedor, string proveedorFac);
        Task<IEnumerable<resumenfac>> ObtenerResumenFacturasAsync(string Filtro);
        Task ModificarAsync(encfacturaprov factura);
        Task<encfacturaprov> ObtenerDetalleAsync(int idFactura);
        Task EliminarAsync(int idFactura);
        //Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<encfacturaprov> facturas, string nombreEmpresa);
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

        // Obtener listado de facturas con filtros
        public async Task<IEnumerable<encfacturaprov>> ObtenerFacturasAsync(string ticket, string estado, int idProveedor)
        {
            List<encfacturaprov> listado = new List<encfacturaprov>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Armamos la consulta SQL
                    string query = "SELECT * FROM VEncFacturaProvSaldo WHERE 1=1";

                    // Aplicar filtros si están presentes
                    if (!string.IsNullOrEmpty(ticket))
                    {
                        query += " AND ID = @Ticket";
                    }
                    if (!string.IsNullOrEmpty(estado))
                    {
                        query += " AND Estado = @Estado";
                    }
                    if (idProveedor > 0)
                    {
                        query += " AND IDProveedor = @IDProveedor";
                    }

                    using (var selectCommand = new MySqlCommand(query, connection))
                    {
                        // Asignar parámetros a la consulta
                        if (!string.IsNullOrEmpty(ticket))
                        {
                            selectCommand.Parameters.AddWithValue("@Ticket", ticket);
                        }
                        if (!string.IsNullOrEmpty(estado))
                        {
                            selectCommand.Parameters.AddWithValue("@Estado", estado);
                        }
                        if (idProveedor > 0)
                        {
                            selectCommand.Parameters.AddWithValue("@IDProveedor", idProveedor);
                        }

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var factura = new encfacturaprov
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

                                listado.Add(factura);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al obtener facturas: {ex.Message}");
            }

            return listado;
        }


        public async Task<IEnumerable<VEncFacturaProvSaldo>> ObtenerFacturaAsync(string Numero, string ProveedorFac, int idProveedor, string FacPag, string Estado,
            string searchString, string ticket, string sortOrder)
        {
            string consultaSql = "SELECT * FROM VEncFacturaProvSaldo ";
            string filtro = "";
            string orden = " ORDER BY fecha DESC, Nombre_Proveedor ";

            // Filtros
            if (!string.IsNullOrEmpty(ticket))
            {
                filtro += string.IsNullOrEmpty(filtro) ? " WHERE ID=" + ticket : " AND ID=" + ticket;
            }

            if (!string.IsNullOrEmpty(Numero))
            {
                filtro += string.IsNullOrEmpty(filtro) ? " WHERE Numero='" + Numero + "'" : " AND Numero='" + Numero + "'";
            }

            if (idProveedor != 0)
            {
                filtro += string.IsNullOrEmpty(filtro) ? " WHERE idProveedor='" + idProveedor + "'" : " AND idProveedor='" + idProveedor + "'";
            }

            if (!string.IsNullOrEmpty(ProveedorFac))
            {
                filtro += string.IsNullOrEmpty(filtro) ? " WHERE Nombre_Proveedor LIKE '" + ProveedorFac + "%'" : " AND Nombre_Proveedor LIKE '" + ProveedorFac + "%'";
            }

            if (FacPag != "Todas")
            {
                if (FacPag == "SI")
                {
                    filtro += string.IsNullOrEmpty(filtro) ? " WHERE pagada='1'" : " AND pagada='1'";
                }
                else if (FacPag == "NO")
                {
                    filtro += string.IsNullOrEmpty(filtro) ? " WHERE pagada='0'" : " AND pagada='0'";
                }
            }

            if (Estado != "Todos")
            {
                if (Estado == "C")
                {
                    filtro += string.IsNullOrEmpty(filtro) ? " WHERE Estado='C'" : " AND Estado='C'";
                }
                else if (Estado == "A")
                {
                    filtro += string.IsNullOrEmpty(filtro) ? " WHERE Estado='A'" : " AND Estado='A'";
                }
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                filtro += string.IsNullOrEmpty(filtro) ? $" WHERE Fecha BETWEEN '{searchString}' AND '{searchString} 23:59:59.999'"
                                                       : $" AND Fecha BETWEEN '{searchString}' AND '{searchString} 23:59:59.999'";
            }

            // Ordenación
            switch (sortOrder)
            {
                case "ID":
                    orden = " ORDER BY ID DESC";
                    break;
                case "Numero":
                    orden = " ORDER BY numero DESC";
                    break;
                case "Fecha":
                    orden = " ORDER BY fecha DESC";
                    break;
                case "Nombre_Proveedor":
                    orden = " ORDER BY Nombre_Proveedor";
                    break;
            }

            string cadenaSql = consultaSql + filtro + orden;

            //  ejecuta la consulta SQL
            var listaFacturas = new List<VEncFacturaProvSaldo>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (var command = new MySqlCommand(cadenaSql, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            // Mapear el resultado al modelo VEncFacturaProvSaldo
                            var factura = new VEncFacturaProvSaldo
                            {
                                // Asignar valores de las columnas del reader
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
                            listaFacturas.Add(factura);
                        }
                    }
                }
            }

            return listaFacturas;
        }



        public async Task<IEnumerable<resumenfac>> ObtenerResumenFacturasAsync(string Filtro)
        {
            string consultaSqlResumen = "SELECT Moneda as MonedaOrigen, SUM(Subtotal) as Subtotal, SUM(IVA) as IVA, SUM(Total) as Total, SUM(Total * TC) as TotalenPesos " +
                                        "FROM VEncFacturaProvSaldo " + Filtro + " GROUP BY Moneda ORDER BY Moneda";

            var resumenLista = new List<resumenfac>();
            encfacturaprov factura = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (var command = new MySqlCommand(consultaSqlResumen, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var resumen = new resumenfac
                            {
                                MonedaOrigen = reader.GetString("MonedaOrigen"),
                                Subtotal = reader.GetDecimal("Subtotal"),
                                IVA = reader.GetDecimal("IVA"),
                                Total = reader.GetDecimal("Total"),
                                TotalenPesos = reader.GetDecimal("TotalenPesos")
                            };
                            resumenLista.Add(resumen);
                        }
                    }
                }
            }

            return resumenLista;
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





        public async Task<IEnumerable<encfacturaprov>> ObtenerFacturasConFiltrosAsync(string numero, int idProveedor, string proveedorFac)
        {
            List<encfacturaprov> listado = new List<encfacturaprov>();
            List<MySqlParameter> parametros = new List<MySqlParameter>();
            string filtro = string.Empty;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Construir la consulta
                    string query = "SELECT * FROM EncfacturaProv ";

                    // Filtros dinámicos
                    if (!string.IsNullOrEmpty(numero))
                    {
                        filtro = "WHERE Numero = @Numero";
                        parametros.Add(new MySqlParameter("@Numero", numero));
                    }

                    if (idProveedor != 0)
                    {
                        if (string.IsNullOrEmpty(filtro))
                            filtro = "WHERE idProveedor = @idProveedor";
                        else
                            filtro += " AND idProveedor = @idProveedor";

                        parametros.Add(new MySqlParameter("@idProveedor", idProveedor));
                    }

                    if (!string.IsNullOrEmpty(proveedorFac))
                    {
                        if (string.IsNullOrEmpty(filtro))
                            filtro = "WHERE Nombre_Proveedor LIKE @ProveedorFac";
                        else
                            filtro += " AND Nombre_Proveedor LIKE @ProveedorFac";

                        parametros.Add(new MySqlParameter("@ProveedorFac", proveedorFac + "%"));
                    }

                    query += filtro;

                    // Ejecutar la consulta
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddRange(parametros.ToArray());

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var factura = new encfacturaprov
                                {
                                    ID = (int)reader["ID"],
                                    IDProveedor = (int)reader["IDProveedor"],
                                    Numero = reader["Numero"].ToString(),
                                    Nombre_Proveedor = reader["Nombre_Proveedor"].ToString(),
                                    Subtotal = (decimal)reader["Subtotal"],
                                    IVA = (decimal)reader["IVA"],
                                    Total = (decimal)reader["Total"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    Estado = reader["Estado"].ToString(),
                                    
                                };

                                listado.Add(factura);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener las facturas: {ex.Message}");
            }

            return listado;
        }



    }

}
