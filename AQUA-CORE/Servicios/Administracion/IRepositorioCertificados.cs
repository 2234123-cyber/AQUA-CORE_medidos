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
        Task InsertarAsync(certificados objcertificado);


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
                                    PassMul = (string)reader["PassMul"]
                                };

                                listado.Add(objcertificado);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de el certificado: {ex.Message}");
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

                    string selectQuery = "SELECT * FROM certificados WHERE IDCertificado = @IDCertificado";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDCertificado", IDCertificado);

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
                Console.WriteLine($"Error al obtener el detalle del certificado: {ex.Message}");
            }

            return certiDetalle;
        }


        public async Task ModificarAsync(certificados objcertificado)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = "UPDATE certificados SET CertificadoCer = @CertificadoCer, CertificadoKey = @CertificadoKey, Password = @Password, UsuarioMul = @UsuarioMul, PassMul = @PassMul WHERE IDCertificado = @IDCertificado";

                using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@IDCertificado", objcertificado.IDCertificado);
                    updateCommand.Parameters.AddWithValue("@CertificadoCer", objcertificado.CertificadoCer);
                    updateCommand.Parameters.AddWithValue("@CertificadoKey", objcertificado.CertificadoKey);
                    updateCommand.Parameters.AddWithValue("@Password", objcertificado.Password);
                    updateCommand.Parameters.AddWithValue("@UsuarioMul", objcertificado.UsuarioMul);
                    updateCommand.Parameters.AddWithValue("@PassMul", objcertificado.PassMul);

                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task InsertarAsync(certificados objcertificado)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = @"
            INSERT INTO certificados (CertificadoCer, CertificadoKey, Password, UsuarioMul, PassMul) 
            VALUES (@CertificadoCer, @CertificadoKey, @Password, @UsuarioMul, @PassMul)";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@CertificadoCer", objcertificado.CertificadoCer);
                    insertCommand.Parameters.AddWithValue("@CertificadoKey", objcertificado.CertificadoKey);
                    insertCommand.Parameters.AddWithValue("@Password", objcertificado.Password);
                    insertCommand.Parameters.AddWithValue("@UsuarioMul", objcertificado.UsuarioMul);
                    insertCommand.Parameters.AddWithValue("@PassMul", objcertificado.PassMul);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

    }
}