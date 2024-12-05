using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AQUA_CORE.Models;
using AQUA_CORE.Models.Padron;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioComposicion
    {
      //  Task<List<composicioncolonia>> ObtenerTodas(string colonia);
       // Task<composicioncolonia> ObtenerPorId(int id);
       // Task Crear(composicioncolonia composicion);
        //Task Editar(composicioncolonia composicion);
       // Task Eliminar(int id);

        Task<IEnumerable<composicioncomunidad>> ObtenerListadoXcomunidad();

        Task<IEnumerable<composiciondiametro>> ListadoXDiametro();

        Task<IEnumerable<Composiciontarifa>> ObtenerListadoportarifa();

    }

    public class RepositorioComposicion : IRepositorioComposicion
    {

        private readonly string connectionString;

        public RepositorioComposicion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }
        //  public async Task<List<composicioncolonia>> ObtenerTodas(string colonia)
        //{
        //      return await _context.Set<composicioncolonia>().ToListAsync();
        //  }

        //   public async Task<composicioncolonia> ObtenerPorId(int id)
        //  {
        //    return await _context.Set<composicioncolonia>()
        //.FirstOrDefaultAsync(c => c.IDColonia == id);
        //  }

        //  public async Task Crear(composicioncolonia composicion)
        // {
        //  _context.Set<composicioncolonia>().Add(composicion);
        // await _context.SaveChangesAsync();
        // }

        //  public async Task Editar(composicioncolonia composicion)
        // {
        //    _context.Set<composicioncolonia>().Update(composicion);
        //   await _context.SaveChangesAsync();
        //}

        //public async Task Eliminar(int id)
        //   {
        //   var composicion = await ObtenerPorId(id);
        //  if (composicion != null)
        // {
        //   _context.Set<composicioncolonia>().Remove(composicion);
        //  await _context.SaveChangesAsync();
        // }
        // }

        public async Task<IEnumerable<composicioncomunidad>> ObtenerListadoXcomunidad()
        {
            List<composicioncomunidad> listado = new List<composicioncomunidad>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM composicioncomunidad";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var objUsuario = new composicioncomunidad
                                {
                                    IDComunidad = (int)reader["IDComunidad"],
                                    Comunidad = (string)reader["Comunidad"],
                                   
                                    Cuantos = (long)reader["Cuantos"]

                                };
                                listado.Add(objUsuario);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de usuarios: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<Composiciontarifa>> ObtenerListadoportarifa()
        {
            List<Composiciontarifa> listado = new List<Composiciontarifa>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM Composiciontarifa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var objUsuario = new Composiciontarifa
                                {
                                    IDTarifa = (int)reader["IDTarifa"],
                                    Tarifa = (string)reader["Tarifa"],

                                    Cuantos = (long)reader["Cuantos"]

                                };
                                listado.Add(objUsuario);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de usuarios: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<composiciondiametro>> ListadoXDiametro()
        {
            List<composiciondiametro> listado = new List<composiciondiametro>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM composiciondiametro";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var objUsuario = new composiciondiametro
                                {
                                    ID_Diametro = (int)reader["ID_Diametro"],
                                    Diametro = (string)reader["Diametro"],

                                    Cuantos = (long)reader["Cuantos"]

                                };
                                listado.Add(objUsuario);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de usuarios: {ex.Message}");
            }

            return listado;
        }


    }
}


