using AQUA_CORE.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioMCalle
    {
        Task CrearAsync(MCalle objCalle);
        Task<IEnumerable<MCalle>> ObtenerListado();
        Task<MCalle> ObtenerDetalleAsync(int idCalle);
        Task ModificarAsync(MCalle objCalle);
        Task EliminarAsync(int idCalle);
        Task<IEnumerable<SelectListItem>> ObtenerComboMaterialesAsync(int id);
    }

    public class RepositorioMCalle : IRepositorioMCalle
    {
        private readonly string connectionString;

        public RepositorioMCalle(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(MCalle objCalle)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO materialcalle (material) VALUES (@Material)";
                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@Material", objCalle.material);
                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<MCalle>> ObtenerListado()
        {
            List<MCalle> listado = new List<MCalle>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string selectQuery = "SELECT * FROM materialcalle";
                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            MCalle objCalle = new MCalle
                            {
                                id_materialcalle = (int)reader["id_materialcalle"],
                                material = (string)reader["material"]
                            };
                            listado.Add(objCalle);
                        }
                    }
                }
            }

            return listado;
        }

        public async Task<MCalle> ObtenerDetalleAsync(int idCalle)
        {
            MCalle calleDetalle = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string selectQuery = "SELECT * FROM materialcalle WHERE id_materialcalle = @Id";
                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    selectCommand.Parameters.AddWithValue("@Id", idCalle);

                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            calleDetalle = new MCalle
                            {
                                id_materialcalle = (int)reader["id_materialcalle"],
                                material = (string)reader["material"]
                            };
                        }
                    }
                }
            }

            return calleDetalle;
        }

        public async Task ModificarAsync(MCalle objCalle)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = "UPDATE materialcalle SET material = @Material WHERE id_materialcalle = @Id";
                using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@Id", objCalle.id_materialcalle);
                    updateCommand.Parameters.AddWithValue("@Material", objCalle.material);
                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task EliminarAsync(int idCalle)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string deleteQuery = "DELETE FROM materialcalle WHERE id_materialcalle = @Id";
                using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                {
                    deleteCommand.Parameters.AddWithValue("@Id", idCalle);
                    await deleteCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerComboMaterialesAsync(int id)
        {
            List<SelectListItem> listado = new List<SelectListItem>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string selectQuery = "SELECT * FROM materialcalle";
                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            SelectListItem option = new SelectListItem
                            {
                                Value = reader["id_materialcalle"].ToString(),
                                Text = (string)reader["material"],
                                Selected = (int)reader["id_materialcalle"] == id
                            };
                            listado.Add(option);
                        }
                    }
                }
            }

            return listado;
        }
    }
}