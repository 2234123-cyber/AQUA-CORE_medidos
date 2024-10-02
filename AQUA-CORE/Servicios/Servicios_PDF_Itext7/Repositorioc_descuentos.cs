//using AQUA_CORE.Models.caja;
//using MySql.Data.MySqlClient;
//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace AQUA_CORE.Repositories
//{
//    public interface IRepositorioc_descuentos
//    {
//        Task<IEnumerable<c_descuentos>> ObtenerListado();
//        Task<c_descuentos> ObtenerDetalleAsync(int id);
//        Task<bool> CrearAsync(c_descuentos descuento);
//        Task<bool> ModificarAsync(c_descuentos descuento);
//        Task EliminarAsync(int id);
//    }

//    public class Repositorioc_descuentos : IRepositorioc_descuentos
//    {
//        private readonly string _connectionString;

//        public Repositorioc_descuentos(string connectionString)
//        {
//            _connectionString = connectionString;
//        }

//        public async Task<IEnumerable<c_descuentos>> ObtenerListado()
//        {
//            var descuentos = new List<c_descuentos>();

//            try
//            {
//                using (var connection = new MySqlConnection(_connectionString))
//                {
//                    await connection.OpenAsync();

//                    var query = "SELECT * FROM descuentos ORDER BY idDescuento";
//                    using (var command = new MySqlCommand(query, connection))
//                    using (var reader = await command.ExecuteReaderAsync())
//                    {
//                        while (await reader.ReadAsync())
//                        {
//                            var descuento = new c_descuentos
//                            {
//                                idDescuento = (int)reader["idDescuento"],
//                                xDescrip = reader["xDescrip"] as string,
//                                nHastaCon = (int)reader["nHastaCon"],
//                                nPctDsct = (int)reader["nPctDsct"],
//                                nHastaCon2 = (int)reader["nHastaCon2"],
//                                nPctDstMax = (int)reader["nPctDstMax"],
                                
//                                Aplicaencaja = (int)reader["Aplicaencaja"]
//                            };
//                            descuentos.Add(descuento);
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error al obtener listado de descuentos: {ex.Message}");
//            }

//            return descuentos;
//        }

//        public async Task<c_descuentos> ObtenerDetalleAsync(int id)
//        {
//            c_descuentos descuento = null;

//            try
//            {
//                using (var connection = new MySqlConnection(_connectionString))
//                {
//                    await connection.OpenAsync();

//                    var query = "SELECT * FROM descuentos WHERE idDescuento = @ID";
//                    using (var command = new MySqlCommand(query, connection))
//                    {
//                        command.Parameters.AddWithValue("@ID", id);
//                        using (var reader = await command.ExecuteReaderAsync())
//                        {
//                            if (await reader.ReadAsync())
//                            {
//                                descuento = new c_descuentos
//                                {
//                                    idDescuento = (int)reader["idDescuento"],
//                                    xDescrip = reader["xDescrip"] as string,
//                                    nHastaCon = (int)reader["nHastaCon"],
//                                    nPctDsct = (int)reader["nPctDsct"],
//                                    nHastaCon2 = (int)reader["nHastaCon2"],
//                                    nPctDstMax = (int)reader["nPctDstMax"],
                                   
//                                    Aplicaencaja = (int)reader["Aplicaencaja"]
//                                };
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error al obtener detalle del descuento: {ex.Message}");
//            }

//            return descuento;
//        }

//        public async Task<bool> CrearAsync(c_descuentos descuento)
//        {
//            try
//            {
//                using (var connection = new MySqlConnection(_connectionString))
//                {
//                    await connection.OpenAsync();

//                    var query = "INSERT INTO descuentos (xDescrip, nHastaCon, nPctDsct, nHastaCon2, nPctDstMax,  Aplicaencaja) VALUES (@xDescrip, @nHastaCon, @nPctDsct, @nHastaCon2, @nPctDstMax, @Aplicaencaja)";
//                    using (var command = new MySqlCommand(query, connection))
//                    {
//                        command.Parameters.AddWithValue("@xDescrip", descuento.xDescrip);
//                        command.Parameters.AddWithValue("@nHastaCon", descuento.nHastaCon);
//                        command.Parameters.AddWithValue("@nPctDsct", descuento.nPctDsct);
//                        command.Parameters.AddWithValue("@nHastaCon2", descuento.nHastaCon2);
//                        command.Parameters.AddWithValue("@nPctDstMax", descuento.nPctDstMax);

//                        command.Parameters.AddWithValue("@Aplicaencaja", descuento.Aplicaencaja);

//                        await command.ExecuteNonQueryAsync();
//                        return true;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error al crear descuento: {ex.Message}");
//                return false;
//            }
//        }

//        public async Task<bool> ModificarAsync(c_descuentos descuento)
//        {
//            try
//            {
//                using (var connection = new MySqlConnection(_connectionString))
//                {
//                    await connection.OpenAsync();

//                    var query = "UPDATE descuentos SET xDescrip = @xDescrip, nHastaCon = @nHastaCon, nPctDsct = @nPctDsct, nHastaCon2 = @nHastaCon2, nPctDstMax = @nPctDstMax, Aplicaencaja = @Aplicaencaja WHERE idDescuento = @ID";
//                    using (var command = new MySqlCommand(query, connection))
//                    {
//                        command.Parameters.AddWithValue("@ID", descuento.idDescuento);
//                        command.Parameters.AddWithValue("@xDescrip", descuento.xDescrip);
//                        command.Parameters.AddWithValue("@nHastaCon", descuento.nHastaCon);
//                        command.Parameters.AddWithValue("@nPctDsct", descuento.nPctDsct);
//                        command.Parameters.AddWithValue("@nHastaCon2", descuento.nHastaCon2);
//                        command.Parameters.AddWithValue("@nPctDstMax", descuento.nPctDstMax);
                     
//                        command.Parameters.AddWithValue("@Aplicaencaja", descuento.Aplicaencaja);

//                        await command.ExecuteNonQueryAsync();
//                        return true;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error al modificar descuento: {ex.Message}");
//                return false;
//            }
//        }

//        public async Task EliminarAsync(int id)
//        {
//            try
//            {
//                using (var connection = new MySqlConnection(_connectionString))
//                {
//                    await connection.OpenAsync();

                    var query = "DELETE FROM descuentos WHERE idDescuento = @ID";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", id);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar descuento: {ex.Message}");
            }
        }
    }
}

//            }
//        }
//    }
//}

