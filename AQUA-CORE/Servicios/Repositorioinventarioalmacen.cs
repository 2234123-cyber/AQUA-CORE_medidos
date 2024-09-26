using AQUA_CORE.Models;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;

namespace AQUA_CORE.Servicios.Inventario
{
    public interface IRepositorioInventario
    {
        Task<IEnumerable<InventarioAlmacen>> ObtenerListado();
        Task<InventarioAlmacen> ObtenerPorId(int id);
        Task Agregar(InventarioAlmacen inventario);
        Task Actualizar(InventarioAlmacen inventario);
        Task Eliminar(int id);
    }

    public class RepositorioInventario : IRepositorioInventario
    {
        private readonly string connectionString;

        public RepositorioInventario(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<InventarioAlmacen>> ObtenerListado()
        {
            List<InventarioAlmacen> listado = new List<InventarioAlmacen>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM inventarioalmacen"; 

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                InventarioAlmacen objInventario = new InventarioAlmacen
                                {
                                    Id = (int)reader["id"],
                                    IdArticulo = (int)reader["id_Articulo"],
                                    IdAlmacen = (int)reader["id_Almacen"],
                                    Existencia = (decimal)reader["Existencia"],
                                    PorLlegar = (decimal)reader["Por_llegar"],
                                    Apartado = (decimal)reader["Apartado"],
                                    Disponible = (decimal)reader["Disponible"]
                                };

                                listado.Add(objInventario);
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

        public async Task<InventarioAlmacen> ObtenerPorId(int id)
        {
            InventarioAlmacen inventario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM inventarioalmacen WHERE id = @inventarioalmacen"; 

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", id);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                inventario = new InventarioAlmacen
                                {
                                    Id = (int)reader["id"],
                                    IdArticulo = (int)reader["id_Articulo"],
                                    IdAlmacen = (int)reader["id_Almacen"],
                                    Existencia = (decimal)reader["Existencia"],
                                    PorLlegar = (decimal)reader["Por_llegar"],
                                    Apartado = (decimal)reader["Apartado"],
                                    Disponible = (decimal)reader["Disponible"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Obtener por ID: {ex.Message}");
            }

            return inventario;
        }

        public async Task Agregar(InventarioAlmacen inventario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string insertQuery = "INSERT INTO inventarioalmacen (id_Articulo, id_Almacen, Existencia, Por_llegar, Apartado, Disponible) VALUES (@idArticulo, @idAlmacen, @existencia, @porLlegar, @apartado, @disponible)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@idArticulo", inventario.IdArticulo);
                        insertCommand.Parameters.AddWithValue("@idAlmacen", inventario.IdAlmacen);
                        insertCommand.Parameters.AddWithValue("@existencia", inventario.Existencia);
                        insertCommand.Parameters.AddWithValue("@porLlegar", inventario.PorLlegar);
                        insertCommand.Parameters.AddWithValue("@apartado", inventario.Apartado);
                        insertCommand.Parameters.AddWithValue("@disponible", inventario.Disponible);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Agregar: {ex.Message}");
            }
        }

        public async Task Actualizar(InventarioAlmacen inventario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE inventarioalmacen SET id_Articulo = @idArticulo, id_Almacen = @idAlmacen, Existencia = @existencia, Por_llegar = @porLlegar, Apartado = @apartado, Disponible = @disponible WHERE id = @id";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@id", inventario.Id);
                        updateCommand.Parameters.AddWithValue("@idArticulo", inventario.IdArticulo);
                        updateCommand.Parameters.AddWithValue("@idAlmacen", inventario.IdAlmacen);
                        updateCommand.Parameters.AddWithValue("@existencia", inventario.Existencia);
                        updateCommand.Parameters.AddWithValue("@porLlegar", inventario.PorLlegar);
                        updateCommand.Parameters.AddWithValue("@apartado", inventario.Apartado);
                        updateCommand.Parameters.AddWithValue("@disponible", inventario.Disponible);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Actualizar: {ex.Message}");
            }
        }

        public async Task Eliminar(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string deleteQuery = "DELETE FROM inventarioalmacen WHERE id = @id";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@id", id);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Eliminar: {ex.Message}");
            }
        }
    }
}
