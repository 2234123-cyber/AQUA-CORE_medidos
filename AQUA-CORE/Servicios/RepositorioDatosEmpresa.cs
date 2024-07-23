using AQUA_CORE.Models;
using MySqlConnector;

namespace AQUA_CORE.Servicios
{

    public interface IRespositorioDatosEmpresa
    {
        Task<IEnumerable<Empresa>> ObtenerDatos();
        Task<Empresa> ObtenerDatosSingletonAsync();
    }
    public class RepositorioDatosEmpresa : IRespositorioDatosEmpresa
    {

        private readonly string connectionString;

        public Empresa Empresa { get; private set; }

        public RepositorioDatosEmpresa(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Empresa>> ObtenerDatos()
        {
            List<Empresa> listado = new List<Empresa>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM EMPRESA"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Empresa objEmpresa = new Empresa

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    Cod_Empresa = reader.GetInt32(reader.GetOrdinal("Cod_Empresa")),
                                    Nombre_Empresa = reader.GetString(reader.GetOrdinal("Nombre_Empresa")),
                                    Nom_Admin_Empresa = reader.GetString(reader.GetOrdinal("Nom_Admin_Empresa")),
                                    Domicilio_Empresa = reader.GetString(reader.GetOrdinal("Domicilio_Empresa")),
                                    Colonia_Empresa = reader.GetString(reader.GetOrdinal("Colonia_Empresa")),
                                    Poblacion_Empresa = reader.GetString(reader.GetOrdinal("Poblacion_Empresa")),
                                    Provincia_Empresa = reader.GetString(reader.GetOrdinal("Provincia_Empresa")),
                                    Cod_Postal_Empresa = reader.GetString(reader.GetOrdinal("Cod_Postal_Empresa")),
                                    Email_Empresa = reader.GetString(reader.GetOrdinal("Email_Empresa")),
                                    RFC_Empresa = reader.GetString(reader.GetOrdinal("RFC_Empresa")),
                                    Siglas_Empresa = reader.GetString(reader.GetOrdinal("Siglas_Empresa")),
                                    Logo_Empresa = reader.IsDBNull(reader.GetOrdinal("Logo_Empresa")) ? null : (byte[])reader["Logo_Empresa"],
                                    Folio_OrdTrabajo = reader.IsDBNull(reader.GetOrdinal("Folio_OrdTrabajo")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("Folio_OrdTrabajo"))

                                };

                                listado.Add(objEmpresa);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al obtener los datos: {ex.Message}");
            }

            return listado;
        }


        public async Task<Empresa> ObtenerDatosSingletonAsync()
        {
            Empresa datosEmpresa = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM EMPRESA"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                datosEmpresa = new Empresa

                                {
                                    Cod_Empresa = reader.GetInt32(reader.GetOrdinal("Cod_Empresa")),
                                    Nombre_Empresa = reader.GetString(reader.GetOrdinal("Nombre_Empresa")),
                                    Nom_Admin_Empresa = reader.GetString(reader.GetOrdinal("Nom_Admin_Empresa")),
                                    Domicilio_Empresa = reader.GetString(reader.GetOrdinal("Domicilio_Empresa")),
                                    Colonia_Empresa = reader.GetString(reader.GetOrdinal("Colonia_Empresa")),
                                    Poblacion_Empresa = reader.GetString(reader.GetOrdinal("Poblacion_Empresa")),
                                    Provincia_Empresa = reader.GetString(reader.GetOrdinal("Provincia_Empresa")),
                                    Cod_Postal_Empresa = reader.GetString(reader.GetOrdinal("Cod_Postal_Empresa")),
                                    Email_Empresa = reader.GetString(reader.GetOrdinal("Email_Empresa")),
                                    RFC_Empresa = reader.GetString(reader.GetOrdinal("RFC_Empresa")),
                                    Siglas_Empresa = reader.GetString(reader.GetOrdinal("Siglas_Empresa")),
                                    Logo_Empresa = reader.IsDBNull(reader.GetOrdinal("Logo_Empresa")) ? null : (byte[])reader["Logo_Empresa"],
                                    Folio_OrdTrabajo = reader.IsDBNull(reader.GetOrdinal("Folio_OrdTrabajo")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("Folio_OrdTrabajo"))
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al obtener los datos: {ex.Message}");
            }

            return datosEmpresa;
        }


    }
}
