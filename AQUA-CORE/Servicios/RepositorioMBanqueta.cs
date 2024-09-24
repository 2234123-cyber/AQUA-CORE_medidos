using AQUA_CORE.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioBanqueta
    {
        Task CrearAsync(MBanqueta objBanqueta);
        Task<IEnumerable<MBanqueta>> ObtenerListado();
        Task<MBanqueta> ObtenerDetalleAsync(int idBanqueta);
        Task ModificarAsync(MBanqueta objBanqueta);
        Task EliminarAsync(int idBanqueta);
        Task<IEnumerable<SelectListItem>> ObtenerComboMaterialesAsync(int id);
    }

    public class RepositorioMBanqueta : IRepositorioBanqueta
    {
        private readonly string connectionString;

        public RepositorioMBanqueta(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(MBanqueta objBanqueta)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO materialbanqueta (material) VALUES (@Material)";
                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@Material", objBanqueta.material);
                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<MBanqueta>> ObtenerListado()
        {
            List<MBanqueta> listado = new List<MBanqueta>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string selectQuery = "SELECT * FROM materialbanqueta";
                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            MBanqueta objBanqueta = new MBanqueta
                            {
                                id_materialbanqueta = (int)reader["id_materialbanqueta"],
                                material = (string)reader["material"]
                            };
                            listado.Add(objBanqueta);
                        }
                    }
                }
            }

            return listado;
        }

        public async Task<MBanqueta> ObtenerDetalleAsync(int idBanqueta)
        {
            MBanqueta banquetaDetalle = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string selectQuery = "SELECT * FROM materialbanqueta WHERE id_materialbanqueta = @Id";
                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    selectCommand.Parameters.AddWithValue("@Id", idBanqueta);

                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            banquetaDetalle = new MBanqueta
                            {
                                id_materialbanqueta = (int)reader["id_materialbanqueta"],
                                material = (string)reader["material"]
                            };
                        }
                    }
                }
            }

            return banquetaDetalle;
        }

        public async Task ModificarAsync(MBanqueta objBanqueta)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = "UPDATE materialbanqueta SET material = @Material WHERE id_materialbanqueta = @Id";
                using (var updateCommand = new MySqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@Id", objBanqueta.id_materialbanqueta);
                    updateCommand.Parameters.AddWithValue("@Material", objBanqueta.material);
                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task EliminarAsync(int idBanqueta)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string deleteQuery = "DELETE FROM materialbanqueta WHERE id_materialbanqueta = @Id";
                using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                {
                    deleteCommand.Parameters.AddWithValue("@Id", idBanqueta);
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

                string selectQuery = "SELECT * FROM materialbanqueta";
                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            SelectListItem option = new SelectListItem
                            {
                                Value = reader["id_materialbanqueta"].ToString(),
                                Text = (string)reader["material"],
                                Selected = (int)reader["id_materialbanqueta"] == id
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
