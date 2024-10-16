using AQUA_CORE.Models;
using AQUA_CORE.Models.caja;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;
namespace AQUA_CORE.Administracion
{

    public interface IRepositoriocCertificados
    {
        Task<IEnumerable<certificados>> ObtenerListado();

        Task ModificarAsync(certificados objcertificado);
        Task<certificados> ObtenerDetalleAsync(int IDCertificado);


    }

    public class RepositorioCertificado : IRepositoriocCertificados
    {
        private readonly string connectionString;

        public RepositorioCertificado(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<certificados>> ObtenerListado()
        {
            List<certificados> listado = new List<certificados>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM certificados";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                certificados objcertificado = new certificados
                                {
                                    IDCertificado = (int)reader["IDCertificado"],
                                    CertificadoCer = (string)reader["CertificadoCer"],
                                    CertificadoKey = (string)reader["CertificadoKey"],
                                    Password = (string)reader["Password"],
                                    UsuarioMul = (string)reader["UsuarioMul"],
                                    PassMul = (string)reader["nPctDstMax"]
                                };

                                listado.Add(objcertificado);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de descuentos: {ex.Message}");
            }

            return listado;
        }

        public async Task<certificados> ObtenerDetalleAsync(int IDCertificado)
        {
            certificados certiDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM certificado WHERE IDCertificado = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", IDCertificado);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                certiDetalle = new certificados
                                {
                                    IDCertificado = (int)reader["IDCertificado"],
                                    CertificadoCer = (string)reader["CertificadoCer"],
                                    CertificadoKey = (string)reader["CertificadoKey"],
                                    Password = (string)reader["Password"],
                                    UsuarioMul = (string)reader["UsuarioMul"],
                                    PassMul = (string)reader["PassMul"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle del descuento: {ex.Message}");
            }

            return certiDetalle;
        }


        public async Task ModificarAsync(certificados objcertificado)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = "UPDATE certificado SET CertificadoCer = @CertificadoCer, CertificadoKey = @CertificadoKey, Password = @Password, UsuarioMul = @UsuarioMul, PassMul = @PassMul WHERE IDCertificado = @ID";

                using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@ID", objcertificado.IDCertificado);
                    updateCommand.Parameters.AddWithValue("@CertificadoCer", objcertificado.CertificadoCer);
                    updateCommand.Parameters.AddWithValue("@CertifocadiKey", objcertificado.CertificadoKey);
                    updateCommand.Parameters.AddWithValue("@Password", objcertificado.Password);
                    updateCommand.Parameters.AddWithValue("@HastaCon2", objcertificado.UsuarioMul);
                    updateCommand.Parameters.AddWithValue("@PctDstMax", objcertificado.PassMul);

                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
        }
    }
}