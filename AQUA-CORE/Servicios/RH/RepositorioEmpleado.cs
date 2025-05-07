
using AQUA_CORE.Models.rh;
using MySqlConnector;
using System.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
using AQUA_CORE.ViewsModels;



namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioEmpleado
    {
        Task CrearAsync(empleados objEmpleados);
        Task<IEnumerable<empleados>> ObtenerListado();
        Task<IEnumerable<VEmpleados>> ObtenerListadov();
        Task<IEnumerable<VEmpleados>> ObtenerListadov(string search);
        Task<empleados> ObtenerDetalleAsync(int id_empleado);
        Task<VEmpleados> ObtenerDetalleVAsync(int id_empleado);
        Task ModificarAsync(empleados objEmpleados);
      
        Task<empleados> ObtenerEmpleadoPorId(int id_empleado);
        Task<bool> ExisteEmpleado(int id_empleado); 
        Task ActualizarEmpleado(empleados empleado);
        Task<bool> Suspender(int id_empleado);

        Task<bool> Activar(int id_empleado);
        Task<bool> llenarDetalles(int id_empleado);
        Task<EmpleadoDetallesViewModel> llenarDetalle(int id_empleado);
        Task<List<empleados>> ObtenerTodosAsync();

    }
    public class RepositorioEmpleado : IRepositorioEmpleado
    {
        private readonly string connectionString;
        private readonly IRepositorioExperiencia _repositorioExperiencia;
        private readonly IRepositorioCursos _repositorioCursos;
        private readonly IRepositorioEstudios _repositorioEstudios;
        private readonly IRepositorioReferencias _repositorioReferencias;
        
        public RepositorioEmpleado(IConfiguration configuration, IRepositorioExperiencia repositorioExperiencia, IRepositorioCursos repositorioCursos, IRepositorioEstudios repositorioEstudios, IRepositorioReferencias repositorioReferencias)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
            _repositorioExperiencia = repositorioExperiencia;
            _repositorioEstudios = repositorioEstudios;
            _repositorioCursos = repositorioCursos;
            _repositorioReferencias = repositorioReferencias;

        }

        public async Task CrearAsync(empleados objEmpleados)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = @"
                    INSERT INTO empleados (
                        num_empleado,
                        nombre_completo,

                        curp,
                        rfc,
                        num_Imss,
                        nacionalidad,
                        es_extranjero,
                        documento_migratorio,
                        telefono,
                        email,
                        estatus,
                        calle_empleado,
                        no_int,
                        no_ext,
                        cp,
                        colonia,
                        id_estado
                    ) VALUES (
                        @num_empleado,
                        @nombre_completo,
                        @curp,
                        @rfc,
                        @num_Imss,
                        @nacionalidad,
                        @es_extranjero,
                        @documento_migratorio,
                        @telefono,
                        @email,
                        @estatus,
                        @calle_empleado,
                        @no_int,
                        @no_ext,
                        @cp,
                        @colonia,
                        @id_estado
                    );";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    // Parámetros obligatorios
                    insertCommand.Parameters.AddWithValue("@num_empleado", objEmpleados.num_empleado);
                    insertCommand.Parameters.AddWithValue("@nombre_completo", objEmpleados.nombre_completo);
                    insertCommand.Parameters.AddWithValue("@curp", objEmpleados.curp);
                    insertCommand.Parameters.AddWithValue("@rfc", objEmpleados.rfc);
                    insertCommand.Parameters.AddWithValue("@num_Imss", objEmpleados.num_Imss);
                    insertCommand.Parameters.AddWithValue("@nacionalidad", objEmpleados.nacionalidad);
                    insertCommand.Parameters.AddWithValue("@es_extranjero", objEmpleados.es_extranjero);
                    insertCommand.Parameters.AddWithValue("@estatus", objEmpleados.estatus);
                    insertCommand.Parameters.AddWithValue("@calle_empleado", objEmpleados.calle_empleado);
                    insertCommand.Parameters.AddWithValue("@no_int", objEmpleados.no_int);
                    insertCommand.Parameters.AddWithValue("@no_ext", objEmpleados.no_ext);
                    insertCommand.Parameters.AddWithValue("@cp", objEmpleados.cp);
                    insertCommand.Parameters.AddWithValue("@colonia", objEmpleados.colonia);

                    // Parámetros opcionales (se usa DBNull.Value si son nulos)
                    insertCommand.Parameters.AddWithValue("@documento_migratorio",
                        (object)objEmpleados.documento_migratorio ?? DBNull.Value);
                    insertCommand.Parameters.AddWithValue("@telefono",
                        (object)objEmpleados.telefono ?? DBNull.Value);
                    insertCommand.Parameters.AddWithValue("@email",
                        (object)objEmpleados.email ?? DBNull.Value);
                    insertCommand.Parameters.AddWithValue("@id_estado",
                        (object)objEmpleados.id_estado ?? DBNull.Value);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<empleados>> ObtenerListado()
        {
            List<empleados> lista = new List<empleados>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT 
                        id_empleado, 
                        num_empleado,
                        nombre_completo,
                        curp,
                        rfc,
                        num_Imss,
                        nacionalidad,
                        es_extranjero,
                        documento_migratorio,
                        telefono,
                        email,
                        estatus,
                        calle_empleado,
                        no_int,
                        no_ext,
                        cp,
                        colonia,
                        id_estado
                    FROM empleados
                    ORDER BY nombre_completo;
                ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            empleados emp = new empleados
                            {
                                id_empleado = reader.GetInt32("id_empleado"),
                                num_empleado = reader["num_empleado"].ToString(),
                                nombre_completo = reader["nombre_completo"].ToString(),
                                curp = reader["curp"].ToString(),
                                rfc = reader["rfc"].ToString(),
                                num_Imss = reader["num_Imss"].ToString(),
                                nacionalidad = reader["nacionalidad"].ToString(),
                                es_extranjero = reader.GetBoolean("es_extranjero"),
                                documento_migratorio = reader.IsDBNull(reader.GetOrdinal("documento_migratorio")) ? null : reader.GetString("documento_migratorio"),
                                telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetString("telefono"),
                                email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
                                estatus = reader.GetBoolean("estatus"),
                                calle_empleado = reader["calle_empleado"].ToString(),
                                no_int = reader["no_int"].ToString(),
                                no_ext = reader["no_ext"].ToString(),
                                cp = reader["cp"].ToString(),
                                colonia = reader["colonia"].ToString(),
                                id_estado = reader.IsDBNull(reader.GetOrdinal("id_estado")) ? (int?)null : reader.GetInt32("id_estado")
                            };

                            lista.Add(emp);
                        }
                    }
                }
            }

            return lista;
        }

        public async Task<empleados> ObtenerDetalleAsync(int id_empleado)
        {
            empleados empleado = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
            SELECT 
                id_empleado, 
                num_empleado,
                nombre_completo,
                curp,
                rfc,
                num_Imss,
                nacionalidad,
                es_extranjero,
                documento_migratorio,
                telefono,
                email,
                estatus,
                calle_empleado,
                no_int,
                no_ext,
                cp,
                colonia,
                id_estado
            FROM empleados
            WHERE id_empleado = @id_empleado
            LIMIT 1;
        ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_empleado", id_empleado);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            empleado = new empleados
                            {
                                id_empleado = reader.GetInt32("id_empleado"),
                                num_empleado = reader["num_empleado"].ToString(),
                                nombre_completo = reader["nombre_completo"].ToString(),
                                curp = reader["curp"].ToString(),
                                rfc = reader["rfc"].ToString(),
                                num_Imss = reader["num_Imss"].ToString(),
                                nacionalidad = reader["nacionalidad"].ToString(),
                                es_extranjero = reader.GetBoolean("es_extranjero"),
                                documento_migratorio = reader.IsDBNull(reader.GetOrdinal("documento_migratorio")) ? null : reader.GetString("documento_migratorio"),
                                telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetString("telefono"),
                                email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
                                estatus = reader.GetBoolean("estatus"),
                                calle_empleado = reader["calle_empleado"].ToString(),
                                no_int = reader["no_int"].ToString(),
                                no_ext = reader["no_ext"].ToString(),
                                cp = reader["cp"].ToString(),
                                colonia = reader["colonia"].ToString(),
                                id_estado = reader.IsDBNull(reader.GetOrdinal("id_estado")) ? (int?)null : reader.GetInt32("id_estado")
                            };
                        }
                    }
                }
            }

            return empleado;
        }
        public async Task ModificarAsync(empleados objEmpleados)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = @"
            UPDATE empleados SET
                num_empleado = @num_empleado,
                nombre_completo = @nombre_completo,
                curp = @curp,
                rfc = @rfc,
                num_Imss = @num_Imss,
                nacionalidad = @nacionalidad,
                es_extranjero = @es_extranjero,
                documento_migratorio = @documento_migratorio,
                telefono = @telefono,
                email = @email,
                estatus = @estatus,
                calle_empleado = @calle_empleado,
                no_int = @no_int,
                no_ext = @no_ext,
                cp = @cp,
                colonia = @colonia,
                id_estado = @id_estado
            WHERE id_empleado = @id_empleado;
        ";

                using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@num_empleado", objEmpleados.num_empleado);
                    command.Parameters.AddWithValue("@nombre_completo", objEmpleados.nombre_completo);
                    command.Parameters.AddWithValue("@curp", objEmpleados.curp);
                    command.Parameters.AddWithValue("@rfc", objEmpleados.rfc);
                    command.Parameters.AddWithValue("@num_Imss", objEmpleados.num_Imss);
                    command.Parameters.AddWithValue("@nacionalidad", objEmpleados.nacionalidad);
                    command.Parameters.AddWithValue("@es_extranjero", objEmpleados.es_extranjero);
                    command.Parameters.AddWithValue("@documento_migratorio", (object)objEmpleados.documento_migratorio ?? DBNull.Value);
                    command.Parameters.AddWithValue("@telefono", (object)objEmpleados.telefono ?? DBNull.Value);
                    command.Parameters.AddWithValue("@email", (object)objEmpleados.email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@estatus", objEmpleados.estatus);
                    command.Parameters.AddWithValue("@calle_empleado", objEmpleados.calle_empleado);
                    command.Parameters.AddWithValue("@no_int", objEmpleados.no_int);
                    command.Parameters.AddWithValue("@no_ext", objEmpleados.no_ext);
                    command.Parameters.AddWithValue("@cp", objEmpleados.cp);
                    command.Parameters.AddWithValue("@colonia", objEmpleados.colonia);
                    command.Parameters.AddWithValue("@id_estado", (object)objEmpleados.id_estado ?? DBNull.Value);
                    command.Parameters.AddWithValue("@id_empleado", objEmpleados.id_empleado);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }
        public async Task<IEnumerable<VEmpleados>> ObtenerListadov()
        {
            List<VEmpleados> lista = new List<VEmpleados>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
            SELECT 
                id_empleado,
                num_empleado,
                nombre_completo,
                curp,
                rfc,
                num_Imss,
                nacionalidad,
                es_extranjero,
                documento_migratorio,
                telefono,
                email,
                estatus,
                calle_empleado,
                no_int,
                no_ext,
                cp,
                colonia,
                id_estado,
                c_estado,
                estado,
                IDPais
            FROM VEmpleado
            ORDER BY nombre_completo;
        ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            VEmpleados vemp = new VEmpleados
                            {
                                id_empleado = reader.GetInt32("id_empleado"),
                                num_empleado = reader["num_empleado"].ToString(),
                                nombre_completo = reader["nombre_completo"].ToString(),
                                curp = reader["curp"].ToString(),
                                rfc = reader["rfc"].ToString(),
                                num_Imss = reader["num_Imss"].ToString(),
                                nacionalidad = reader["nacionalidad"].ToString(),
                                es_extranjero = reader.GetBoolean("es_extranjero"),
                                documento_migratorio = reader.IsDBNull(reader.GetOrdinal("documento_migratorio")) ? null : reader.GetString("documento_migratorio"),
                                telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetString("telefono"),
                                email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
                                estatus = reader.GetBoolean("estatus"),
                                calle_empleado = reader["calle_empleado"].ToString(),
                                no_int = reader["no_int"].ToString(),
                                no_ext = reader["no_ext"].ToString(),
                                cp = reader["cp"].ToString(),
                                colonia = reader["colonia"].ToString(),
                                id_estado = reader.IsDBNull(reader.GetOrdinal("id_estado")) ? (int?)null : reader.GetInt32("id_estado"),
                                c_estado = reader.IsDBNull(reader.GetOrdinal("c_estado")) ? null : reader.GetString("c_estado"),
                                estado = reader.IsDBNull(reader.GetOrdinal("estado")) ? null : reader.GetString("estado"),
                                IDPais = reader.IsDBNull(reader.GetOrdinal("IDPais")) ? (int?)null : reader.GetInt32("IDPais")
                            };

                            lista.Add(vemp);
                        }
                    }
                }
            }

            return lista;
        }

        public async Task<IEnumerable<VEmpleados>> ObtenerListadov(string search)
        {
            List<VEmpleados> lista = new List<VEmpleados>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
            SELECT 
                id_empleado,
                num_empleado,
                nombre_completo,
                curp,
                rfc,
                num_Imss,
                nacionalidad,
                es_extranjero,
                documento_migratorio,
                telefono,
                email,
                estatus,
                calle_empleado,
                no_int,
                no_ext,
                cp,
                colonia,
                id_estado,
                c_estado,
                estado,
                IDPais
            FROM VEmpleado
            where nombre_completo like @searchnom or num_empleado like @searchnum or rfc like @searchrfc or curp like @searchcurp
            ORDER BY nombre_completo;
        ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@searchnum", "%" + search + "%");
                    command.Parameters.AddWithValue("@searchnom","%"+ search + "%");
                    command.Parameters.AddWithValue("@searchcurp", "%" + search + "%");
                    command.Parameters.AddWithValue("@searchrfc", "%" + search + "%");
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            VEmpleados vemp = new VEmpleados
                            {
                                id_empleado = reader.GetInt32("id_empleado"),
                                num_empleado = reader["num_empleado"].ToString(),
                                nombre_completo = reader["nombre_completo"].ToString(),
                                curp = reader["curp"].ToString(),
                                rfc = reader["rfc"].ToString(),
                                num_Imss = reader["num_Imss"].ToString(),
                                nacionalidad = reader["nacionalidad"].ToString(),
                                es_extranjero = reader.GetBoolean("es_extranjero"),
                                documento_migratorio = reader.IsDBNull(reader.GetOrdinal("documento_migratorio")) ? null : reader.GetString("documento_migratorio"),
                                telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetString("telefono"),
                                email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
                                estatus = reader.GetBoolean("estatus"),
                                calle_empleado = reader["calle_empleado"].ToString(),
                                no_int = reader["no_int"].ToString(),
                                no_ext = reader["no_ext"].ToString(),
                                cp = reader["cp"].ToString(),
                                colonia = reader["colonia"].ToString(),
                                id_estado = reader.IsDBNull(reader.GetOrdinal("id_estado")) ? (int?)null : reader.GetInt32("id_estado"),
                                c_estado = reader.IsDBNull(reader.GetOrdinal("c_estado")) ? null : reader.GetString("c_estado"),
                                estado = reader.IsDBNull(reader.GetOrdinal("estado")) ? null : reader.GetString("estado"),
                                IDPais = reader.IsDBNull(reader.GetOrdinal("IDPais")) ? (int?)null : reader.GetInt32("IDPais")
                            };

                            lista.Add(vemp);
                        }
                    }
                }
            }

            return lista;
        }

        public async Task<VEmpleados> ObtenerDetalleVAsync(int id_empleado)
        {
            VEmpleados vEmpleado = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = @"
            SELECT 
                id_empleado,
                num_empleado,
                nombre_completo,
                curp,
                rfc,
                num_Imss,
                nacionalidad,
                es_extranjero,
                documento_migratorio,
                telefono,
                email,
                estatus,
                calle_empleado,
                no_int,
                no_ext,
                cp,
                colonia,
                id_estado,
                c_estado,
                estado,
                IDPais
            FROM VEmpleado
            WHERE id_empleado = @id_empleado
            LIMIT 1;
        ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_empleado", id_empleado);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            vEmpleado = new VEmpleados
                            {
                                id_empleado = reader.GetInt32("id_empleado"),
                                num_empleado = reader["num_empleado"].ToString(),
                                nombre_completo = reader["nombre_completo"].ToString(),
                                curp = reader["curp"].ToString(),
                                rfc = reader["rfc"].ToString(),
                                num_Imss = reader["num_Imss"].ToString(),
                                nacionalidad = reader["nacionalidad"].ToString(),
                                es_extranjero = reader.GetBoolean("es_extranjero"),
                                documento_migratorio = reader.IsDBNull(reader.GetOrdinal("documento_migratorio")) ? null : reader.GetString("documento_migratorio"),
                                telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetString("telefono"),
                                email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
                                estatus = reader.GetBoolean("estatus"),
                                calle_empleado = reader["calle_empleado"].ToString(),
                                no_int = reader["no_int"].ToString(),
                                no_ext = reader["no_ext"].ToString(),
                                cp = reader["cp"].ToString(),
                                colonia = reader["colonia"].ToString(),
                                id_estado = reader.IsDBNull(reader.GetOrdinal("id_estado")) ? (int?)null : reader.GetInt32("id_estado"),
                                c_estado = reader.IsDBNull(reader.GetOrdinal("c_estado")) ? null : reader.GetString("c_estado"),
                                estado = reader.IsDBNull(reader.GetOrdinal("estado")) ? null : reader.GetString("estado"),
                                IDPais = reader.IsDBNull(reader.GetOrdinal("IDPais")) ? (int?)null : reader.GetInt32("IDPais")
                            };
                        }
                    }
                }
            }

            return vEmpleado;
        }


        public async Task<empleados> ObtenerEmpleadoPorId(int id_empleado)
        {
            empleados empleado = null;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Consulta para obtener los detalles de un empleado por su ID
                string query = @"
            SELECT 
                id_empleado, 
                num_empleado,
                nombre_completo,
                curp,
                rfc,
                num_Imss,
                nacionalidad,
                es_extranjero,
                documento_migratorio,
                telefono,
                email,
                estatus,
                calle_empleado,
                no_int,
                no_ext,
                cp,
                colonia,
                id_estado
            FROM empleados
            WHERE id_empleado = @id_empleado
            LIMIT 1;
        ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_empleado", id_empleado);  // Usamos el parámetro `id` en lugar de `id_empleado`

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            empleado = new empleados
                            {
                                id_empleado = reader.GetInt32("id_empleado"),
                                num_empleado = reader["num_empleado"].ToString(),
                                nombre_completo = reader["nombre_completo"].ToString(),
                                curp = reader["curp"].ToString(),
                                rfc = reader["rfc"].ToString(),
                                num_Imss = reader["num_Imss"].ToString(),
                                nacionalidad = reader["nacionalidad"].ToString(),
                                es_extranjero = reader.GetBoolean("es_extranjero"),
                                documento_migratorio = reader.IsDBNull(reader.GetOrdinal("documento_migratorio")) ? null : reader.GetString("documento_migratorio"),
                                telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetString("telefono"),
                                email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
                                estatus = reader.GetBoolean("estatus"),
                                calle_empleado = reader["calle_empleado"].ToString(),
                                no_int = reader["no_int"].ToString(),
                                no_ext = reader["no_ext"].ToString(),
                                cp = reader["cp"].ToString(),
                                colonia = reader["colonia"].ToString(),
                                id_estado = reader.IsDBNull(reader.GetOrdinal("id_estado")) ? (int?)null : reader.GetInt32("id_estado")
                            };
                        }
                    }
                }
            }

            return empleado; 
        }

        
        public async Task<bool> ExisteEmpleado(int id_empleado)
        {
            bool existe = false;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Consulta para verificar si el empleado existe
                string query = "SELECT COUNT(*) FROM empleados WHERE id_empleado = @id_empleado";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id_empleado", id_empleado);  

                    var result = await command.ExecuteScalarAsync();  

                    if (Convert.ToInt32(result) > 0)
                    {
                        existe = true; 
                    }
                }
            }

            return existe; 
        }


        public async Task ActualizarEmpleado(empleados empleado)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Consulta para actualizar un empleado
                string query = @"
            UPDATE empleados
            SET 
                num_empleado = @num_empleado,
                nombre_completo = @nombre_completo,
                curp = @curp,
                rfc = @rfc,
                num_Imss = @num_Imss,
                nacionalidad = @nacionalidad,
                es_extranjero = @es_extranjero,
                documento_migratorio = @documento_migratorio,
                telefono = @telefono,
                email = @email,
                estatus = @estatus,
                calle_empleado = @calle_empleado,
                no_int = @no_int,
                no_ext = @no_ext,
                cp = @cp,
                colonia = @colonia,
                id_estado = @id_estado
            WHERE id_empleado = @id_empleado;
        ";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    // Parámetros para la actualización del empleado
                    command.Parameters.AddWithValue("@id_empleado", empleado.id_empleado);
                    command.Parameters.AddWithValue("@num_empleado", empleado.num_empleado);
                    command.Parameters.AddWithValue("@nombre_completo", empleado.nombre_completo);
                    command.Parameters.AddWithValue("@curp", empleado.curp);
                    command.Parameters.AddWithValue("@rfc", empleado.rfc);
                    command.Parameters.AddWithValue("@num_Imss", empleado.num_Imss);
                    command.Parameters.AddWithValue("@nacionalidad", empleado.nacionalidad);
                    command.Parameters.AddWithValue("@es_extranjero", empleado.es_extranjero);
                    command.Parameters.AddWithValue("@documento_migratorio", empleado.documento_migratorio ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@telefono", empleado.telefono ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@email", empleado.email ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@estatus", empleado.estatus);
                    command.Parameters.AddWithValue("@calle_empleado", empleado.calle_empleado);
                    command.Parameters.AddWithValue("@no_int", empleado.no_int);
                    command.Parameters.AddWithValue("@no_ext", empleado.no_ext);
                    command.Parameters.AddWithValue("@cp", empleado.cp);
                    command.Parameters.AddWithValue("@colonia", empleado.colonia);
                    command.Parameters.AddWithValue("@id_estado", empleado.id_estado ?? (object)DBNull.Value);

                    await command.ExecuteNonQueryAsync(); // Ejecuta la actualización
                }
            }
        }


        public async Task<bool> Suspender(int id_empleado)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE empleados SET estatus = 0  WHERE id_empleado = @id_empleado";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@id_empleado", id_empleado);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en Activar: {ex.Message}");
            }

            return sehizo;
        }

        public async Task<bool> Activar(int id_empleado)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE empleados SET estatus = 1 WHERE id_empleado = @id_empleado";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@id_empleado", id_empleado);

                        int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

                        sehizo = rowsAffected > 0; // Solo se marcará como exitoso si al menos una fila fue afectada.
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en Activar: {ex.Message}");
            }

            return sehizo;
        }

        public async Task<EmpleadoDetallesViewModel> llenarDetalle(int id_empleado)
        {
            EmpleadoDetallesViewModel empleado = new EmpleadoDetallesViewModel();
            empleado.Empleado = await this.ObtenerDetalleAsync(id_empleado);
            empleado.Experiencias = await _repositorioExperiencia.ObtenerListado(id_empleado);
            empleado.Cursos = await _repositorioCursos.ObtenerListado(id_empleado);
            empleado.Estudios = await _repositorioEstudios.ObtenerListado(id_empleado);
            return empleado;
           
        }

        public Task<bool> llenarDetalles(int id_empleado)
        {
            throw new NotImplementedException();
        }

        public async Task<List<empleados>> ObtenerTodosAsync()
        {
            var lista = new List<empleados>();
            const string sql = @"
        SELECT id_empleado, nombre_completo
          FROM empleados
         ORDER BY nombre_completo ASC";

            await using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();
            await using var cmd = new MySqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new empleados
                {
                    id_empleado = reader.GetInt32("id_empleado"),
                    nombre_completo = reader.GetString("nombre_completo")
                });
            }
            return lista;
        }

    }
}