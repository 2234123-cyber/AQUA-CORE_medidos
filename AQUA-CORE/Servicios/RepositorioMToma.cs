using AQUA_CORE.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioToma
    {
        Task CrearAsync(MToma objToma);
        Task<IEnumerable<MToma>> ObtenerListado();
        Task<MToma> ObtenerDetalleAsync(int idToma);
        Task ModificarAsync(MToma objToma);
        Task EliminarAsync(int idToma);
        Task<IEnumerable<SelectListItem>> ObtenerComboMaterialesAsync(int id);
    }

    public class RepositorioMToma : IRepositorioToma
    {
        private readonly string connectionString;

        public RepositorioMToma(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(MToma objToma)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO materialtoma (material) VALUES (@Material)";
                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@Material", objToma.material);
                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<MToma>> ObtenerListado()
        {
            List<MToma> listado = new List<MToma>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string selectQuery = "SELECT * FROM materialtoma";
                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            MToma objToma = new MToma
                            {
                                id_materialtoma = (int)reader["id_materialtoma"],
                                material = (string)reader["material"]
                            };
                            listado.Add(objToma);
                        }
                    }
                }
            }

            return listado;
        }

        public async Task<MToma> ObtenerDetalleAsync(int idToma)
        {
            MToma tomaDetalle = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string selectQuery = "SELECT * FROM materialtoma WHERE id_materialtoma = @Id";
                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    selectCommand.Parameters.AddWithValue("@Id", idToma);

                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            tomaDetalle = new MToma
                            {
                                id_materialtoma = (int)reader["id_materialtoma"],
                                material = (string)reader["material"]
                            };
                        }
                    }
                }
            }

            return tomaDetalle;
        }

        public async Task ModificarAsync(MToma objToma)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = "UPDATE materialtoma SET material = @Material WHERE id_materialtoma = @Id";
                using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@Id", objToma.id_materialtoma);
                    updateCommand.Parameters.AddWithValue("@Material", objToma.material);
                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task EliminarAsync(int idToma)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string deleteQuery = "DELETE FROM materialtoma WHERE id_materialtoma = @Id";
                using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                {
                    deleteCommand.Parameters.AddWithValue("@Id", idToma);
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

                string selectQuery = "SELECT * FROM materialtoma";
                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            SelectListItem option = new SelectListItem
                            {
                                Value = reader["id_materialtoma"].ToString(),
                                Text = (string)reader["material"],
                                Selected = (int)reader["id_materialtoma"] == id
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
