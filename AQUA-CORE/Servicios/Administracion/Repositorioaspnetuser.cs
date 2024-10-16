using AQUA_CORE.Models;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios.Administracion
{
    public interface IRepositorioaspnetuser    {
        Task CrearAsync(aspnetusers usuario);
        Task<IEnumerable<aspnetusers>> ObtenerListadoAsync();
        Task<aspnetusers> ObtenerDetalleAsync(int idUsuario);
        Task ModificarAsync(aspnetusers usuario);
        Task EliminarAsync(int idUsuario);
    }

    public class Repositorioaspnetuser : IRepositorioaspnetuser
    {
        private readonly string connectionString;

        public Repositorioaspnetuser(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<aspnetusers>> ObtenerListadoAsync()
        {
            var listado = new List<aspnetusers>();

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string selectQuery = "SELECT * FROM aspnetusers";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                using var reader = await selectCommand.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var usuario = new aspnetusers
                    {
                        id = reader.GetInt32("id"),
                        userName = reader.IsDBNull("userName") ? (int?)null : reader.GetInt32("userName"),
                        NormalizedUserName = reader.IsDBNull("NormalizedUserName") ? (DateTime?)null : reader.GetDateTime("NormalizedUserName"),
                        Email = reader.IsDBNull("Email") ? (int?)null : reader.GetInt32("Email"),
                        NormalizedEmail = reader.IsDBNull("NormalizedEmail") ? (int?)null : reader.GetInt32("NormalizedEmail"),
                        EmailConfirmed = reader.IsDBNull("EmailConfirmed") ? (DateTime?)null : reader.GetDateTime("EmailConfirmed"),
                        PasswordHash = reader.IsDBNull("PasswordHash") ? (DateTime?)null : reader.GetDateTime("PasswordHash"),
                        SecurityStamp = reader.IsDBNull("SecurityStamp") ? (int?)null : reader.GetInt32("SecurityStamp"),
                        ConcurrencyStamp = reader.IsDBNull("ConcurrencyStamp") ? (int?)null : reader.GetInt32("ConcurrencyStamp"),
                        PhoneNumber = reader.IsDBNull("PhoneNumber") ? (int?)null : reader.GetInt32("PhoneNumber"),
                        PhoneNumberConfirmed = reader.IsDBNull("PhoneNumberConfirmed") ? (int?)null : reader.GetInt32("PhoneNumberConfirmed"),
                        TwoFactorEnabled = reader.IsDBNull("TwoFactorEnabled") ? (int?)null : reader.GetInt32("TwoFactorEnabled"),
                        LockoutEnd = reader.IsDBNull("LockoutEnd") ? (int?)null : reader.GetInt32("LockoutEnd"),
                        LockoutEnabled = reader.IsDBNull("LockoutEnabled") ? (int?)null : reader.GetInt32("LockoutEnabled"),
                        AccessFailedCount = reader.IsDBNull("AccessFailedCount") ? (int?)null : reader.GetInt32("AccessFailedCount"),
                        IDDepartamento = reader.IsDBNull("IDDepartamento") ? (int?)null : reader.GetInt32("IDDepartamento"),
                        IDProveedor = reader.IsDBNull("IDProveedor") ? (int?)null : reader.GetInt32("IDProveedor"),
                        Cuenta = reader.IsDBNull("Cuenta") ? (int?)null : reader.GetInt32("Cuenta"),
                        IDComunidad = reader.IsDBNull("IDComunidad") ? (int?)null : reader.GetInt32("IDComunidad"),
                        NombreCompleto = reader.IsDBNull("NombreCompleto") ? (int?)null : reader.GetInt32("NombreCompleto"),
                    };
                    listado.Add(usuario);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
            }

            return listado;
        }

        public async Task CrearAsync(aspnetusers usuario)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            string insertQuery = "INSERT INTO aspnetusers (userName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, IDDepartamento, IDProveedor, Cuenta, IDComunidad, NombreCompleto) " +
                                 "VALUES (@userName, @NormalizedUserName, @Email, @NormalizedEmail, @EmailConfirmed, @PasswordHash, @SecurityStamp, @ConcurrencyStamp, @PhoneNumber, @PhoneNumberConfirmed, @TwoFactorEnabled, @LockoutEnd, @LockoutEnabled, @AccessFailedCount, @IDDepartamento, @IDProveedor, @Cuenta, @IDComunidad, @NombreCompleto)";

            using var insertCommand = new MySqlCommand(insertQuery, connection);
            insertCommand.Parameters.AddWithValue("@userName", (object)usuario.userName ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@NormalizedUserName", (object)usuario.NormalizedUserName ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@Email", (object)usuario.Email ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@NormalizedEmail", (object)usuario.NormalizedEmail ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@EmailConfirmed", (object)usuario.EmailConfirmed ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@PasswordHash", (object)usuario.PasswordHash ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@SecurityStamp", (object)usuario.SecurityStamp ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@ConcurrencyStamp", (object)usuario.ConcurrencyStamp ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@PhoneNumber", (object)usuario.PhoneNumber ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@PhoneNumberConfirmed", (object)usuario.PhoneNumberConfirmed ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@TwoFactorEnabled", (object)usuario.TwoFactorEnabled ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@LockoutEnd", (object)usuario.LockoutEnd ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@LockoutEnabled", (object)usuario.LockoutEnabled ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@AccessFailedCount", (object)usuario.AccessFailedCount ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@IDDepartamento", (object)usuario.IDDepartamento ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@IDProveedor", (object)usuario.IDProveedor ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@Cuenta", (object)usuario.Cuenta ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@IDComunidad", (object)usuario.IDComunidad ?? DBNull.Value);
            insertCommand.Parameters.AddWithValue("@NombreCompleto", (object)usuario.NombreCompleto ?? DBNull.Value);

            await insertCommand.ExecuteNonQueryAsync();
        }

        public async Task ModificarAsync(aspnetusers usuario)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            string updateQuery = "UPDATE aspnetusers SET userName = @userName, NormalizedUserName = @NormalizedUserName, Email = @Email, " +
                                 "NormalizedEmail = @NormalizedEmail, EmailConfirmed = @EmailConfirmed, PasswordHash = @PasswordHash, " +
                                 "SecurityStamp = @SecurityStamp, ConcurrencyStamp = @ConcurrencyStamp, PhoneNumber = @PhoneNumber, " +
                                 "PhoneNumberConfirmed = @PhoneNumberConfirmed, TwoFactorEnabled = @TwoFactorEnabled, LockoutEnd = @LockoutEnd, " +
                                 "LockoutEnabled = @LockoutEnabled, AccessFailedCount = @AccessFailedCount, IDDepartamento = @IDDepartamento, " +
                                 "IDProveedor = @IDProveedor, Cuenta = @Cuenta, IDComunidad = @IDComunidad, NombreCompleto = @NombreCompleto " +
                                 "WHERE id = @id";

            using var updateCommand = new MySqlCommand(updateQuery, connection);
            updateCommand.Parameters.AddWithValue("@id", usuario.id);
            updateCommand.Parameters.AddWithValue("@userName", (object)usuario.userName ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@NormalizedUserName", (object)usuario.NormalizedUserName ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@Email", (object)usuario.Email ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@NormalizedEmail", (object)usuario.NormalizedEmail ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@EmailConfirmed", (object)usuario.EmailConfirmed ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@PasswordHash", (object)usuario.PasswordHash ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@SecurityStamp", (object)usuario.SecurityStamp ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@ConcurrencyStamp", (object)usuario.ConcurrencyStamp ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@PhoneNumber", (object)usuario.PhoneNumber ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@PhoneNumberConfirmed", (object)usuario.PhoneNumberConfirmed ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@TwoFactorEnabled", (object)usuario.TwoFactorEnabled ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@LockoutEnd", (object)usuario.LockoutEnd ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@LockoutEnabled", (object)usuario.LockoutEnabled ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@AccessFailedCount", (object)usuario.AccessFailedCount ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@IDDepartamento", (object)usuario.IDDepartamento ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@IDProveedor", (object)usuario.IDProveedor ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@Cuenta", (object)usuario.Cuenta ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@IDComunidad", (object)usuario.IDComunidad ?? DBNull.Value);
            updateCommand.Parameters.AddWithValue("@NombreCompleto", (object)usuario.NombreCompleto ?? DBNull.Value);

            await updateCommand.ExecuteNonQueryAsync();
        }

        public async Task<aspnetusers> ObtenerDetalleAsync(int idUsuario)
        {
            aspnetusers usuarioDetalle = null;

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string selectQuery = "SELECT * FROM aspnetusers WHERE id = @id";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                selectCommand.Parameters.AddWithValue("@id", idUsuario);

                using var reader = await selectCommand.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    usuarioDetalle = new aspnetusers
                    {
                        id = reader.GetInt32("id"),
                        userName = reader.IsDBNull("userName") ? (int?)null : reader.GetInt32("userName"),
                        NormalizedUserName = reader.IsDBNull("NormalizedUserName") ? (DateTime?)null : reader.GetDateTime("NormalizedUserName"),
                        Email = reader.IsDBNull("Email") ? (int?)null : reader.GetInt32("Email"),
                        NormalizedEmail = reader.IsDBNull("NormalizedEmail") ? (int?)null : reader.GetInt32("NormalizedEmail"),
                        EmailConfirmed = reader.IsDBNull("EmailConfirmed") ? (DateTime?)null : reader.GetDateTime("EmailConfirmed"),
                        PasswordHash = reader.IsDBNull("PasswordHash") ? (DateTime?)null : reader.GetDateTime("PasswordHash"),
                        SecurityStamp = reader.IsDBNull("SecurityStamp") ? (int?)null : reader.GetInt32("SecurityStamp"),
                        ConcurrencyStamp = reader.IsDBNull("ConcurrencyStamp") ? (int?)null : reader.GetInt32("ConcurrencyStamp"),
                        PhoneNumber = reader.IsDBNull("PhoneNumber") ? (int?)null : reader.GetInt32("PhoneNumber"),
                        PhoneNumberConfirmed = reader.IsDBNull("PhoneNumberConfirmed") ? (int?)null : reader.GetInt32("PhoneNumberConfirmed"),
                        TwoFactorEnabled = reader.IsDBNull("TwoFactorEnabled") ? (int?)null : reader.GetInt32("TwoFactorEnabled"),
                        LockoutEnd = reader.IsDBNull("LockoutEnd") ? (int?)null : reader.GetInt32("LockoutEnd"),
                        LockoutEnabled = reader.IsDBNull("LockoutEnabled") ? (int?)null : reader.GetInt32("LockoutEnabled"),
                        AccessFailedCount = reader.IsDBNull("AccessFailedCount") ? (int?)null : reader.GetInt32("AccessFailedCount"),
                        IDDepartamento = reader.IsDBNull("IDDepartamento") ? (int?)null : reader.GetInt32("IDDepartamento"),
                        IDProveedor = reader.IsDBNull("IDProveedor") ? (int?)null : reader.GetInt32("IDProveedor"),
                        Cuenta = reader.IsDBNull("Cuenta") ? (int?)null : reader.GetInt32("Cuenta"),
                        IDComunidad = reader.IsDBNull("IDComunidad") ? (int?)null : reader.GetInt32("IDComunidad"),
                        NombreCompleto = reader.IsDBNull("NombreCompleto") ? (int?)null : reader.GetInt32("NombreCompleto"),
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle del usuario: {ex.Message}");
            }

            return usuarioDetalle;
        }

        public async Task EliminarAsync(int idUsuario)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string deleteQuery = "DELETE FROM aspnetusers WHERE id = @id";

                using var deleteCommand = new MySqlCommand(deleteQuery, connection);
                deleteCommand.Parameters.AddWithValue("@id", idUsuario);
                await deleteCommand.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el usuario: {ex.Message}");
            }
        }
    }
}
