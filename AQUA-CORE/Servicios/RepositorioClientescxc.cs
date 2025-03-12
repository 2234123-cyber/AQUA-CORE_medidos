
using MySqlConnector;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using AQUA_CORE.Models;
using AQUA_CORE.Models.Clientes;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Repositories
{
    public interface IRepositorioClientesCxc
    {
        Task CrearAsync(ClientesCxc cliente);
        Task<IEnumerable<ClientesCxc>> ObtenerListadoAsync();
        Task<ClientesCxc> ObtenerDetalleAsync(int idCliente);
        Task ModificarAsync(ClientesCxc cliente);
        Task EliminarAsync(int idCliente);
    }

    public class RepositorioClientesCxc : IRepositorioClientesCxc
    {
        private readonly string connectionString;

        public RepositorioClientesCxc(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<ClientesCxc>> ObtenerListadoAsync()
        {
            List<ClientesCxc> listado = new List<ClientesCxc>();
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM clientescxc ORDER BY IDCliente";
                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                listado.Add(new ClientesCxc
                                {
                                    IDCliente = (int)reader["IDCliente"],
                                    IdConceptos = (string)reader["IdConceptos"],
                                    Subtotal = (decimal)reader["Subtotal"], // Corrección de tipo
                                    IVA = (decimal)reader["IVA"], // Corrección de tipo
                                    Total = (decimal)reader["Total"] // Corrección de tipo
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado: {ex.Message}");
            }
            return listado;
        }

        public async Task CrearAsync(ClientesCxc cliente)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string insertQuery = "INSERT INTO clientescxc (IdConceptos, Subtotal, IVA, Total) VALUES (@IdConceptos, @Subtotal, @IVA, @Total)";
                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@IdConceptos", cliente.IdConceptos);
                    insertCommand.Parameters.AddWithValue("@Subtotal", cliente.Subtotal);
                    insertCommand.Parameters.AddWithValue("@IVA", cliente.IVA);
                    insertCommand.Parameters.AddWithValue("@Total", cliente.Total);
                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<ClientesCxc> ObtenerDetalleAsync(int idCliente)
        {
            ClientesCxc cliente = null;
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM clientescxc WHERE IDCliente = @IDCliente";
                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDCliente", idCliente);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                cliente = new ClientesCxc
                                {
                                    IDCliente = (int)reader["IDCliente"],
                                    IdConceptos = (string)reader["IdConceptos"],
                                    Subtotal = (decimal)reader["Subtotal"], // Corrección de tipo
                                    IVA = (decimal)reader["IVA"], // Corrección de tipo
                                    Total = (decimal)reader["Total"] // Corrección de tipo
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle: {ex.Message}");
            }
            return cliente;
        }

        public async Task ModificarAsync(ClientesCxc cliente)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE clientescxc SET IdConceptos = @IdConceptos, Subtotal = @Subtotal, IVA = @IVA, Total = @Total WHERE IDCliente = @IDCliente";
                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDCliente", cliente.IDCliente);
                        updateCommand.Parameters.AddWithValue("@IdConceptos", cliente.IdConceptos);
                        updateCommand.Parameters.AddWithValue("@Subtotal", cliente.Subtotal);
                        updateCommand.Parameters.AddWithValue("@IVA", cliente.IVA);
                        updateCommand.Parameters.AddWithValue("@Total", cliente.Total);
                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar cliente: {ex.Message}");
            }
        }

        public async Task EliminarAsync(int idCliente)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string deleteQuery = "DELETE FROM clientescxc WHERE IDCliente = @IDCliente";
                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@IDCliente", idCliente);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar cliente: {ex.Message}");
            }
        }


      
    }
}
