using AQUA_CORE.Models;
using MySqlConnector;

namespace AQUA_CORE.Servicios
{
    public interface IRespositorioDatosEmpresa
    {
        Task<Empresa> ObtenerDatosAsync();
        Task<Empresa> ObtenerDatosSingletonAsync(int id);
        Task EditarEmpresaAsync(Empresa empresa,bool actualizarlogo);
        Task<IEnumerable<Empresa>> GetDatosIndexAsync();

        Task<int> CrearEmpresa(Empresa nuevaEmpresa);
    }

    public class RepositorioDatosEmpresa : IRespositorioDatosEmpresa
    {
        private readonly string connectionString;

        public RepositorioDatosEmpresa(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<Empresa> ObtenerDatosAsync()
        {
            Empresa listado = new Empresa();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    const string selectQuery = "SELECT * FROM empresa limit 1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var objEmpresa = new Empresa
                                {
                                    CodEmpresa = reader.GetInt32(reader.GetOrdinal("Cod_Empresa")),
                                    NombreEmpresa = reader.GetString(reader.GetOrdinal("Nombre_Empresa")),
                                    NomAdminEmpresa = reader.GetString(reader.GetOrdinal("Nom_Admin_Empresa")),
                                    DomicilioEmpresa = reader.GetString(reader.GetOrdinal("Domicilio_Empresa")),
                                    ColoniaEmpresa = reader.GetString(reader.GetOrdinal("Colonia_Empresa")),
                                    PoblacionEmpresa = reader.GetString(reader.GetOrdinal("Poblacion_Empresa")),
                                    ProvinciaEmpresa = reader.GetString(reader.GetOrdinal("Provincia_Empresa")),
                                    CodPostalEmpresa = reader.GetString(reader.GetOrdinal("Cod_Postal_Empresa")),
                                    EmailEmpresa = reader.GetString(reader.GetOrdinal("Email_Empresa")),
                                    RFCEmpresa = reader.GetString(reader.GetOrdinal("RFC_Empresa")),
                                    SiglasEmpresa = reader.GetString(reader.GetOrdinal("Siglas_Empresa")),
                                    LogoEmpresa = reader.IsDBNull(reader.GetOrdinal("Logo_Empresa")) ? null : (byte[])reader["Logo_Empresa"],
                                    FolioOrdTrabajo = reader.GetInt32(reader.GetOrdinal("Folio_OrdTrabajo")),
                                    ManejaComboCalle = reader.GetBoolean(reader.GetOrdinal("Maneja_Combo_Calle")),
                                    Activa =reader.GetBoolean(reader.GetOrdinal("Activa")),
                                    NombreRecibeDinero =  reader.GetString(reader.GetOrdinal("Nombre_Recibe_dinero")),
                                    NombreFirmaContrato = reader.GetString(reader.GetOrdinal("Nombre_firma_contrato")),
                                    NombreDirectorComercial = reader.GetString(reader.GetOrdinal("Nombre_director_comercial")),
                                    NumeroDeCajas = reader.GetInt32(reader.GetOrdinal("Numero_de_cajas")),
                                    SerieFactura =  reader.GetString(reader.GetOrdinal("Serie_Factura")),
                                    FolioFactura = reader.GetInt32(reader.GetOrdinal("Folio_Factura")),
                                    FolioContrato =reader.GetInt32(reader.GetOrdinal("FolioContrato")),
                                    ContrComu =  reader.GetBoolean(reader.GetOrdinal("ContrComu")),
                                    ColorReporte = reader.GetString(reader.GetOrdinal("ColorReporte")),
                                    latitud= reader.GetDecimal(reader.GetOrdinal("latitud")),
                                    longitud = reader.GetDecimal(reader.GetOrdinal("longitud")),
                                    googlemapapikey = reader.GetString(reader.GetOrdinal("googlemapapikey"))
                                };
                                listado = objEmpresa;
                               
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener los datos: {ex.Message}");
            }

            return listado;
        }

        public async Task<Empresa> ObtenerDatosSingletonAsync(int _id)
        {
            Empresa datosEmpresa = null;

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                     string selectQuery = "SELECT * FROM empresa where Cod_Empresa=" + _id;

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                datosEmpresa = new Empresa
                                {
                                    CodEmpresa = reader.GetInt32(reader.GetOrdinal("Cod_Empresa")),
                                    NombreEmpresa = reader.GetString(reader.GetOrdinal("Nombre_Empresa")),
                                    NomAdminEmpresa = reader.GetString(reader.GetOrdinal("Nom_Admin_Empresa")),
                                    DomicilioEmpresa = reader.GetString(reader.GetOrdinal("Domicilio_Empresa")),
                                    ColoniaEmpresa = reader.GetString(reader.GetOrdinal("Colonia_Empresa")),
                                    PoblacionEmpresa = reader.GetString(reader.GetOrdinal("Poblacion_Empresa")),
                                    ProvinciaEmpresa = reader.GetString(reader.GetOrdinal("Provincia_Empresa")),
                                    CodPostalEmpresa = reader.GetString(reader.GetOrdinal("Cod_Postal_Empresa")),
                                    EmailEmpresa = reader.GetString(reader.GetOrdinal("Email_Empresa")),
                                    RFCEmpresa = reader.GetString(reader.GetOrdinal("RFC_Empresa")),
                                    SiglasEmpresa = reader.GetString(reader.GetOrdinal("Siglas_Empresa")),
                                    LogoEmpresa = reader.IsDBNull(reader.GetOrdinal("Logo_Empresa")) ? null : (byte[])reader["Logo_Empresa"],
                                    FolioOrdTrabajo = reader.GetInt32(reader.GetOrdinal("Folio_OrdTrabajo")),
                                    ManejaComboCalle =  reader.GetBoolean(reader.GetOrdinal("Maneja_Combo_Calle")),
                                    Activa =  reader.GetBoolean(reader.GetOrdinal("Activa")),
                                    NombreRecibeDinero = reader.IsDBNull(reader.GetOrdinal("Nombre_Recibe_dinero")) ? null : reader.GetString(reader.GetOrdinal("Nombre_Recibe_dinero")),
                                    NombreFirmaContrato = reader.IsDBNull(reader.GetOrdinal("Nombre_firma_contrato")) ? null : reader.GetString(reader.GetOrdinal("Nombre_firma_contrato")),
                                    NombreDirectorComercial = reader.IsDBNull(reader.GetOrdinal("Nombre_director_comercial")) ? null : reader.GetString(reader.GetOrdinal("Nombre_director_comercial")),
                                    NumeroDeCajas = reader.GetInt32(reader.GetOrdinal("Numero_de_cajas")),
                                    SerieFactura =  reader.GetString(reader.GetOrdinal("Serie_Factura")),
                                    FolioFactura =  reader.GetInt32(reader.GetOrdinal("Folio_Factura")),
                                    FolioContrato = reader.GetInt32(reader.GetOrdinal("FolioContrato")),
                                    ContrComu = reader.GetBoolean(reader.GetOrdinal("ContrComu")),
                                    ColorReporte = reader.GetString(reader.GetOrdinal("ColorReporte")),
                                    latitud = reader.GetDecimal(reader.GetOrdinal("latitud")),
                                    longitud = reader.GetDecimal(reader.GetOrdinal("longitud")),
                                    googlemapapikey = reader.GetString(reader.GetOrdinal("googlemapapikey"))
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener los datos: {ex.Message}");
            }

            return datosEmpresa;
        }

        //public async Task EditarEmpresaAsync(Empresa empresa, bool actualizarlogo)
        //{
        //    try
        //    {
        //        using (var connection = new MySqlConnection(connectionString))
        //        {
        //            await connection.OpenAsync();

        //             string updateQuery = @"
        //                UPDATE empresa 
        //                SET 
        //                    Nombre_Empresa = @NombreEmpresa,
        //                    Nom_Admin_Empresa = @NomAdminEmpresa,
        //                    Domicilio_Empresa = @DomicilioEmpresa,
        //                    Colonia_Empresa = @ColoniaEmpresa,
        //                    Poblacion_Empresa = @PoblacionEmpresa,
        //                    Provincia_Empresa = @ProvinciaEmpresa,
        //                    Cod_Postal_Empresa = @CodPostalEmpresa,
        //                    Email_Empresa = @EmailEmpresa,
        //                    RFC_Empresa = @RFCEmpresa,
        //                    Siglas_Empresa = @SiglasEmpresa,

        //                    Folio_OrdTrabajo = @FolioOrdTrabajo,
        //                    Maneja_Combo_Calle = @ManejaComboCalle,
        //                    Activa = @Activa,
        //                    Nombre_Recibe_dinero = @NombreRecibeDinero,
        //                    Nombre_firma_contrato = @NombreFirmaContrato,
        //                    Nombre_director_comercial = @NombreDirectorComercial,
        //                    Numero_de_cajas = @NumeroDeCajas,
        //                    Serie_Factura = @SerieFactura,
        //                    Folio_Factura = @FolioFactura,
        //                    FolioContrato = @FolioContrato,ColorReporte=@ColorReporte,latitud=@latitud, longitud=@longitud,googlemapapikey=@googlemapapikey,";

        //            if (actualizarlogo)
        //            {
        //                updateQuery += "Logo_Empresa = @LogoEmpresa,";
        //            }

        //            updateQuery +=" ContrComu = @ContrComu WHERE Cod_Empresa = @CodEmpresa";

        //            using (var updateCommand = new MySqlCommand(updateQuery, connection))
        //            {
        //                updateCommand.Parameters.AddWithValue("@CodEmpresa", empresa.CodEmpresa);
        //                updateCommand.Parameters.AddWithValue("@NombreEmpresa", empresa.NombreEmpresa);
        //                updateCommand.Parameters.AddWithValue("@NomAdminEmpresa", empresa.NomAdminEmpresa);
        //                updateCommand.Parameters.AddWithValue("@DomicilioEmpresa", empresa.DomicilioEmpresa);
        //                updateCommand.Parameters.AddWithValue("@ColoniaEmpresa", empresa.ColoniaEmpresa);
        //                updateCommand.Parameters.AddWithValue("@PoblacionEmpresa", empresa.PoblacionEmpresa);
        //                updateCommand.Parameters.AddWithValue("@ProvinciaEmpresa", empresa.ProvinciaEmpresa);
        //                updateCommand.Parameters.AddWithValue("@CodPostalEmpresa", empresa.CodPostalEmpresa);
        //                updateCommand.Parameters.AddWithValue("@EmailEmpresa", empresa.EmailEmpresa);
        //                updateCommand.Parameters.AddWithValue("@RFCEmpresa", empresa.RFCEmpresa);
        //                updateCommand.Parameters.AddWithValue("@ColorReporte", empresa.ColorReporte);
        //                updateCommand.Parameters.AddWithValue("@longitud", empresa.longitud);
        //                updateCommand.Parameters.AddWithValue("@latitud", empresa.latitud);
        //                updateCommand.Parameters.AddWithValue("@googlemapapikey", empresa.googlemapapikey);

        //                if (actualizarlogo)
        //                {
        //                    updateCommand.Parameters.AddWithValue("@LogoEmpresa", empresa.LogoEmpresa);
        //                }
        //                updateCommand.Parameters.AddWithValue("@SiglasEmpresa", empresa.SiglasEmpresa);

        //                updateCommand.Parameters.AddWithValue("@FolioOrdTrabajo", empresa.FolioOrdTrabajo);
        //                updateCommand.Parameters.AddWithValue("@ManejaComboCalle", empresa.ManejaComboCalle);
        //                updateCommand.Parameters.AddWithValue("@Activa", empresa.Activa);
        //                updateCommand.Parameters.AddWithValue("@NombreRecibeDinero", empresa.NombreRecibeDinero);
        //                updateCommand.Parameters.AddWithValue("@NombreFirmaContrato", empresa.NombreFirmaContrato);
        //                updateCommand.Parameters.AddWithValue("@NombreDirectorComercial", empresa.NombreDirectorComercial);
        //                updateCommand.Parameters.AddWithValue("@NumeroDeCajas", empresa.NumeroDeCajas);
        //                updateCommand.Parameters.AddWithValue("@SerieFactura", empresa.SerieFactura);
        //                updateCommand.Parameters.AddWithValue("@FolioFactura", empresa.FolioFactura);
        //                updateCommand.Parameters.AddWithValue("@FolioContrato", empresa.FolioContrato);
        //                updateCommand.Parameters.AddWithValue("@ContrComu", empresa.ContrComu);

        //                await updateCommand.ExecuteNonQueryAsync();
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error al actualizar la empresa: {ex.Message}");
        //    }
        // }
        public async Task EditarEmpresaAsync(Empresa empresa, bool actualizarlogo)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"
                UPDATE empresa 
                SET 
                    Nombre_Empresa = @NombreEmpresa,
                    Nom_Admin_Empresa = @NomAdminEmpresa,
                    Domicilio_Empresa = @DomicilioEmpresa,
                    Colonia_Empresa = @ColoniaEmpresa,
                    Poblacion_Empresa = @PoblacionEmpresa,
                    Provincia_Empresa = @ProvinciaEmpresa,
                    Cod_Postal_Empresa = @CodPostalEmpresa,
                    Email_Empresa = @EmailEmpresa,
                    RFC_Empresa = @RFCEmpresa,
                    Siglas_Empresa = @SiglasEmpresa,
                    Folio_OrdTrabajo = @FolioOrdTrabajo,
                    Maneja_Combo_Calle = @ManejaComboCalle,
                    Activa = @Activa,
                    Nombre_Recibe_dinero = @NombreRecibeDinero,
                    Nombre_firma_contrato = @NombreFirmaContrato,
                    Nombre_director_comercial = @NombreDirectorComercial,
                    Numero_de_cajas = @NumeroDeCajas,
                    Serie_Factura = @SerieFactura,
                    Folio_Factura = @FolioFactura,
                    FolioContrato = @FolioContrato,
                    ColorReporte = @ColorReporte,
                    latitud = @latitud,
                    longitud = @longitud,
                    googlemapapikey = @googlemapapikey";

                    if (actualizarlogo)
                    {
                        updateQuery += ", Logo_Empresa = @LogoEmpresa";
                    }

                    updateQuery += " WHERE Cod_Empresa = @CodEmpresa";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        // Parámetros comunes
                        updateCommand.Parameters.AddWithValue("@CodEmpresa", empresa.CodEmpresa);
                        updateCommand.Parameters.AddWithValue("@NombreEmpresa", empresa.NombreEmpresa);
                        updateCommand.Parameters.AddWithValue("@NomAdminEmpresa", empresa.NomAdminEmpresa);
                        updateCommand.Parameters.AddWithValue("@DomicilioEmpresa", empresa.DomicilioEmpresa);
                        updateCommand.Parameters.AddWithValue("@ColoniaEmpresa", empresa.ColoniaEmpresa);
                        updateCommand.Parameters.AddWithValue("@PoblacionEmpresa", empresa.PoblacionEmpresa);
                        updateCommand.Parameters.AddWithValue("@ProvinciaEmpresa", empresa.ProvinciaEmpresa);
                        updateCommand.Parameters.AddWithValue("@CodPostalEmpresa", empresa.CodPostalEmpresa);
                        updateCommand.Parameters.AddWithValue("@EmailEmpresa", empresa.EmailEmpresa);
                        updateCommand.Parameters.AddWithValue("@RFCEmpresa", empresa.RFCEmpresa);
                        updateCommand.Parameters.AddWithValue("@ColorReporte", empresa.ColorReporte);
                        updateCommand.Parameters.AddWithValue("@longitud", empresa.longitud);
                        updateCommand.Parameters.AddWithValue("@latitud", empresa.latitud);
                        updateCommand.Parameters.AddWithValue("@googlemapapikey", empresa.googlemapapikey);

                        if (actualizarlogo && empresa.LogoEmpresaData != null)
                        {
                            updateCommand.Parameters.AddWithValue("@LogoEmpresa", empresa.LogoEmpresaData);
                        }

                        updateCommand.Parameters.AddWithValue("@SiglasEmpresa", empresa.SiglasEmpresa);
                        updateCommand.Parameters.AddWithValue("@FolioOrdTrabajo", empresa.FolioOrdTrabajo);
                        updateCommand.Parameters.AddWithValue("@ManejaComboCalle", empresa.ManejaComboCalle);
                        updateCommand.Parameters.AddWithValue("@Activa", empresa.Activa);
                        updateCommand.Parameters.AddWithValue("@NombreRecibeDinero", empresa.NombreRecibeDinero);
                        updateCommand.Parameters.AddWithValue("@NombreFirmaContrato", empresa.NombreFirmaContrato);
                        updateCommand.Parameters.AddWithValue("@NombreDirectorComercial", empresa.NombreDirectorComercial);
                        updateCommand.Parameters.AddWithValue("@NumeroDeCajas", empresa.NumeroDeCajas);
                        updateCommand.Parameters.AddWithValue("@SerieFactura", empresa.SerieFactura);
                        updateCommand.Parameters.AddWithValue("@FolioFactura", empresa.FolioFactura);
                        updateCommand.Parameters.AddWithValue("@FolioContrato", empresa.FolioContrato);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar la empresa: {ex.Message}");
                throw; // Propaga la excepción si es necesario
            }
        }


        public async Task<IEnumerable<Empresa>> GetDatosIndexAsync()
        {
            var listado = new List<Empresa>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    const string selectQuery = "SELECT Siglas_empresa, Nombre_Empresa, RFC_Empresa, Logo_Empresa FROM empresa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var empresa = new Empresa
                                {
                                    SiglasEmpresa = reader.GetString(reader.GetOrdinal("Siglas_Empresa")),
                                    NombreEmpresa = reader.GetString(reader.GetOrdinal("Nombre_Empresa")),
                                    RFCEmpresa = reader.GetString(reader.GetOrdinal("RFC_Empresa")),
                                    LogoEmpresa = reader.IsDBNull(reader.GetOrdinal("Logo_Empresa")) ? null : (byte[])reader["Logo_Empresa"]
                                };

                                listado.Add(empresa);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener los datos de índice: {ex.Message}");
            }

            return listado;
        }

        public async Task<int> CrearEmpresa(Empresa nuevaEmpresa)
        {
            int resultado = 0;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = @"
                INSERT INTO EMPRESA
                (Nombre_Empresa, Nom_Admin_Empresa, Domicilio_Empresa, Colonia_Empresa, Poblacion_Empresa, 
                Provincia_Empresa, Cod_Postal_Empresa, Email_Empresa, RFC_Empresa, Siglas_Empresa, Logo_Empresa, 
                Folio_OrdTrabajo, Maneja_Combo_Calle, Activa, Nombre_Recibe_dinero, Nombre_firma_contrato, 
                Nombre_director_comercial, Numero_de_cajas, Serie_Factura, Folio_Factura, FolioContrato, ContrComu, ColorReporte)
                VALUES
                (@NombreEmpresa, @NomAdminEmpresa, @DomicilioEmpresa, @ColoniaEmpresa, @PoblacionEmpresa, 
                @ProvinciaEmpresa, @CodPostalEmpresa, @EmailEmpresa, @RFCEmpresa, @SiglasEmpresa, @LogoEmpresa, 
                @FolioOrdTrabajo, @ManejaComboCalle, @Activa, @NombreRecibeDinero, @NombreFirmaContrato, 
                @NombreDirectorComercial, @NumeroDeCajas, @SerieFactura, @FolioFactura, @FolioContrato, @ContrComu, @ColorReporte, latitud=@latitud, longitud=@longitud, googlemapapikey=@googlemapapikey);";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@NombreEmpresa", nuevaEmpresa.NombreEmpresa);
                        insertCommand.Parameters.AddWithValue("@NomAdminEmpresa", nuevaEmpresa.NomAdminEmpresa);
                        insertCommand.Parameters.AddWithValue("@DomicilioEmpresa", nuevaEmpresa.DomicilioEmpresa);
                        insertCommand.Parameters.AddWithValue("@ColoniaEmpresa", nuevaEmpresa.ColoniaEmpresa);
                        insertCommand.Parameters.AddWithValue("@PoblacionEmpresa", nuevaEmpresa.PoblacionEmpresa);
                        insertCommand.Parameters.AddWithValue("@ProvinciaEmpresa", nuevaEmpresa.ProvinciaEmpresa);
                        insertCommand.Parameters.AddWithValue("@CodPostalEmpresa", nuevaEmpresa.CodPostalEmpresa);
                        insertCommand.Parameters.AddWithValue("@EmailEmpresa", nuevaEmpresa.EmailEmpresa);
                        insertCommand.Parameters.AddWithValue("@RFCEmpresa", nuevaEmpresa.RFCEmpresa);
                        insertCommand.Parameters.AddWithValue("@SiglasEmpresa", nuevaEmpresa.SiglasEmpresa);
                        insertCommand.Parameters.AddWithValue("@LogoEmpresa", nuevaEmpresa.LogoEmpresa );
                        insertCommand.Parameters.AddWithValue("@FolioOrdTrabajo", nuevaEmpresa.FolioOrdTrabajo);
                        insertCommand.Parameters.AddWithValue("@ManejaComboCalle", (bool)nuevaEmpresa.ManejaComboCalle );
                        insertCommand.Parameters.AddWithValue("@Activa", (bool)nuevaEmpresa.Activa );
                        insertCommand.Parameters.AddWithValue("@NombreRecibeDinero", nuevaEmpresa.NombreRecibeDinero);
                        insertCommand.Parameters.AddWithValue("@NombreFirmaContrato", nuevaEmpresa.NombreFirmaContrato);
                        insertCommand.Parameters.AddWithValue("@NombreDirectorComercial", nuevaEmpresa.NombreDirectorComercial);
                        insertCommand.Parameters.AddWithValue("@NumeroDeCajas", nuevaEmpresa.NumeroDeCajas );
                        insertCommand.Parameters.AddWithValue("@SerieFactura", nuevaEmpresa.SerieFactura);
                        insertCommand.Parameters.AddWithValue("@FolioFactura", nuevaEmpresa.FolioFactura );
                        insertCommand.Parameters.AddWithValue("@FolioContrato", nuevaEmpresa.FolioContrato );
                        insertCommand.Parameters.AddWithValue("@ContrComu", nuevaEmpresa.ContrComu );
                        insertCommand.Parameters.AddWithValue("@ColorReporte", nuevaEmpresa.ColorReporte);
                        insertCommand.Parameters.AddWithValue("@googlemapapikey", nuevaEmpresa.googlemapapikey);
                        
                        insertCommand.Parameters.AddWithValue("@longitud", nuevaEmpresa.longitud);
                        insertCommand.Parameters.AddWithValue("@longitud", nuevaEmpresa.latitud);

                        resultado = await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al crear la empresa: {ex.Message}");
            }

            return resultado; // Retorna el número de filas afectadas
        }

    }
}
