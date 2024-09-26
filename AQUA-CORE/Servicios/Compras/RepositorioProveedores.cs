using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios.Compras
{
    public interface IRepositorioProveedores
    {
        Task CrearAsync(Proveedor proveedor);
        Task<IEnumerable<Proveedor>> ObtenerListado();

        Task<IEnumerable<vproveedor>> ObtenerListadov();
        Task<IEnumerable<SelectListItem>> GetComboProveedores();
        Task<IEnumerable<SelectListItem>> GetComboProveedores(int IDProveedor);
        Task ModificarAsync(Proveedor proveedor);
        Task<Proveedor> ObtenerDetalleAsync(int idProveedor);
        Task EliminarAsync(int idProveedor);

        Task<bool> Suspender(int IDProveedor);

        Task<bool> Activar(int IDProveedor);

    }

    public class RepositorioProveedores : IRepositorioProveedores
    {
        private readonly string connectionString;

        public RepositorioProveedores(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Proveedor>> ObtenerListado()
        {
            List<Proveedor> listado = new List<Proveedor>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM proveedores order by Empresa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Proveedor proveedor = new Proveedor
                                {
                                    IDProveedor = (int)reader["IDProveedor"],
                                    IDRegimenFiscal = (int)reader["IDRegimenFiscal"],
                                    Empresa = reader["Empresa"] as string,
                                    Calle = reader["Calle"] as string,
                                    NoExt = reader["NoExt"] as string,
                                    NoInt = reader["NoInt"] as string,
                                    Colonia = reader["Colonia"] as string,
                                    Municipio = reader["Municipio"] as string,
                                    CP = reader["CP"] as string,
                                    IDEstado = (int)reader["IDEstado"],
                                    IDPais = (int)reader["IDPais"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    Status = reader["Status"] as string,
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    Producto = reader["Producto"] as string,
                                    Confianza = (string)reader["Confianza"],
                                    Servicio = (decimal)reader["Servicio"],
                                    Tentrego = (decimal)reader["Tentrego"],
                                    Calidad = (decimal)reader["Calidad"],
                                    Telefonouno = (string)reader["Telefonouno"],
                                    Telefonodos = (string)reader["Telefonodos"],
                                    RFC = reader["RFC"] as string,
                                    IDTipoIVA = (int)reader["IDTipoIVA"],
                                    cuentaContable = reader["cuentaContable"] as string
                                };

                                listado.Add(proveedor);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado: {ex.Message}");
            }

            return listado;
        }

        public async Task CrearAsync(Proveedor proveedor)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = @"
                    INSERT INTO proveedores 
                    (IDRegimenFiscal, Empresa, Calle, NoExt, NoInt, Colonia, Municipio, CP, IDEstado, IDPais, IDMoneda, IDFormaPago, IDMetodoPago,IDUsoCFDI, Status, IDCondicionesPago, Producto, Confianza, Servicio, Tentrego, Calidad, Telefonouno, Telefonodos, RFC, IDTipoIVA, cuentaContable)
                    VALUES 
                    (@IDRegimenFiscal, @Empresa, @Calle, @NoExt, @NoInt, @Colonia, @Municipio, @CP, @IDEstado, @IDPais, @IDMoneda, @IDFormaPago, @IDMetodoPago,@IDUsoCFDI, @Status, @IDCondicionesPago, @Producto, @Confianza, @Servicio, @Tentrego, @Calidad, @Telefonouno, @Telefonodos, @RFC, @IDTipoIVA, @cuentaContable)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@IDRegimenFiscal", proveedor.IDRegimenFiscal);
                        insertCommand.Parameters.AddWithValue("@Empresa", proveedor.Empresa);
                        insertCommand.Parameters.AddWithValue("@Calle", proveedor.Calle);
                        insertCommand.Parameters.AddWithValue("@NoExt", proveedor.NoExt);
                        insertCommand.Parameters.AddWithValue("@NoInt", proveedor.NoInt);
                        insertCommand.Parameters.AddWithValue("@Colonia", proveedor.Colonia);
                        insertCommand.Parameters.AddWithValue("@Municipio", proveedor.Municipio);
                        insertCommand.Parameters.AddWithValue("@CP", proveedor.CP);
                        insertCommand.Parameters.AddWithValue("@IDEstado", proveedor.IDEstado);
                        insertCommand.Parameters.AddWithValue("@IDPais", proveedor.IDPais);
                        insertCommand.Parameters.AddWithValue("@IDMoneda", proveedor.IDMoneda);
                        insertCommand.Parameters.AddWithValue("@IDFormaPago", proveedor.IDFormaPago);
                        insertCommand.Parameters.AddWithValue("@IDMetodoPago", proveedor.IDMetodoPago);
                        insertCommand.Parameters.AddWithValue("@IDUsoCFDI", proveedor.IDUsoCFDI);
                        insertCommand.Parameters.AddWithValue("@Status", proveedor.Status);
                        insertCommand.Parameters.AddWithValue("@IDCondicionesPago", proveedor.IDCondicionesPago);
                        insertCommand.Parameters.AddWithValue("@Producto", proveedor.Producto);
                        insertCommand.Parameters.AddWithValue("@Confianza", proveedor.Confianza);
                        insertCommand.Parameters.AddWithValue("@Servicio", proveedor.Servicio);
                        insertCommand.Parameters.AddWithValue("@Tentrego", proveedor.Tentrego);
                        insertCommand.Parameters.AddWithValue("@Calidad", proveedor.Calidad);
                        insertCommand.Parameters.AddWithValue("@Telefonouno", proveedor.Telefonouno);
                        insertCommand.Parameters.AddWithValue("@Telefonodos", proveedor.Telefonodos);
                        insertCommand.Parameters.AddWithValue("@RFC", proveedor.RFC);
                        insertCommand.Parameters.AddWithValue("@IDTipoIVA", proveedor.IDTipoIVA);
                        insertCommand.Parameters.AddWithValue("@cuentaContable", proveedor.cuentaContable);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear proveedor: {ex.Message}");
            }
        }

        public async Task ModificarAsync(Proveedor proveedor)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"
                    UPDATE proveedores 
                    SET IDRegimenFiscal = @IDRegimenFiscal, Empresa = @Empresa, Calle = @Calle, NoExt = @NoExt, NoInt = @NoInt, Colonia = @Colonia, Municipio = @Municipio, CP = @CP, IDEstado = @IDEstado, IDPais = @IDPais, IDMoneda = @IDMoneda, IDFormaPago = @IDFormaPago, IDMetodoPago = @IDMetodoPago, IDUsoCFDI = @IDUsoCFDI, Status = @Status, IDCondicionesPago = @IDCondicionesPago, Producto = @Producto, Confianza = @Confianza, Servicio = @Servicio, Tentrego = @Tentrego, Calidad = @Calidad, Telefonouno = @Telefonouno, Telefonodos = @Telefonodos, RFC = @RFC, IDTipoIVA = @IDTipoIVA, cuentaContable = @cuentaContable
                    WHERE IDProveedor = @IDProveedor";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDProveedor", proveedor.IDProveedor);
                        updateCommand.Parameters.AddWithValue("@IDRegimenFiscal", proveedor.IDRegimenFiscal);
                        updateCommand.Parameters.AddWithValue("@Empresa", proveedor.Empresa);
                        updateCommand.Parameters.AddWithValue("@Calle", proveedor.Calle);
                        updateCommand.Parameters.AddWithValue("@NoExt", proveedor.NoExt);
                        updateCommand.Parameters.AddWithValue("@NoInt", proveedor.NoInt);
                        updateCommand.Parameters.AddWithValue("@Colonia", proveedor.Colonia);
                        updateCommand.Parameters.AddWithValue("@Municipio", proveedor.Municipio);
                        updateCommand.Parameters.AddWithValue("@CP", proveedor.CP);
                        updateCommand.Parameters.AddWithValue("@IDEstado", proveedor.IDEstado);
                        updateCommand.Parameters.AddWithValue("@IDPais", proveedor.IDPais);
                        updateCommand.Parameters.AddWithValue("@IDMoneda", proveedor.IDMoneda);
                        updateCommand.Parameters.AddWithValue("@IDFormaPago", proveedor.IDFormaPago);
                        updateCommand.Parameters.AddWithValue("@IDMetodoPago", proveedor.IDMetodoPago);
                        updateCommand.Parameters.AddWithValue("@IDUsoCFDI", proveedor.IDUsoCFDI);
                        updateCommand.Parameters.AddWithValue("@Status", proveedor.Status);
                        updateCommand.Parameters.AddWithValue("@IDCondicionesPago", proveedor.IDCondicionesPago);
                        updateCommand.Parameters.AddWithValue("@Producto", proveedor.Producto);
                        updateCommand.Parameters.AddWithValue("@Confianza", proveedor.Confianza);
                        updateCommand.Parameters.AddWithValue("@Servicio", proveedor.Servicio);
                        updateCommand.Parameters.AddWithValue("@Tentrego", proveedor.Tentrego);
                        updateCommand.Parameters.AddWithValue("@Calidad", proveedor.Calidad);
                        updateCommand.Parameters.AddWithValue("@Telefonouno", proveedor.Telefonouno);
                        updateCommand.Parameters.AddWithValue("@Telefonodos", proveedor.Telefonodos);
                        updateCommand.Parameters.AddWithValue("@RFC", proveedor.RFC);
                        updateCommand.Parameters.AddWithValue("@IDTipoIVA", proveedor.IDTipoIVA);
                        updateCommand.Parameters.AddWithValue("@cuentaContable", proveedor.cuentaContable);


                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar proveedor: {ex.Message}");
            }
        }

        public async Task<Proveedor> ObtenerDetalleAsync(int idProveedor)
        {
            Proveedor proveedor = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM proveedores WHERE IDProveedor = @IDProveedor";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDProveedor", idProveedor);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                proveedor = new Proveedor
                                {

                                    IDProveedor = (int)reader["IDProveedor"],
                                    IDRegimenFiscal = (int)reader["IDRegimenFiscal"],
                                    Empresa = reader["Empresa"] as string,
                                    Calle = reader["Calle"] as string,
                                    NoExt = reader["NoExt"] as string,
                                    NoInt = reader["NoInt"] as string,
                                    Colonia = reader["Colonia"] as string,
                                    Municipio = reader["Municipio"] as string,
                                    CP = reader["CP"] as string,
                                    IDEstado = (int)reader["IDEstado"],
                                    IDPais = (int)reader["IDPais"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    Status = reader["Status"] as string,
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    Producto = reader["Producto"] as string,
                                    Confianza = (string)reader["Confianza"],
                                    Servicio = (decimal)reader["Servicio"],
                                    Tentrego = (decimal)reader["Tentrego"],
                                    Calidad = (decimal)reader["Calidad"],
                                    Telefonouno = (string)reader["Telefonouno"],
                                    Telefonodos = (string)reader["Telefonodos"],
                                    RFC = reader["RFC"] as string,
                                    IDTipoIVA = (int)reader["IDTipoIVA"],
                                    cuentaContable = reader["cuentaContable"] as string
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle del proveedor: {ex.Message}");
            }

            return proveedor;
        }

        public async Task EliminarAsync(int idProveedor)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM proveedores WHERE IDProveedor = @IDProveedor";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@IDProveedor", idProveedor);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar proveedor: {ex.Message}");
            }
        }



        async Task<IEnumerable<vproveedor>> IRepositorioProveedores.ObtenerListadov()
        {
            List<vproveedor> listado = new List<vproveedor>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vproveedores order by Empresa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vproveedor proveedor = new vproveedor
                                {
                                    IDProveedor = (int)reader["IDProveedor"],
                                    IDRegimenFiscal = (int)reader["IDRegimenFiscal"],
                                    UsoCFDI= (string)reader["UsoCFDI"],
                                    RegimenFiscal = (string)reader["RegimenFiscal"],
                                    Empresa = (string)reader["Empresa"],
                                    Calle = (string)reader["Calle"],
                                    NoExt = (string)reader["NoExt"],
                                    NoInt = reader["NoInt"] as string,
                                    Colonia = (string)reader["Colonia"],
                                    Municipio = (string)reader["Municipio"],
                                    CP = (string)reader["CP"],
                                    IDEstado = (int)reader["IDEstado"],
                                    Estado=(string)reader["Estado"],
                                    IDPais = (int)reader["IDPais"],
                                    Pais = (string)reader["Pais"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    Moneda = (string)reader["Moneda"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    ClaveFormaPago = (string)reader["ClaveFormaPago"],
                                    FormaPago = (string)reader["FormaPago"],
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    //IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    Status = reader["Status"] as string,
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    ClaveCondicionesPago = (string)reader["ClaveCondicionesPago"],
                                    Condiciones = (string)reader["Condiciones"],
                                    Producto = (string)reader["Producto"],
                                    Confianza = (string)reader["Confianza"],
                                    Servicio = (decimal)reader["Servicio"],
                                    Tentrego = (decimal)reader["Tentrego"],
                                    Calidad = (decimal)reader["Calidad"],
                                    Telefonouno = (string)reader["Telefonouno"],
                                    Telefonodos = (string)reader["Telefonodos"],
                                    RFC = (string)reader["RFC"],
                                    IDTipoIVA = (int)reader["IDTipoIVA"],
                                    CuentaContable = (string)reader["CuentaContable"]
                                };

                                listado.Add(proveedor);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<SelectListItem>> GetComboProveedores()

        {
            IEnumerable<SelectListItem> listaresultado = new List<SelectListItem>();

            var listaproveedor = await ObtenerListado();

            foreach (Proveedor elemento in listaproveedor)
            {
                SelectListItem elemenr = new SelectListItem();
                elemenr.Value = elemento.IDProveedor.ToString();
                elemenr.Text = elemento.Empresa;
                listaresultado.Append(elemenr);
            }
            SelectListItem elemenr1 = new SelectListItem();
            elemenr1.Value = "0";
            elemenr1.Text = " Selecciona una empresa ";
            listaresultado.Append(elemenr1);

            return listaresultado;
        }
        public async Task<IEnumerable<SelectListItem>> GetComboProveedores(int IDProveedor)

        {
            List<SelectListItem> listaresultado = new List<SelectListItem>();

            var listaproveedor = await ObtenerListado();

            foreach (Proveedor elemento in listaproveedor)
            {
                SelectListItem elementoSelect = new SelectListItem
                {
                    Value = elemento.IDProveedor.ToString(),
                    Text = elemento.Empresa,
                    Selected = elemento.IDProveedor == IDProveedor // Se puede inicializar directamente
                };

                listaresultado.Add(elementoSelect); // Agrega el elemento a la lista
            }

            return listaresultado;
        }

        public async Task<bool> Suspender(int IDProveedor)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE proveedores SET Status = 'Suspendido' WHERE IDProveedor = @IDProveedor";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDProveedor", IDProveedor);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }
                   
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }

        public async Task<bool> Activar(int IDProveedor)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE proveedores SET Status = 'Activo' WHERE IDProveedor = @IDProveedor";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDProveedor", IDProveedor);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }
    }
}
