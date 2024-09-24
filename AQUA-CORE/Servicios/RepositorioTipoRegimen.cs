//REPOSITORIO COMUNIDAD
using AQUA_CORE.Models;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioTipoRegimen
    {
        Task CrearAsync(CTiporegiman objTipoRegimen);
        Task<IEnumerable<CTiporegiman>> ObtenerListado();

        Task<IEnumerable<SelectListItem>> getcombo(int id);

        Task ModificarAsync(CTiporegiman objTipoRegimen);
        Task<CTiporegiman> ObtenerDetalleAsync(int idTipoRegimen);
        Task EliminarAsync(int idTipoRegimen);

        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();

    }

    public class RepositorioTipoRegimen : IRepositorioTipoRegimen
    {
        private readonly string connectionString;

        public RepositorioTipoRegimen(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CTiporegiman>> ObtenerListado()
        {
            List<CTiporegiman> listado = new List<CTiporegiman>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  c_tiporegimen"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CTiporegiman objTipoRegimen = new CTiporegiman

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDTipoRegimen = (int)reader["IDTipoRegimen"],
                                    ClaveTipoComprobante = (int)reader["ClaveTipoComprobante"],
                                    Descripcion = (string)reader["Descripcion"],

                                };

                                listado.Add(objTipoRegimen);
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

        public async Task<IEnumerable<SelectListItem>> getcombo(int id)
        {
            List<SelectListItem> listado = new List<SelectListItem>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  c_tiporegimen order by Descripcion"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem();
                                bool sel = false;

                                if (reader["IDTipoRegimen"].ToString() == id.ToString())
                                {
                                    sel = true;
                                }

                                // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                option.Value = (string)reader["IDTipoRegimen"];
                                option.Text = (string)reader["Descripcion"];
                                option.Selected = sel;



                                listado.Add(option);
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

        public async Task CrearAsync(CTiporegiman objTipoRegimen)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO  c_tiporegimen (ClaveTipoComprobante, Descripcion) VALUES (@Value2, @Value3)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    insertCommand.Parameters.AddWithValue("@Value2", objTipoRegimen.ClaveTipoComprobante);
                    insertCommand.Parameters.AddWithValue("@Value3", objTipoRegimen.Descripcion);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task ModificarAsync(CTiporegiman objTipoRegimen)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE  c_tiporegimen SET ClaveTipoComprobante = @Value2, Descripcion = @Value3 WHERE IDTipoRegimen = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objTipoRegimen.IDTipoRegimen);
                        updateCommand.Parameters.AddWithValue("@Value2", objTipoRegimen.ClaveTipoComprobante);
                        updateCommand.Parameters.AddWithValue("@Value3", objTipoRegimen.Descripcion);



                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<CTiporegiman> ObtenerDetalleAsync(int idTipoRegimen)
        {
            CTiporegiman tiporegimenDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  c_tiporegimen WHERE IDTipoRegimen = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", idTipoRegimen);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                tiporegimenDetalle = new CTiporegiman

                                {

                                    IDTipoRegimen = (int)reader["IDTipoRegimen"],
                                    ClaveTipoComprobante = (int)reader["ClaveTipoComprobante"],
                                    Descripcion = (string)reader["Descripcion"]


                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de ruta: {ex.Message}");
            }

            return tiporegimenDetalle;
        }


        public async Task EliminarAsync(int idTipoRegimen)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM  c_tiporegimen WHERE IDTipoRegimen = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", idTipoRegimen);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{idTipoRegimen}' no existe.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error al eliminar el sector: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado al eliminar el sector: {ex.Message}");
            }
        }






        public async Task<byte[]> ObtenerLogotipoEmpresaAsync()
        {
            byte[] logotipo = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT Logo_Empresa FROM empresa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                logotipo = (byte[])reader["Logo_Empresa"];
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el logotipo de la empresa: {ex.Message}");
            }

            return logotipo;
        }


        // Agregar una nueva función en el servicio para obtener el nombre de la empresa
        public async Task<string> ObtenerNombreEmpresaAsync()
        {
            string nombreEmpresa = null;

            try
            {
                Console.WriteLine("Intentando obtener el nombre de la empresa...");

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    Console.WriteLine("Conexión abierta.");

                    string selectQuery = "SELECT Nombre_Empresa FROM empresa ";
                    Console.WriteLine("Query SQL: " + selectQuery);

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                nombreEmpresa = reader.GetString("Nombre_Empresa");
                                Console.WriteLine("Nombre de empresa obtenido: " + nombreEmpresa);
                            }
                            else
                            {
                                Console.WriteLine("No se encontraron filas en el resultado.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el nombre de la empresa: {ex.Message}");
            }

            return nombreEmpresa;
        }

        public async Task<IEnumerable<SelectListItem>> GetComboRegimen()

        {
            IEnumerable<SelectListItem> listaresultado = new List<SelectListItem>();

            var listaregimen = await ObtenerListado();

            foreach (CTiporegiman elemento in listaregimen)
            {
                SelectListItem elemenr = new SelectListItem();
                elemenr.Value = elemento.IDTipoRegimen.ToString();
                elemenr.Text = elemento.ClaveTipoComprobante + " | " + elemento.Descripcion;
               listaresultado.Append(elemenr);
            }
            SelectListItem elemenr1 = new SelectListItem();
            elemenr1.Value = "0";
            elemenr1.Text = " Selecciona el tipo de Reginmen fiscal ";
            listaresultado.Append(elemenr1);

            return listaresultado;
        }
    }

}
