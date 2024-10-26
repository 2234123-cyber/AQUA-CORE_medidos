using AQUA_CORE.Controllers.AdminCatalog;
using AQUA_CORE.Models;
using AQUA_CORE.Models.Administracion;
using AQUA_CORE.Models.Padron;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios.Administracion
{
    public interface IRepositorioaspnetuser
    {
      //  Task CrearAsync(aspnetusers usuario);
        Task<IEnumerable<UsuarioCore>> ObtenerListadoAsync();

        Task<UsuarioCore> ObtenerDetallexusernameAsync(string  username);

        Task<UsuarioCore> ObtenerDetallexmailAsync(string mail);
        Task<UsuarioCore> ObtenerDetalleAsync(string idUsuario);
        Task ModificarAsync(aspnetusers usuario);

        Task Inhabilitar(string idusuario);

        Task Habilitar(string idusuario);
        Task EliminarAsync(int idUsuario);
    }

    public class Repositorioaspnetuser : IRepositorioaspnetuser
    {
        private readonly string connectionString;

        public Repositorioaspnetuser(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<UsuarioCore>> ObtenerListadoAsync()
        {
            var listado = new List<UsuarioCore>();

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string selectQuery = "SELECT * FROM aspnetusers";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                using var reader = await selectCommand.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var usuario = new UsuarioCore
                    {
                        Id = reader.GetString("Id"),
                        UserName = reader.IsDBNull("UserName") ? "" : reader.GetString("UserName"),
                        NormalizedUserName = reader.IsDBNull("NormalizedUserName") ? "" : reader.GetString("NormalizedUserName"),
                        Email = reader.IsDBNull("Email") ? "" : reader.GetString("Email"),
                        NormalizedEmail = reader.IsDBNull("NormalizedEmail") ? "" : reader.GetString("NormalizedEmail"),
                        EmailConfirmed = reader.IsDBNull("EmailConfirmed") ? false : reader.GetBoolean("EmailConfirmed"),
                        PasswordHash = reader.IsDBNull("PasswordHash") ? "" : reader.GetString("PasswordHash"),
                        SecurityStamp = reader.IsDBNull("SecurityStamp") ? "" : reader.GetString("SecurityStamp"),
                        ConcurrencyStamp = reader.IsDBNull("ConcurrencyStamp") ? "" : reader.GetString("ConcurrencyStamp"),
                        PhoneNumber = reader.IsDBNull("PhoneNumber") ? "" : reader.GetString("PhoneNumber"),
                        PhoneNumberConfirmed = reader.IsDBNull("PhoneNumberConfirmed") ? false : reader.GetBoolean("PhoneNumberConfirmed"),
                        TwoFactorEnabled = reader.IsDBNull("TwoFactorEnabled") ? false : reader.GetBoolean("TwoFactorEnabled"),
                        LockoutEnd = reader.IsDBNull("LockoutEnd") ? (DateTimeOffset?)DateTime.Now : reader.GetDateTimeOffset("LockoutEnd"),
                        LockoutEnabled = reader.IsDBNull("LockoutEnabled") ? false : reader.GetBoolean("LockoutEnabled"),
                        AccessFailedCount = reader.IsDBNull("AccessFailedCount")  ?0 : reader.GetInt32("AccessFailedCount"),
                        IDDepartamento = reader.IsDBNull("IDDepartamento") ? 0 : reader.GetInt32("IDDepartamento"),
                        IDProveedor = reader.IsDBNull("IDProveedor") ? 0 : reader.GetInt32("IDProveedor"),
                        Cuenta = reader.IsDBNull("Cuenta") ? 0 : reader.GetInt32("Cuenta"),
                        IDComunidad = reader.IsDBNull("IDComunidad") ? 0 : reader.GetInt32("IDComunidad"),
                        NombreCompleto = reader.IsDBNull("NombreCompleto") ? "" : reader.GetString("NombreCompleto"),
                        Activo = reader.IsDBNull("Activo") ? false : reader.GetBoolean("Activo")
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

        //public async Task CrearAsync(aspnetusers usuario)
        //{
        //    using var connection = new MySqlConnection(connectionString);
        //    await connection.OpenAsync();
        //    string insertQuery = "INSERT INTO aspnetusers (userName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, IDDepartamento, IDProveedor, Cuenta, IDComunidad, NombreCompleto) " +
        //                         "VALUES (@userName, @NormalizedUserName, @Email, @NormalizedEmail, @EmailConfirmed, @PasswordHash, @SecurityStamp, @ConcurrencyStamp, @PhoneNumber, @PhoneNumberConfirmed, @TwoFactorEnabled, @LockoutEnd, @LockoutEnabled, @AccessFailedCount, @IDDepartamento, @IDProveedor, @Cuenta, @IDComunidad, @NombreCompleto)";

        //    using var insertCommand = new MySqlCommand(insertQuery, connection);
        //    insertCommand.Parameters.AddWithValue("@userName", (object)usuario.UserName ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@NormalizedUserName", (object)usuario.NormalizedUserName ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@Email", (object)usuario.Email ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@NormalizedEmail", (object)usuario.NormalizedEmail ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@EmailConfirmed", (object)usuario.EmailConfirmed ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@PasswordHash", (object)usuario.PasswordHash ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@SecurityStamp", (object)usuario.SecurityStamp ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@ConcurrencyStamp", (object)usuario.ConcurrencyStamp ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@PhoneNumber", (object)usuario.PhoneNumber ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@PhoneNumberConfirmed", (object)usuario.PhoneNumberConfirmed ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@TwoFactorEnabled", (object)usuario.TwoFactorEnabled ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@LockoutEnd", (object)usuario.LockoutEnd ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@LockoutEnabled", (object)usuario.LockoutEnabled ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@AccessFailedCount", (object)usuario.AccessFailedCount ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@IDDepartamento", (object)usuario.IDDepartamento ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@IDProveedor", (object)usuario.IDProveedor ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@Cuenta", (object)usuario.Cuenta ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@IDComunidad", (object)usuario.IDComunidad ?? DBNull.Value);
        //    insertCommand.Parameters.AddWithValue("@NombreCompleto", (object)usuario.NombreCompleto ?? DBNull.Value);

        //    await insertCommand.ExecuteNonQueryAsync();
        //}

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
            updateCommand.Parameters.AddWithValue("@id", usuario.Id);
            updateCommand.Parameters.AddWithValue("@userName", (object)usuario.UserName ?? DBNull.Value);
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

        public async Task<UsuarioCore> ObtenerDetalleAsync(string idUsuario)
        {
            UsuarioCore usuarioDetalle = null;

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
                    usuarioDetalle = new UsuarioCore
                    {
                        Id = reader.GetString("Id"),
                        UserName = reader.IsDBNull("UserName") ? "" : reader.GetString("UserName"),
                        NormalizedUserName = reader.IsDBNull("NormalizedUserName") ? "" : reader.GetString("NormalizedUserName"),
                        Email = reader.IsDBNull("Email") ? "" : reader.GetString("Email"),
                        NormalizedEmail = reader.IsDBNull("NormalizedEmail") ? "" : reader.GetString("NormalizedEmail"),
                        EmailConfirmed = reader.IsDBNull("EmailConfirmed") ? false : reader.GetBoolean("EmailConfirmed"),
                        PasswordHash = reader.IsDBNull("PasswordHash") ? "" : reader.GetString("PasswordHash"),
                        SecurityStamp = reader.IsDBNull("SecurityStamp") ? "" : reader.GetString("SecurityStamp"),
                        ConcurrencyStamp = reader.IsDBNull("ConcurrencyStamp") ? "" : reader.GetString("ConcurrencyStamp"),
                        PhoneNumber = reader.IsDBNull("PhoneNumber") ? "" : reader.GetString("PhoneNumber"),
                        PhoneNumberConfirmed = reader.IsDBNull("PhoneNumberConfirmed") ? false : reader.GetBoolean("PhoneNumberConfirmed"),
                        TwoFactorEnabled = reader.IsDBNull("TwoFactorEnabled") ? false : reader.GetBoolean("TwoFactorEnabled"),
                        LockoutEnd = reader.IsDBNull("LockoutEnd") ? (DateTimeOffset?)DateTime.Now : reader.GetDateTimeOffset("LockoutEnd"),
                        LockoutEnabled = reader.IsDBNull("LockoutEnabled") ? false : reader.GetBoolean("LockoutEnabled"),
                        AccessFailedCount = reader.IsDBNull("AccessFailedCount") ? 0 : reader.GetInt32("AccessFailedCount"),
                        IDDepartamento = reader.IsDBNull("IDDepartamento") ? 0 : reader.GetInt32("IDDepartamento"),
                        IDProveedor = reader.IsDBNull("IDProveedor") ? 0 : reader.GetInt32("IDProveedor"),
                        Cuenta = reader.IsDBNull("Cuenta") ? 0 : reader.GetInt32("Cuenta"),
                        IDComunidad = reader.IsDBNull("IDComunidad") ? 0 : reader.GetInt32("IDComunidad"),
                        NombreCompleto = reader.IsDBNull("NombreCompleto") ? "" : reader.GetString("NombreCompleto"),
                        Activo = reader.IsDBNull("Activo") ? false : reader.GetBoolean("Activo")
                    };

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle del usuario: {ex.Message}");
            }

            return usuarioDetalle;
        }

        public async Task<UsuarioCore> ObtenerDetallexusernameAsync(string  username)
        {
            UsuarioCore usuarioDetalle = null;

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string selectQuery = "SELECT * FROM aspnetusers WHERE username = @username";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                selectCommand.Parameters.AddWithValue("@username", username);

                using var reader = await selectCommand.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    usuarioDetalle = new UsuarioCore
                    {
                        Id = reader.GetString("Id"),
                        UserName = reader.IsDBNull("UserName") ? "" : reader.GetString("UserName"),
                        NormalizedUserName = reader.IsDBNull("NormalizedUserName") ? "" : reader.GetString("NormalizedUserName"),
                        Email = reader.IsDBNull("Email") ? "" : reader.GetString("Email"),
                        NormalizedEmail = reader.IsDBNull("NormalizedEmail") ? "" : reader.GetString("NormalizedEmail"),
                        EmailConfirmed = reader.IsDBNull("EmailConfirmed") ? false : reader.GetBoolean("EmailConfirmed"),
                        PasswordHash = reader.IsDBNull("PasswordHash") ? "" : reader.GetString("PasswordHash"),
                        SecurityStamp = reader.IsDBNull("SecurityStamp") ? "" : reader.GetString("SecurityStamp"),
                        ConcurrencyStamp = reader.IsDBNull("ConcurrencyStamp") ? "" : reader.GetString("ConcurrencyStamp"),
                        PhoneNumber = reader.IsDBNull("PhoneNumber") ? "" : reader.GetString("PhoneNumber"),
                        PhoneNumberConfirmed = reader.IsDBNull("PhoneNumberConfirmed") ? false : reader.GetBoolean("PhoneNumberConfirmed"),
                        TwoFactorEnabled = reader.IsDBNull("TwoFactorEnabled") ? false : reader.GetBoolean("TwoFactorEnabled"),
                        LockoutEnd = reader.IsDBNull("LockoutEnd") ? (DateTimeOffset?)DateTime.Now : reader.GetDateTimeOffset("LockoutEnd"),
                        LockoutEnabled = reader.IsDBNull("LockoutEnabled") ? false : reader.GetBoolean("LockoutEnabled"),
                        AccessFailedCount = reader.IsDBNull("AccessFailedCount") ? 0 : reader.GetInt32("AccessFailedCount"),
                        IDDepartamento = reader.IsDBNull("IDDepartamento") ? 0 : reader.GetInt32("IDDepartamento"),
                        IDProveedor = reader.IsDBNull("IDProveedor") ? 0 : reader.GetInt32("IDProveedor"),
                        Cuenta = reader.IsDBNull("Cuenta") ? 0 : reader.GetInt32("Cuenta"),
                        IDComunidad = reader.IsDBNull("IDComunidad") ? 0 : reader.GetInt32("IDComunidad"),
                        NombreCompleto = reader.IsDBNull("NombreCompleto") ? "" : reader.GetString("NombreCompleto"),
                        Activo = reader.IsDBNull("Activo") ? false : reader.GetBoolean("Activo")
                    };

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle del usuario: {ex.Message}");
            }

            return usuarioDetalle;
        }

        public async Task<UsuarioCore> ObtenerDetallexmailAsync(string mail)
        {
            UsuarioCore usuarioDetalle = null;

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string selectQuery = "SELECT * FROM aspnetusers WHERE Email = @Email";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                selectCommand.Parameters.AddWithValue("@Email", mail);

                using var reader = await selectCommand.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    usuarioDetalle = new UsuarioCore
                    {
                        Id = reader.GetString("Id"),
                        UserName = reader.IsDBNull("UserName") ? "" : reader.GetString("UserName"),
                        NormalizedUserName = reader.IsDBNull("NormalizedUserName") ? "" : reader.GetString("NormalizedUserName"),
                        Email = reader.IsDBNull("Email") ? "" : reader.GetString("Email"),
                        NormalizedEmail = reader.IsDBNull("NormalizedEmail") ? "" : reader.GetString("NormalizedEmail"),
                        EmailConfirmed = reader.IsDBNull("EmailConfirmed") ? false : reader.GetBoolean("EmailConfirmed"),
                        PasswordHash = reader.IsDBNull("PasswordHash") ? "" : reader.GetString("PasswordHash"),
                        SecurityStamp = reader.IsDBNull("SecurityStamp") ? "" : reader.GetString("SecurityStamp"),
                        ConcurrencyStamp = reader.IsDBNull("ConcurrencyStamp") ? "" : reader.GetString("ConcurrencyStamp"),
                        PhoneNumber = reader.IsDBNull("PhoneNumber") ? "" : reader.GetString("PhoneNumber"),
                        PhoneNumberConfirmed = reader.IsDBNull("PhoneNumberConfirmed") ? false : reader.GetBoolean("PhoneNumberConfirmed"),
                        TwoFactorEnabled = reader.IsDBNull("TwoFactorEnabled") ? false : reader.GetBoolean("TwoFactorEnabled"),
                        LockoutEnd = reader.IsDBNull("LockoutEnd") ? (DateTimeOffset?)DateTime.Now : reader.GetDateTimeOffset("LockoutEnd"),
                        LockoutEnabled = reader.IsDBNull("LockoutEnabled") ? false : reader.GetBoolean("LockoutEnabled"),
                        AccessFailedCount = reader.IsDBNull("AccessFailedCount") ? 0 : reader.GetInt32("AccessFailedCount"),
                        IDDepartamento = reader.IsDBNull("IDDepartamento") ? 0 : reader.GetInt32("IDDepartamento"),
                        IDProveedor = reader.IsDBNull("IDProveedor") ? 0 : reader.GetInt32("IDProveedor"),
                        Cuenta = reader.IsDBNull("Cuenta") ? 0 : reader.GetInt32("Cuenta"),
                        IDComunidad = reader.IsDBNull("IDComunidad") ? 0 : reader.GetInt32("IDComunidad"),
                        NombreCompleto = reader.IsDBNull("NombreCompleto") ? "" : reader.GetString("NombreCompleto"),
                        Activo = reader.IsDBNull("Activo") ? false : reader.GetBoolean("Activo")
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

     

        public async Task Inhabilitar(string idusuario)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string deleteQuery = "update aspnetusers set Activo='0' WHERE id = @id";

                using var deleteCommand = new MySqlCommand(deleteQuery, connection);
                deleteCommand.Parameters.AddWithValue("@id", idusuario);
                await deleteCommand.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al inhabiliatar el usuario: {ex.Message}");
            }
        }

        public async Task Habilitar(string idusuario)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string deleteQuery = "update aspnetusers set Activo='1' WHERE id = @id";

                using var deleteCommand = new MySqlCommand(deleteQuery, connection);
                deleteCommand.Parameters.AddWithValue("@id", idusuario);
                await deleteCommand.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al inhabiliatar el usuario: {ex.Message}");
            }
        }
    }
}
