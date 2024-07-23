using AQUA_CORE.Models;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioDepartamentos
    {
        Task CrearAsync(CDepartamentos objDepartamentos);
        Task<IEnumerable<CDepartamentos>> ObtenerListado();
        Task<IEnumerable<vista_departamentos>> ObtenerListadoV();


        Task ModificarAsync(CDepartamentos objDepartamentos);
        Task<CDepartamentos> ObtenerDetalleAsync(int idDepartamentos);
        Task EliminarAsync(int idDepartamentos);

        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();

    }

    public class RepositorioDepartamentos : IRepositorioDepartamentos
    {
        private readonly string connectionString;

        public RepositorioDepartamentos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CDepartamentos>> ObtenerListado()
        {
            List<CDepartamentos> listado = new List<CDepartamentos>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_departamentos"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CDepartamentos objDepartamentos = new CDepartamentos

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    idDepartamento = (int)reader["idDepartamento"],
                                    NombreDepartamento = (string)reader["NombreDepartamento"],
                                    Responsable = (string)reader["Responsable"],
                                    Clave_Departamento = (string)reader["Clave_Departamento"],
                                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                                    Rol_ID = (int)reader["Rol_ID"]

                                };

                                listado.Add(objDepartamentos);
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


        public async Task<IEnumerable<vista_departamentos>> ObtenerListadoV()
        {
            List<vista_departamentos> listado = new List<vista_departamentos>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT *  FROM vista_departamentos"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vista_departamentos objComunidades = new vista_departamentos

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)
                                    idDepartamento = (int)reader["id_Departamento"],
                                    Nombre_Departamento = (string)reader["Nombre_Departamento"],
                                    Responsable = (string)reader["Responsable"],
                                    Clave_Departamento = (string)reader["Clave_Departamento"],
                                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                                    Nombre_Rol = (string)reader["Nombre_Rol"]

                                };

                                listado.Add(objComunidades);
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


        public async Task CrearAsync(CDepartamentos objDepartamentos)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO c_departamentos (idDepartamento, NombreDepartamento, Responsable, Clave_Departamento, Activo, Rol_ID) VALUES (@Value1, @Value2, @Value3, @Value4, @Value5, @Value6)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    insertCommand.Parameters.AddWithValue("@Value1", objDepartamentos.idDepartamento);
                    insertCommand.Parameters.AddWithValue("@Value2", objDepartamentos.NombreDepartamento);
                    insertCommand.Parameters.AddWithValue("@Value3", objDepartamentos.Responsable);
                    insertCommand.Parameters.AddWithValue("@Value4", objDepartamentos.Clave_Departamento);
                    insertCommand.Parameters.AddWithValue("@Value5", objDepartamentos.Activo);
                    insertCommand.Parameters.AddWithValue("@Value6", objDepartamentos.Rol_ID);
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }

        public async Task ModificarAsync(CDepartamentos objDepartamentos)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE  c_departamentos SET NombreDepartamento = @Value2, Responsable = @Value3, Clave_Departamento = @Value4, Activo = @Value5, Rol_ID = @Value6 WHERE idDepartamento = @Value1,";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objDepartamentos.idDepartamento);
                        updateCommand.Parameters.AddWithValue("@Value2", objDepartamentos.NombreDepartamento);
                        updateCommand.Parameters.AddWithValue("@Value3", objDepartamentos.Responsable);
                        updateCommand.Parameters.AddWithValue("@Value4", objDepartamentos.Clave_Departamento);
                        updateCommand.Parameters.AddWithValue("@Value5", objDepartamentos.Activo);
                        updateCommand.Parameters.AddWithValue("@Value6", objDepartamentos.Rol_ID);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<CDepartamentos> ObtenerDetalleAsync(int idDepartamentos)
        {
            CDepartamentos departamentoDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  c_departamentos WHERE idDepartamento = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", idDepartamentos);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                departamentoDetalle = new CDepartamentos

                                {

                                    idDepartamento = (int)reader["idDepartamento"],
                                    NombreDepartamento = (string)reader["NombreDepartamento"],
                                    Responsable = (string)reader["Responsable"],
                                    Clave_Departamento = (string)reader["Clave_Departamento"],
                                    Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                                    Rol_ID = (int)reader["Rol_ID"]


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

            return departamentoDetalle;
        }

        public async Task EliminarAsync(int idDepartamentos)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM  c_departamentos WHERE idDepartamento = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", idDepartamentos);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{idDepartamentos}' no existe.");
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





    }

}



