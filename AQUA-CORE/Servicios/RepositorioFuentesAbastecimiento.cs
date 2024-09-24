using AQUA_CORE.Models;
using MySqlConnector;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioFuentesAbastecimiento
    {
        Task CrearAsync(FuentesAbastecimiento objFuentesAbastecimiento);
        Task<IEnumerable<FuentesAbastecimiento>> ObtenerListado();

        Task<IEnumerable<SelectListItem>> getcombo(int id);
        Task ModificarAsync(FuentesAbastecimiento objFuentesAbastecimiento);
        Task<FuentesAbastecimiento> ObtenerDetalleAsync(string idFuentesAbastecimiento);
        Task EliminarAsync(string id);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();


    }

    public class RepositorioFuentesAbastecimiento : IRepositorioFuentesAbastecimiento
    {
        private readonly string connectionString;

        public RepositorioFuentesAbastecimiento(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        //Método ObtenerListado
        public async Task<IEnumerable<FuentesAbastecimiento>> ObtenerListado()
        {
            List<FuentesAbastecimiento> listado = new List<FuentesAbastecimiento>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM fuentesabastecimiento";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                FuentesAbastecimiento objFuentesAbastecimiento = new FuentesAbastecimiento
                                {
                                    id_fuente = (string)reader["id_fuente"],
                                    NombreFuenteAbastecimiento = (string)reader["NombreFuenteAbastecimiento"],
                                    MetrosCubicos = Convert.ToInt32(reader["MetrosCubicos"]),
                                   


                                };

                                listado.Add(objFuentesAbastecimiento);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de fuentes: {ex.Message}");
            }

            return listado;

            //create
        }
        public async Task<IEnumerable<SelectListItem>> getcombo(int id)
        {
            List<SelectListItem> listado = new List<SelectListItem>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  order by "; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem();
                                bool sel = false;

                                if (reader["id_fuente"].ToString() == id.ToString())
                                {
                                    sel = true;
                                }

                                // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                option.Value = (string)reader["id_fuente"];
                                option.Text = (string)reader["Descripcion"];
                                option.Selected = sel;



                                listado.Add(option);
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
        public async Task CrearAsync(FuentesAbastecimiento objFuentesAbastecimiento)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO fuentesabastecimiento (id_fuente, NombreFuenteAbastecimiento, MetrosCubicos) " +
                                         "VALUES (@id_fuente, @NombreFuenteAbastecimiento, @MetrosCubicos)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@id_fuente", objFuentesAbastecimiento.id_fuente);
                        insertCommand.Parameters.AddWithValue("@NombreFuenteAbastecimiento", objFuentesAbastecimiento.NombreFuenteAbastecimiento);
                        insertCommand.Parameters.AddWithValue("@MetrosCubicos", objFuentesAbastecimiento.MetrosCubicos);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear fuente: {ex.Message}");
            }
        }

        public async Task ModificarAsync(FuentesAbastecimiento objFuentesAbastecimiento)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Corrección: Actualiza solo los campos que existen en la tabla FuentesAbastecimiento
                    string updateQuery = "UPDATE fuentesabastecimiento SET NombreFuenteAbastecimiento = @NombreFuenteAbastecimiento, MetrosCubicos = @MetrosCubicos WHERE id_fuente = @id_fuente";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@id_fuente", objFuentesAbastecimiento.id_fuente);
                        updateCommand.Parameters.AddWithValue("@NombreFuenteAbastecimiento", objFuentesAbastecimiento.NombreFuenteAbastecimiento);
                        updateCommand.Parameters.AddWithValue("@MetrosCubicos", objFuentesAbastecimiento.MetrosCubicos); // No es necesario convertir a string aquí

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar fuente: {ex.Message}");
            }
        }




        public async Task EliminarAsync(string idFuentesAbastecimiento)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM fuentesabastecimiento WHERE id_fuente = @Id";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Id", idFuentesAbastecimiento);

                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar fuente: {ex.Message}");
            }
        }



        public async Task<FuentesAbastecimiento> ObtenerDetalleAsync(string idFuentesAbastecimiento)
        {
            FuentesAbastecimiento fuenteDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM fuentesabastecimiento WHERE id_fuente = @Id";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Id", idFuentesAbastecimiento);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                fuenteDetalle = new FuentesAbastecimiento
                                {
                                    id_fuente = (string)reader["id_fuente"],
                                    NombreFuenteAbastecimiento = (string)reader["NombreFuenteAbastecimiento"],
                                    MetrosCubicos = Convert.ToInt32(reader["MetrosCubicos"]), 

                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de fuente: {ex.Message}");
            }

            return fuenteDetalle;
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

                    string selectQuery = "SELECT Nombre_Empresa FROM empresa";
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










