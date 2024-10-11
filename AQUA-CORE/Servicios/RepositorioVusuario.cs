using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AQUA_CORE.Models.Padron;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using AQUA_CORE.Models;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioUsuarios
    {
        Task<IEnumerable<VUsuario>> ObtenerListadoUsuarios();
        Task<VUsuario> ObtenerUsuarioPorCuenta(int cuenta);

        // Métodos CRUD para el modelo Usuario
        Task<IEnumerable<Usuario>> ObtenerListadoUsuario();
        Task<Usuario> ObtenerUsuarioPorId(int idUsuario);
        Task<Usuario> CrearUsuario(Usuario usuario);
        Task<Usuario> ActualizarUsuario(Usuario usuario);
        Task<bool> EliminarUsuario(int idUsuario);
    }

    public class RepositorioUsuarios : IRepositorioUsuarios
    {
        private readonly string connectionString;

        public RepositorioUsuarios(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        // Métodos para VUsuario que ya tenías implementados
        public async Task<IEnumerable<VUsuario>> ObtenerListadoUsuarios()
        {
            List<VUsuario> listado = new List<VUsuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM VUsuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            VUsuario usuario = new VUsuario
                            {
                                //IDUsuario = reader.GetInt32("IDUsuario"),
                                //Cuenta = reader.GetInt32("Cuenta"),
                                //Nombre = reader.GetString("Nombre"),
                                //IDCalle = reader.GetInt32("IDCalle"),
                                //Nombres = reader.GetString("Nombres"),
                                //IDColonia = reader.GetInt32("IDColonia"),
                                //NombreAsentamiento = reader.GetString("NombreAsentamiento"),
                                //IDComunidad = reader.GetInt32("IDComunidad"),
                                //Comunidad = reader.GetString("Comunidad"),
                                //IDMunicipio = reader.GetInt32("IDMunicipio"),
                                //Descripcion = reader.GetString("Descripcion"),
                                //IDEstado = reader.GetInt32("IDEstado"),
                                //Estado = reader.GetString("Estado"),
                                //IDPais = reader.GetInt32("IDPais"),
                                //Pais = reader.GetString("Pais"),
                                //Cp = reader.GetString("cp"),
                                //Numext = reader.GetString("numext"),
                                //Numint = reader.GetString("numint"),
                                //Referencias = reader.GetString("referencias"),
                                //Telefono = reader.GetString("telefono"),
                                //Telefono2 = reader.GetString("TELEFONO2"),
                                //Email = reader.GetString("email"),
                                //Password = reader.GetString("password"),
                                //Pregsect = reader.GetString("pregsect"),
                                //Ressect = reader.GetString("ASressect"),
                                //IDUser = reader.GetInt32("IDUser"),
                                //Numlec = reader.GetInt32("numlec")
                            };

                            listado.Add(usuario);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de usuarios: {ex.Message}");
            }

            return listado;
        }

        public async Task<VUsuario> ObtenerUsuarioPorCuenta(int cuenta)
        {
            VUsuario usuario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vusuario WHERE Cuenta = @Usuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Usuario", cuenta);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuario = new VUsuario
                                {
                                    //IDUsuario = reader.GetInt32("IDUsuario"),
                                    //Cuenta = reader.GetInt32("Cuenta"),
                                    //Nombre = reader.GetString("Nombre"),
                                    //IDCalle = reader.GetInt32("IDCalle"),
                                    //Nombres = reader.GetString("Nombres"),
                                    //IDColonia = reader.GetInt32("IDColonia"),
                                    //NombreAsentamiento = reader.GetString("NombreAsentamiento"),
                                    //IDComunidad = reader.GetInt32("IDComunidad"),
                                    //Comunidad = reader.GetString("Comunidad"),
                                    //IDMunicipio = reader.GetInt32("IDMunicipio"),
                                    //Descripcion = reader.GetString("Descripcion"),
                                    //IDEstado = reader.GetInt32("IDEstado"),
                                    //Estado = reader.GetString("Estado"),
                                    //IDPais = reader.GetInt32("IDPais"),
                                    //Pais = reader.GetString("Pais"),
                                    //Cp = reader.GetString("cp"),
                                    //Numext = reader.GetString("numext"),
                                    //Numint = reader.GetString("numint"),
                                    //Referencias = reader.GetString("referencias"),
                                    //Telefono = reader.GetString("telefono"),
                                    //Telefono2 = reader.GetString("TELEFONO2"),
                                    //Email = reader.GetString("email"),
                                    //Password = reader.GetString("password"),
                                    //Pregsect = reader.GetString("pregsect"),
                                    //Ressect = reader.GetString("ASressect"),

                                    //Numlec = reader.GetInt32("numlec")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener usuario por cuenta: {ex.Message}");
            }

            return usuario;
        }

        public async Task<IEnumerable<Usuario>> ObtenerListadoUsuario()
        {
            List<Usuario> listado = new List<Usuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM Usuario"; // Asegúrate de que el nombre de la tabla sea correcto

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Usuario usuario = new Usuario
                            {
                                //Idusuario = reader.GetInt32("Idusuario"),
                                //Cuenta = reader.GetInt32("Cuenta"),
                                //Nombre = reader.GetString("Nombre"),
                                //IdCalle = reader.GetInt32("IdCalle"),
                                //IDColonia = reader.GetInt32("IDColonia"),
                                //IDComunidad = reader.GetInt32("IDComunidad"),
                                //IDMunicipio = reader.GetInt32("IDMunicipio"),
                                //IDEstado = reader.GetInt32("IDEstado"),
                                //IDPais = reader.GetInt32("IDPais"),
                                //Cp = reader.GetString("Cp"),
                                //Numext = reader.GetString("Numext"),
                                //Numint = reader.GetString("Numint"),
                                //Referencias = reader.GetString("Referencias"),
                                //Telefono = reader.GetString("Telefono"),
                                //Telefono2 = reader.GetString("Telefono2"),
                                //Email = reader.GetString("Email"),
                                //Password = reader.GetString("Password"),
                                //Pregsect = reader.GetString("Pregsect"),
                                //Ressect = reader.GetString("Ressect"),
                                //ClaveTipoUsuario = reader.GetString("ClaveTipoUsuario"),
                                //Numlec = reader.GetInt32("Numlec")
                            };

                            listado.Add(usuario);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de usuarios: {ex.Message}");
            }

            return listado;
        }


        public async Task<Usuario> ObtenerUsuarioPorId(int idUsuario)
        {
            Usuario usuario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM Usuario WHERE Idusuario = @IdUsuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IdUsuario", idUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuario = new Usuario
                                {
                                    //Idusuario = reader.GetInt32("Idusuario"),
                                    //Cuenta = reader.GetInt32("Cuenta"),
                                    //Nombre = reader.GetString("Nombre"),
                                    //IdCalle = reader.GetInt32("IdCalle"),
                                    //IDColonia = reader.GetInt32("IDColonia"),
                                    //IDComunidad = reader.GetInt32("IDComunidad"),
                                    //IDMunicipio = reader.GetInt32("IDMunicipio"),
                                    //IDEstado = reader.GetInt32("IDEstado"),
                                    //IDPais = reader.GetInt32("IDPais"),
                                    //Cp = reader.GetString("Cp"),
                                    //Numext = reader.GetString("Numext"),
                                    //Numint = reader.GetString("Numint"),
                                    //Referencias = reader.GetString("Referencias"),
                                    //Telefono = reader.GetString("Telefono"),
                                    //Telefono2 = reader.GetString("Telefono2"),
                                    //Email = reader.GetString("Email"),
                                    //Password = reader.GetString("Password"),
                                    //Pregsect = reader.GetString("Pregsect"),
                                    //Ressect = reader.GetString("Ressect"),
                                    //ClaveTipoUsuario = reader.GetString("ClaveTipoUsuario"),
                                    //Numlec = reader.GetInt32("Numlec")
                                    // Aquí van los demás campos del modelo Usuario
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener usuario por ID: {ex.Message}");
            }

            return usuario;
        }

        public async Task<Usuario> CrearUsuario(Usuario usuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = @"INSERT INTO Usuario (Cuenta, Nombre, IdCalle, IDColonia, IDComunidad, IDMunicipio, IDEstado, IDPais, Cp, Numext, Numint, Referencias, Telefono, Telefono2, Email, Password, Pregsect, Ressect, ClaveTipoUsuario, Numlec) 
                                   VALUES (@Cuenta, @Nombre, @IdCalle, @IDColonia, @IDComunidad, @IDMunicipio, @IDEstado, @IDPais, @Cp, @Numext, @Numint, @Referencias, @Telefono, @Telefono2, @Email, @Password, @Pregsect, @Ressect, @ClaveTipoUsuario, @Numlec)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        //insertCommand.Parameters.AddWithValue("@Cuenta", usuario.Cuenta);
                        //insertCommand.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                        //insertCommand.Parameters.AddWithValue("@IdCalle", usuario.IdCalle);
                        //insertCommand.Parameters.AddWithValue("@IDColonia", usuario.IDColonia);
                        //insertCommand.Parameters.AddWithValue("@IDComunidad", usuario.IDComunidad);
                        //insertCommand.Parameters.AddWithValue("@IDMunicipio", usuario.IDMunicipio);
                        //insertCommand.Parameters.AddWithValue("@IDEstado", usuario.IDEstado);
                        //insertCommand.Parameters.AddWithValue("@IDPais", usuario.IDPais);
                        //insertCommand.Parameters.AddWithValue("@Cp", usuario.Cp);
                        //insertCommand.Parameters.AddWithValue("@Numext", usuario.Numext);
                        //insertCommand.Parameters.AddWithValue("@Numint", usuario.Numint);
                        //insertCommand.Parameters.AddWithValue("@Referencias", usuario.Referencias);
                        //insertCommand.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                        //insertCommand.Parameters.AddWithValue("@Telefono2", usuario.Telefono2);
                        //insertCommand.Parameters.AddWithValue("@Email", usuario.Email);
                        //insertCommand.Parameters.AddWithValue("@Password", usuario.Password);
                        //insertCommand.Parameters.AddWithValue("@Pregsect", usuario.Pregsect);
                        //insertCommand.Parameters.AddWithValue("@Ressect", usuario.Ressect);
                        //insertCommand.Parameters.AddWithValue("@ClaveTipoUsuario", usuario.ClaveTipoUsuario);
                        //insertCommand.Parameters.AddWithValue("@Numlec", usuario.Numlec);

                        //await insertCommand.ExecuteNonQueryAsync();
                        //usuario.Idusuario = (int)insertCommand.LastInsertedId; // Obtiene el ID generado
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear usuario: {ex.Message}");
            }

            return usuario;
        }


        public async Task<Usuario> ActualizarUsuario(Usuario usuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE Usuario SET Cuenta = @Cuenta, Nombre = @Nombre, IdCalle = @IdCalle, IDColonia = @IDColonia, IDComunidad = @IDComunidad, IDMunicipio = @IDMunicipio, IDEstado = @IDEstado, IDPais = @IDPais, Cp = @Cp, Numext = @Numext, Numint = @Numint, Referencias = @Referencias, Telefono = @Telefono, Telefono2 = @Telefono2, Email = @Email, Password = @Password, Pregsect = @Pregsect, Ressect = @Ressect, ClaveTipoUsuario = @ClaveTipoUsuario, Numlec = @Numlec WHERE Idusuario = @Idusuario";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        //updateCommand.Parameters.AddWithValue("@Cuenta", usuario.Cuenta);
                        //updateCommand.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                        //updateCommand.Parameters.AddWithValue("@IdCalle", usuario.IdCalle);
                        //updateCommand.Parameters.AddWithValue("@IDColonia", usuario.IDColonia);
                        //updateCommand.Parameters.AddWithValue("@IDComunidad", usuario.IDComunidad);
                        //updateCommand.Parameters.AddWithValue("@IDMunicipio", usuario.IDMunicipio);
                        //updateCommand.Parameters.AddWithValue("@IDEstado", usuario.IDEstado);
                        //updateCommand.Parameters.AddWithValue("@IDPais", usuario.IDPais);
                        //updateCommand.Parameters.AddWithValue("@Cp", usuario.Cp);
                        //updateCommand.Parameters.AddWithValue("@Numext", usuario.Numext);
                        //updateCommand.Parameters.AddWithValue("@Numint", usuario.Numint);
                        //updateCommand.Parameters.AddWithValue("@Referencias", usuario.Referencias);
                        //updateCommand.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                        //updateCommand.Parameters.AddWithValue("@Telefono2", usuario.Telefono2);
                        //updateCommand.Parameters.AddWithValue("@Email", usuario.Email);
                        //updateCommand.Parameters.AddWithValue("@Password", usuario.Password);
                        //updateCommand.Parameters.AddWithValue("@Pregsect", usuario.Pregsect);
                        //updateCommand.Parameters.AddWithValue("@Ressect", usuario.Ressect);
                        //updateCommand.Parameters.AddWithValue("@ClaveTipoUsuario", usuario.ClaveTipoUsuario);
                        //updateCommand.Parameters.AddWithValue("@Numlec", usuario.Numlec);
                        // Aquí agregas los demás parámetros

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar usuario: {ex.Message}");
            }

            return usuario;
        }

        public async Task<bool> EliminarUsuario(int idUsuario)
        {
            bool eliminado = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM Usuario WHERE Idusuario = @IdUsuario";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@IdUsuario", idUsuario);
                        var result = await deleteCommand.ExecuteNonQueryAsync();
                        eliminado = result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar usuario: {ex.Message}");
            }

            return eliminado;
        }
    }
}
