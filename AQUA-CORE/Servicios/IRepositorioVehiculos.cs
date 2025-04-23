using AQUA_CORE.Models;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioVehiculos
    {
        Task<IEnumerable<Vehiculos>> ObtenerListado();

        Task<IEnumerable<SelectListItem>> ObtenerVehiculosSelectListAsync(int? idSeleccionado = null);
        Task<Vehiculos> ObtenerPorIdAsync(int idVehiculo);
        Task CrearAsync(Vehiculos vehiculo);
        Task ActualizarAsync(Vehiculos vehiculo);
        Task EliminarAsync(int id);
    }

    public class RepositorioVehiculos : IRepositorioVehiculos
    {
        private readonly string connectionString;

        public RepositorioVehiculos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        // Obtener todos los vehículos
        public async Task<IEnumerable<Vehiculos>> ObtenerListado()
        {
            List<Vehiculos> listado = new List<Vehiculos>();

            try
            {
                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM parque_vehicular"; // Asegúrate de que 'parque_veicular' es el nombre correcto de la tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Vehiculos vehiculo = new Vehiculos
                                {
                                    Id = reader.GetInt32("Id"),
                                    descripcion = reader.GetString("Descripcion"),
                                    no_de_placa = reader.GetString("No_De_Placa"),
                                    no_motor = reader.GetString("No_Motor"),
                                    marca = reader.GetString("Marca"),
                                    modelo = reader.GetString("Modelo"),
                                    color = reader.GetString("Color"),
                                    no_de_cilindros = reader.GetInt32("No_De_Cilindros"),
                                    rendimiento = reader.GetString("Rendimiento"),
                                    tipo = reader.GetString("Tipo"),
                                    no_de_inventario = reader.GetString("No_De_Inventario"),
                                    area_de_ascripcion = reader.GetString("Area_De_Ascripcion"),
                                    no_de_serie = reader.GetString("No_De_Serie"),
                                    tipo_de_combustible = reader.GetString("Tipo_De_Combustible"),
                                    fecha_de_alta = reader.GetString("Fecha_De_Alta"),
                                    fecha_de_baja = reader.GetString("Fecha_De_Baja"),
                                };
                                listado.Add(vehiculo);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de vehículos: {ex.Message}");
            }

            return listado;
        }


        public async Task<IEnumerable<SelectListItem>> ObtenerVehiculosSelectListAsync(int? idSeleccionado = null)
        {
            var listado = new List<SelectListItem>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string query = "SELECT Id, Descripcion FROM parque_vehicular ORDER BY Descripcion";

                    using (var command = new MySqlCommand(query, connection))
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var item = new SelectListItem
                            {
                                Value = reader["Id"].ToString(),
                                Text = reader["Descripcion"].ToString(),
                                Selected = idSeleccionado.HasValue && reader["Id"].ToString() == idSeleccionado.Value.ToString()
                            };

                            listado.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener vehículos para select: {ex.Message}");
            }

            return listado;
        }

        // Obtener un vehículo por su ID
        public async Task<Vehiculos> ObtenerPorIdAsync(int idVehiculo)
        {
            Vehiculos vehiculo = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM parque_vehicular WHERE Id = @Id";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Id", idVehiculo);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                vehiculo = new Vehiculos
                                {
                                    Id = reader.GetInt32("Id"),
                                    descripcion = reader.GetString("Descripcion"),
                                    no_de_placa = reader.GetString("No_De_Placa"),
                                    no_motor = reader.GetString("No_Motor"),
                                    marca = reader.GetString("Marca"),
                                    modelo = reader.GetString("Modelo"),
                                    color = reader.GetString("Color"),
                                    no_de_cilindros = reader.GetInt32("No_De_Cilindros"),
                                    rendimiento = reader.GetString("Rendimiento"),
                                    tipo = reader.GetString("Tipo"),
                                    no_de_inventario = reader.GetString("No_De_Inventario"),
                                    area_de_ascripcion = reader.GetString("Area_De_Ascripcion"),
                                    no_de_serie = reader.GetString("No_De_Serie"),
                                    tipo_de_combustible = reader.GetString("Tipo_De_Combustible"),
                                    fecha_de_alta = reader.GetString("Fecha_De_Alta"),
                                    fecha_de_baja = reader.GetString("Fecha_De_Baja"),
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle del vehículo: {ex.Message}");
            }

            return vehiculo;
        }
        public async Task CrearAsync(Vehiculos vehiculo)
        {
            try
            {
                // Validación básica
                if (string.IsNullOrEmpty(vehiculo.no_de_placa) || string.IsNullOrEmpty(vehiculo.marca))
                {
                    throw new ArgumentException("El número de placa y la marca son obligatorios.");
                }

                if (vehiculo.fecha_de_alta == null || vehiculo.fecha_de_baja == null)
                {
                    throw new ArgumentException("Las fechas de alta y baja son obligatorias.");
                }

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = @"
                INSERT INTO parque_vehicular 
                (descripcion, no_de_placa, no_motor, marca, modelo, color, no_de_cilindros, rendimiento, tipo, no_de_inventario, area_de_ascripcion, no_de_serie, tipo_de_combustible, fecha_de_alta, fecha_de_baja)
                VALUES 
                (@descripcion, @no_de_placa, @no_motor, @marca, @modelo, @color, @no_de_cilindros, @rendimiento, @tipo, @no_de_inventario, @area_de_ascripcion, @no_de_serie, @tipo_de_combustible, @fecha_de_alta, @fecha_de_baja)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@descripcion", vehiculo.descripcion);
                        insertCommand.Parameters.AddWithValue("@no_de_placa", vehiculo.no_de_placa);
                        insertCommand.Parameters.AddWithValue("@no_motor", vehiculo.no_motor);
                        insertCommand.Parameters.AddWithValue("@marca", vehiculo.marca);
                        insertCommand.Parameters.AddWithValue("@modelo", vehiculo.modelo);
                        insertCommand.Parameters.AddWithValue("@color", vehiculo.color);
                        insertCommand.Parameters.AddWithValue("@no_de_cilindros", vehiculo.no_de_cilindros);
                        insertCommand.Parameters.AddWithValue("@rendimiento", vehiculo.rendimiento);
                        insertCommand.Parameters.AddWithValue("@tipo", vehiculo.tipo);
                        insertCommand.Parameters.AddWithValue("@no_de_inventario", vehiculo.no_de_inventario);
                        insertCommand.Parameters.AddWithValue("@area_de_ascripcion", vehiculo.area_de_ascripcion);
                        insertCommand.Parameters.AddWithValue("@no_de_serie", vehiculo.no_de_serie);
                        insertCommand.Parameters.AddWithValue("@tipo_de_combustible", vehiculo.tipo_de_combustible);
                        insertCommand.Parameters.AddWithValue("@fecha_de_alta", vehiculo.fecha_de_alta);
                        insertCommand.Parameters.AddWithValue("@fecha_de_baja", vehiculo.fecha_de_baja);

                        // Ejecutar la consulta asíncrona
                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Lanzar excepción con mensaje claro
                throw new Exception("Error en la validación: " + ex.Message);
            }
            catch (Exception ex)
            {
                // Lanzar excepción genérica
                throw new Exception("Error al crear el vehículo: " + ex.Message);
            }
        }




        // Actualizar un vehículo existente
        public async Task ActualizarAsync(Vehiculos vehiculo)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"
                    UPDATE parque_vehicular
                    SET descripcion = @Descripcion,
                        no_de_placa = @No_De_Placa,
                        no_motor = @No_Motor,
                        marca = @Marca,
                        modelo = @Modelo,
                        color = @Color,
                        no_de_cilindros = @No_De_Cilindros,
                        rendimiento = @Rendimiento,
                        tipo = @Tipo,
                        no_de_inventario = @No_de_Inventario,
                        area_de_ascripcion = @Area_De_Ascripcion,
                        no_de_serie = @No_De_Serie,
                        tipo_de_combustible = @Tipo_De_Combustible,
                        fecha_de_alta = @Fecha_De_Alta,
                        fecha_de_baja = @Fecha_De_Baja
                    WHERE Id = @Id";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Descripcion", vehiculo.descripcion);
                        updateCommand.Parameters.AddWithValue("@No_De_Placa", vehiculo.no_de_placa);
                        updateCommand.Parameters.AddWithValue("@No_Motor", vehiculo.no_motor);
                        updateCommand.Parameters.AddWithValue("@Marca", vehiculo.marca);
                        updateCommand.Parameters.AddWithValue("@Modelo", vehiculo.modelo);
                        updateCommand.Parameters.AddWithValue("@Color", vehiculo.color);
                        updateCommand.Parameters.AddWithValue("@No_De_Cilindros", vehiculo.no_de_cilindros);
                        updateCommand.Parameters.AddWithValue("@Rendimiento", vehiculo.rendimiento);
                        updateCommand.Parameters.AddWithValue("@Tipo", vehiculo.tipo);
                        updateCommand.Parameters.AddWithValue("@No_de_Inventario", vehiculo.no_de_inventario);
                        updateCommand.Parameters.AddWithValue("@Area_De_Ascripcion", vehiculo.area_de_ascripcion);
                        updateCommand.Parameters.AddWithValue("@No_De_Serie", vehiculo.no_de_serie);
                        updateCommand.Parameters.AddWithValue("@Tipo_De_Combustible", vehiculo.tipo_de_combustible);
                        updateCommand.Parameters.AddWithValue("@Fecha_De_Alta", vehiculo.fecha_de_alta);
                        updateCommand.Parameters.AddWithValue("@Fecha_De_Baja", vehiculo.fecha_de_baja);
                        updateCommand.Parameters.AddWithValue("@Id", vehiculo.Id);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar el vehículo: {ex.Message}");
            }
        }

        // Eliminar un vehículo por su ID
        public async Task EliminarAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM parque_vehicular WHERE Id = @Id";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Id", id);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el vehículo: {ex.Message}");
            }
        }
    }
}
