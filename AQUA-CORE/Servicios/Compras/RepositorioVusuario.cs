using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AQUA_CORE.Models.Padron;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace AQUA_CORE.Servicios.Padron
{
    public interface IRepositorioUsuarios
    {
        Task<IEnumerable<VUsuario>> ObtenerListadoUsuarios();
        Task<VUsuario> ObtenerUsuarioPorCuenta(int cuenta);
    }

    public class RepositorioUsuarios : IRepositorioUsuarios
    {
        private readonly string connectionString;

        public RepositorioUsuarios(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<VUsuario>> ObtenerListadoUsuarios()
        {
            List<VUsuario> listado = new List<VUsuario>();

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
                            VUsuario usuario = new VUsuario
                            {
                                Cuenta = reader.GetInt32("Cuenta"),
                                Nombre = reader.GetString("Nombre"),
                                Catastral = reader.GetString("Catastral"),    
                                Comunidad = reader.GetString("Comunidad"),
                                Domicilio = reader.GetString("Domicilio"),
                                Giro = reader.GetString("Giro"),
                                Numext = reader.GetString("Numext"),
                                Numint = reader.GetString("Numint"),
                                Estadopredio = reader.GetString("Estadopredio"),
                                Cp = reader.GetString("Cp"),
                                Id_colonia = reader.GetString("Id_colonia"),
                                Colonia = reader.GetString("Colonia"),
                                Rfc = reader.GetString("Rfc"),
                                Municipio = reader.GetString("Municipio"),
                                Fechaalta = reader.GetDateTime("Fechaalta"),
                                Fecha_baja = reader.GetDateTime("Fecha_baja"),
                                Fechainst = reader.GetDateTime("Fechainst"),
                                Estado = reader.GetString("Estado"),
                                TipoUsu = reader.GetString("TipoUsu"),
                                Nodemedidor = reader.GetString("Nodemedidor"),
                                Marcamedidor = reader.GetString("Marcamedidor"),
                                Diammedidor = reader.GetString("Diammedidor"),
                                Sector = reader.GetString("Sector"),
                                Ruta = reader.GetString("Ruta"),
                                Telefono = reader.GetString("Telefono"),
                                Descripcion_cuota = reader.GetString("Descripcion_cuota"),
                                Descripcion = reader.GetString("Descripcion"),
                                NumLec = reader.GetString("NumLec"),
                                LecturaAct = reader.GetString("LecturaAct"),
                                Lote = reader.GetString("Lote"),
                                Manzana = reader.GetString("Manzana"),
                                Region = reader.GetString("Region"),
                                Id_comunidad = reader.GetString("Id_comunidad"),
                                Convenio = reader.GetString("Convenio"),
                                Mostrar = reader.GetString("Mostrar"),
                                Id_tipo_usuario = reader.GetString("Id_tipo_usuario"),
                                Tarifa = reader.GetString("Tarifa"),
                                Deudaagua = reader.GetString("Deudaagua"),
                                Deudaalcantarillado = reader.GetString("Deudaalcantarillado"),
                                Otros = reader.GetString("Otros"),
                                Recargos = reader.GetString("Recargos"),
                                Alcaconsumo = reader.GetString("Alcaconsumo"),
                                Credito = reader.GetString("Credito"),
                                Total = reader.GetDecimal("Total"),
                                CamMed = reader.GetString("CamMed"),
                                DirUbi = reader.GetString("DirUbi"),
                                DirFis = reader.GetString("DirFis"),
                                LecturaAnt = reader.GetString("LecturaAnt"),
                                Requeri = reader.GetString("Requeri")
                            };

                            listado.Add(usuario);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones (considera usar un sistema de logging)
                Console.WriteLine($"Error al Obtener Listado de Usuarios: {ex.Message}");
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

                    string selectQuery = "SELECT * FROM VUsuario WHERE Cuenta = @Usuario"; // Asegúrate de que el nombre de la tabla sea correcto

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Usuario", cuenta);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuario = new VUsuario
                                {
                                    Cuenta = reader.GetInt32("Cuenta"),
                                    Nombre = reader.GetString("Nombre"),
                                    Catastral = reader.GetString("Catastral"),
                                    Comunidad = reader.GetString("Comunidad"),
                                    Domicilio = reader.GetString("Domicilio"),
                                    Giro = reader.GetString("Giro"),
                                    Numext = reader.GetString("Numext"),
                                    Numint = reader.GetString("Numint"),
                                    Estadopredio = reader.GetString("Estadopredio"),
                                    Cp = reader.GetString("Cp"),
                                    Id_colonia = reader.GetString("Id_colonia"),
                                    Colonia = reader.GetString("Colonia"),
                                    Rfc = reader.GetString("Rfc"),
                                    Municipio = reader.GetString("Municipio"),
                                    Fechaalta = reader.GetDateTime("Fechaalta"),
                                    Fecha_baja = reader.GetDateTime("Fecha_baja"),
                                    Fechainst = reader.GetDateTime("Fechainst"),
                                    Estado = reader.GetString("Estado"),
                                    TipoUsu = reader.GetString("TipoUsu"),
                                    Nodemedidor = reader.GetString("Nodemedidor"),
                                    Marcamedidor = reader.GetString("Marcamedidor"),
                                    Diammedidor = reader.GetString("Diammedidor"),
                                    Sector = reader.GetString("Sector"),
                                    Ruta = reader.GetString("Ruta"),
                                    Telefono = reader.GetString("Telefono"),
                                    Descripcion_cuota = reader.GetString("Descripcion_cuota"),
                                    Descripcion = reader.GetString("Descripcion"),
                                    NumLec = reader.GetString("NumLec"),
                                    LecturaAct = reader.GetString("LecturaAct"),
                                    Lote = reader.GetString("Lote"),
                                    Manzana = reader.GetString("Manzana"),
                                    Region = reader.GetString("Region"),
                                    Id_comunidad = reader.GetString("Id_comunidad"),
                                    Convenio = reader.GetString("Convenio"),
                                    Mostrar = reader.GetString("Mostrar"),
                                    Id_tipo_usuario = reader.GetString("Id_tipo_usuario"),
                                    Tarifa = reader.GetString("Tarifa"),
                                    Deudaagua = reader.GetString("Deudaagua"),
                                    Deudaalcantarillado = reader.GetString("Deudaalcantarillado"),
                                    Otros = reader.GetString("Otros"),
                                    Recargos = reader.GetString("Recargos"),
                                    Alcaconsumo = reader.GetString("Alcaconsumo"),
                                    Credito = reader.GetString("Credito"),
                                    Total = reader.GetDecimal("Total"),
                                    CamMed = reader.GetString("CamMed"),
                                    DirUbi = reader.GetString("DirUbi"),
                                    DirFis = reader.GetString("DirFis"),
                                    LecturaAnt = reader.GetString("LecturaAnt"),
                                    Requeri = reader.GetString("Requeri")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones (considera usar un sistema de logging)
                Console.WriteLine($"Error al Obtener Usuario por Cuenta: {ex.Message}");
            }

            return usuario;
        }
    }
}
