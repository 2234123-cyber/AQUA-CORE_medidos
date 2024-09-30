using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;
using AQUA_CORE.Models.ordenes;

namespace AQUA_CORE.Repositories
{
    public class ConceptosOrdenesServicioRepository
    {
        private readonly string connectionString;

        public ConceptosOrdenesServicioRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public async Task<conceptos_ordenesservicio> ObtenerConceptoPorIdAsync(int id)
        {
            conceptos_ordenesservicio concepto = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM conceptos_ordenes_servicio WHERE ID = @ID";
                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", id);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                concepto = new conceptos_ordenesservicio
                                {
                                    ID = (int)reader["ID"],
                                    Descripcion = reader["Descripcion"] as string,
                                    IDDepartamento = (int)reader["IDDepartamento"],
                                    IDDireccion = (int)reader["IDDireccion"],
                                    Dias_normal = (int)reader["Dias_normal"],
                                    Dias_urgue = (int)reader["Dias_urgue"],
                                    EN_WEB = (int)reader["EN_WEB"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle del concepto: {ex.Message}");
            }

            return concepto;
        }

        public async Task EliminarAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM conceptos_ordenes_servicio WHERE ID = @ID";
                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ID", id);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar concepto: {ex.Message}");
            }
        }

        public async Task<IEnumerable<conceptos_ordenesservicio>> ObtenerListadoAsync()
        {
            List<conceptos_ordenesservicio> listado = new List<conceptos_ordenesservicio>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM conceptos_ordenes_servicio ORDER BY Descripcion";
                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var concepto = new conceptos_ordenesservicio
                                {
                                    ID = (int)reader["ID"],
                                    Descripcion = reader["Descripcion"] as string,
                                    IDDepartamento = (int)reader["IDDepartamento"],
                                    IDDireccion = (int)reader["IDDireccion"],
                                    Dias_normal = (int)reader["Dias_normal"],
                                    Dias_urgue = (int)reader["Dias_urgue"],
                                    EN_WEB = (int)reader["EN_WEB"]
                                };

                                listado.Add(concepto);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de conceptos: {ex.Message}");
            }

            return listado;
        }

        public async Task<bool> CrearAsync(conceptos_ordenesservicio objConcepto)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO conceptos_ordenes_servicio (Descripcion, IDDepartamento, IDDireccion, Dias_normal, Dias_urgue, EN_WEB) VALUES (@Descripcion, @IDDepartamento, @IDDireccion, @Dias_normal, @Dias_urgue, @EN_WEB)";
                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Descripcion", objConcepto.Descripcion);
                        insertCommand.Parameters.AddWithValue("@IDDepartamento", objConcepto.IDDepartamento);
                        insertCommand.Parameters.AddWithValue("@IDDireccion", objConcepto.IDDireccion);
                        insertCommand.Parameters.AddWithValue("@Dias_normal", objConcepto.Dias_normal);
                        insertCommand.Parameters.AddWithValue("@Dias_urgue", objConcepto.Dias_urgue);
                        insertCommand.Parameters.AddWithValue("@EN_WEB", objConcepto.EN_WEB);

                        await insertCommand.ExecuteNonQueryAsync();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear concepto: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ModificarAsync(conceptos_ordenesservicio objConcepto)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE conceptos_ordenes_servicio SET Descripcion = @Descripcion, IDDepartamento = @IDDepartamento, IDDireccion = @IDDireccion, Dias_normal = @Dias_normal, Dias_urgue = @Dias_urgue, EN_WEB = @EN_WEB WHERE ID = @ID";
                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@ID", objConcepto.ID);
                        updateCommand.Parameters.AddWithValue("@Descripcion", objConcepto.Descripcion);
                        updateCommand.Parameters.AddWithValue("@IDDepartamento", objConcepto.IDDepartamento);
                        updateCommand.Parameters.AddWithValue("@IDDireccion", objConcepto.IDDireccion);
                        updateCommand.Parameters.AddWithValue("@Dias_normal", objConcepto.Dias_normal);
                        updateCommand.Parameters.AddWithValue("@Dias_urgue", objConcepto.Dias_urgue);
                        updateCommand.Parameters.AddWithValue("@EN_WEB", objConcepto.EN_WEB);

                        await updateCommand.ExecuteNonQueryAsync();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar concepto: {ex.Message}");
                return false;
            }
        }
    }
}
