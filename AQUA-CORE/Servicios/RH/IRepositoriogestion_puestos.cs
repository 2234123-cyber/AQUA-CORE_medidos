using AQUA_CORE.Models.rh;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System;
using System.Data;
using AQUA_CORE.ViewsModels.RH;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioGestionPuestos
    {
        Task<IEnumerable<gestion_puestos>> ObtenerTodosAsync();
        Task<gestion_puestos> ObtenerPorIdAsync(int id_gestionpuesto);
        Task CrearAsync(gestion_puestos gestion);
        Task ModificarAsync(gestion_puestos gestion);
        Task EliminarAsync(int id);
        Task<IEnumerable<GestionPuestoViewModel>> VObtenerListado();
        Task<IEnumerable<GestionPuestoViewModel>> VObtenerListado(string search);
        Task<GestionPuestoViewModel> VObtenerDetallePorIdAsync(int id_gestionpuesto);
        Task<IEnumerable<GestionPuestoViewModel>> VObtenerListadoFecha(DateTime fecha_asignacion);
        Task<IEnumerable<GestionPuestoViewModel>> VObtenerListadoEmp(int id_empleado);
    }
        public class RepositorioGestionPuestos : IRepositorioGestionPuestos
        {
           
        private readonly string connectionString;

        public RepositorioGestionPuestos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<gestion_puestos>> ObtenerTodosAsync()
        {
            var lista = new List<gestion_puestos>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM gestion_puestos";
            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new gestion_puestos
                {
                    id_gestionpuesto = reader.GetInt32("id_gestionpuesto"),
                    id_empleado = reader.GetInt32("id_empleado"),
                    id_departamento = reader.GetInt32("id_departamento"),
                    id_puesto = reader.GetInt32("id_puesto"),
                    fecha_asignacion = reader.GetDateTime("fecha_asignacion"),
                    fecha_final = reader.IsDBNull("fecha_final") ? null : reader.GetDateTime("fecha_final"),
                    observacion = reader["observacion"]?.ToString(),
                    documento = reader["documento"]?.ToString(),
                    ruta = reader["ruta"]?.ToString()
                });
            }

            return lista;
        }

        public async Task<gestion_puestos> ObtenerPorIdAsync(int id_gestionpuesto)
        {
            gestion_puestos resultado = null;

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM gestion_puestos WHERE id_gestionpuesto = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id_gestionpuesto);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                resultado = new gestion_puestos
                {
                    id_gestionpuesto = reader.GetInt32("id_gestionpuesto"),
                    id_empleado = reader.GetInt32("id_empleado"),
                    id_departamento = reader.GetInt32("id_departamento"),
                    id_puesto = reader.GetInt32("id_puesto"),
                    fecha_asignacion = reader.GetDateTime("fecha_asignacion"),
                    fecha_final = reader.IsDBNull("fecha_final") ? null : reader.GetDateTime("fecha_final"),
                    observacion = reader["observacion"]?.ToString(),
                    documento = reader["documento"]?.ToString(),
                    ruta = reader["ruta"]?.ToString()
                };
            }

            return resultado;
        }

        public async Task CrearAsync(gestion_puestos gestion)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"INSERT INTO gestion_puestos 
                (id_empleado, id_departamento, id_puesto, fecha_asignacion, fecha_final, observacion, documento, ruta)
                VALUES (@id_empleado, @id_departamento, @id_puesto, @fecha_asignacion, @fecha_final, @observacion, @documento, @ruta)";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id_empleado", gestion.id_empleado);
            command.Parameters.AddWithValue("@id_departamento", gestion.id_departamento);
            command.Parameters.AddWithValue("@id_puesto", gestion.id_puesto);
            command.Parameters.AddWithValue("@fecha_asignacion", gestion.fecha_asignacion);
            command.Parameters.AddWithValue("@fecha_final", (object?)gestion.fecha_final ?? DBNull.Value);
            command.Parameters.AddWithValue("@observacion", gestion.observacion ?? "");
            command.Parameters.AddWithValue("@documento", gestion.documento ?? "");
            command.Parameters.AddWithValue("@ruta", gestion.ruta ?? "");

            await command.ExecuteNonQueryAsync();
        }

        public async Task ModificarAsync(gestion_puestos gestion)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"UPDATE gestion_puestos SET 
                id_empleado = @id_empleado,
                id_departamento = @id_departamento,
                id_puesto = @id_puesto,
                fecha_asignacion = @fecha_asignacion,
                fecha_final = @fecha_final,
                observacion = @observacion,
                documento = @documento,
                ruta = @ruta
                WHERE id_gestionpuesto = @id_gestionpuesto";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id_empleado", gestion.id_empleado);
            command.Parameters.AddWithValue("@id_departamento", gestion.id_departamento);
            command.Parameters.AddWithValue("@id_puesto", gestion.id_puesto);
            command.Parameters.AddWithValue("@fecha_asignacion", gestion.fecha_asignacion);
            command.Parameters.AddWithValue("@fecha_final", (object?)gestion.fecha_final ?? DBNull.Value);
            command.Parameters.AddWithValue("@observacion", gestion.observacion ?? "");
            command.Parameters.AddWithValue("@documento", gestion.documento ?? "");
            command.Parameters.AddWithValue("@ruta", gestion.ruta ?? "");
            command.Parameters.AddWithValue("@id_gestionpuesto", gestion.id_gestionpuesto);

            await command.ExecuteNonQueryAsync();
        }

        public async Task EliminarAsync(int id)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "DELETE FROM gestion_puestos WHERE id_gestionpuesto = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            await command.ExecuteNonQueryAsync();
        }
        public async Task<IEnumerable<GestionPuestoViewModel>> VObtenerListado()
        {
            var lista = new List<GestionPuestoViewModel>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"
        select
	        gp.id_gestionpuesto,
            gp.id_empleado,
            gp.id_departamento,
            gp.id_puesto,
            gp.fecha_asignacion,
            gp.fecha_final,
            gp.observacion,
            gp.documento,
            gp.ruta,
	        e.num_empleado, 
            e.nombre_completo, 
            d.NombreDepartamento, 
            p.nom_puesto
        from gestion_puestos gp
        join empleados e on gp.id_empleado = e.id_empleado
        join c_departamentos d on gp.id_departamento = d.idDepartamento
        join c_puesto p on gp.id_puesto = p.id_puesto
        ORDER BY gp.fecha_asignacion DESC";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new GestionPuestoViewModel
                {
                    id_gestionpuesto = reader.GetInt32("id_gestionpuesto"),
                    id_empleado = reader.GetInt32("id_empleado"),
                    id_departamento = reader.GetInt32("id_departamento"),
                    id_puesto = reader.GetInt32("id_puesto"),
                    fecha_asignacion = reader.GetDateTime("fecha_asignacion"),
                    fecha_final = reader.IsDBNull("fecha_final") ? null : reader.GetDateTime("fecha_final"),
                    observacion = reader["observacion"]?.ToString(),
                    documento = reader["documento"]?.ToString(),
                    ruta = reader["ruta"]?.ToString(),
                    num_empleado = reader["num_empleado"]?.ToString(),
                    nombre_completo = reader["nombre_completo"]?.ToString(),
                    NombreDepartamento = reader["NombreDepartamento"]?.ToString(),
                    nom_puesto = reader["nom_puesto"]?.ToString()
                });
            }

            return lista;
        }

        public async Task<IEnumerable<GestionPuestoViewModel>> VObtenerListado(string search)
        {
            var lista = new List<GestionPuestoViewModel>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"
        select
	        gp.id_gestionpuesto,
            gp.id_empleado,
            gp.id_departamento,
            gp.id_puesto,
            gp.fecha_asignacion,
            gp.fecha_final,
            gp.observacion,
            gp.documento,
            gp.ruta,
	        e.num_empleado, 
            e.nombre_completo, 
            d.NombreDepartamento, 
            p.nom_puesto
        from gestion_puestos gp
        join empleados e on gp.id_empleado = e.id_empleado
        join c_departamentos d on gp.id_departamento = d.idDepartamento
        join c_puesto p on gp.id_puesto = p.id_puesto
        ORDER BY gp.fecha_asignacion DESC";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new GestionPuestoViewModel
                {
                    id_gestionpuesto = reader.GetInt32("id_gestionpuesto"),
                    id_empleado = reader.GetInt32("id_empleado"),
                    id_departamento = reader.GetInt32("id_departamento"),
                    id_puesto = reader.GetInt32("id_puesto"),
                    fecha_asignacion = reader.GetDateTime("fecha_asignacion"),
                    fecha_final = reader.IsDBNull("fecha_final") ? null : reader.GetDateTime("fecha_final"),
                    observacion = reader["observacion"]?.ToString(),
                    documento = reader["documento"]?.ToString(),
                    ruta = reader["ruta"]?.ToString(),
                    num_empleado = reader["num_empleado"]?.ToString(),
                    nombre_completo = reader["nombre_completo"]?.ToString(),
                    NombreDepartamento = reader["NombreDepartamento"]?.ToString(),
                    nom_puesto = reader["nom_puesto"]?.ToString()
                });
            }
            return lista;
        }

        public async Task<IEnumerable<GestionPuestoViewModel>> VObtenerListadoEmp(int id_empleado)
        {
            var lista = new List<GestionPuestoViewModel>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"
        select
	        gp.id_gestionpuesto,
            gp.id_empleado,
            gp.id_departamento,
            gp.id_puesto,
            gp.fecha_asignacion,
            gp.fecha_final,
            gp.observacion,
            gp.documento,
            gp.ruta,
	        e.num_empleado, 
            e.nombre_completo, 
            d.NombreDepartamento, 
            p.nom_puesto
        from gestion_puestos gp
        join empleados e on gp.id_empleado = e.id_empleado
        join c_departamentos d on gp.id_departamento = d.idDepartamento
        join c_puesto p on gp.id_puesto = p.id_puesto
        WHERE gp.id_empleado = @id_empleado
        ORDER BY gp.fecha_asignacion DESC";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id_empleado", id_empleado);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new GestionPuestoViewModel
                {
                    id_gestionpuesto = reader.GetInt32("id_gestionpuesto"),

                    id_empleado = reader.GetInt32("id_empleado"),
                    id_departamento = reader.GetInt32("id_departamento"),
                    id_puesto = reader.GetInt32("id_puesto"),
                    fecha_asignacion = reader.GetDateTime("fecha_asignacion"),
                    fecha_final = reader.IsDBNull("fecha_final") ? null : reader.GetDateTime("fecha_final"),
                    observacion = reader["observacion"]?.ToString(),
                    documento = reader["documento"]?.ToString(),
                    ruta = reader["ruta"]?.ToString(),
                    num_empleado = reader["num_empleado"]?.ToString(),
                    nombre_completo = reader["nombre_completo"]?.ToString(),
                    NombreDepartamento = reader["NombreDepartamento"]?.ToString(),
                    nom_puesto = reader["nom_puesto"]?.ToString()
                });
            }
            return lista;
        }
        public async Task<GestionPuestoViewModel> VObtenerDetallePorIdAsync(int id_gestionpuesto)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"
        select
            gp.id_gestionpuesto,
            gp.id_empleado,
            gp.id_departamento,
            gp.id_puesto,
            gp.fecha_asignacion,
            gp.fecha_final,
            gp.observacion,
            gp.documento,
            gp.ruta,
            e.num_empleado, 
            e.nombre_completo, 
            d.NombreDepartamento, 
            p.nom_puesto
        from gestion_puestos gp
        join empleados e on gp.id_empleado = e.id_empleado
        join c_departamentos d on gp.id_departamento = d.idDepartamento
        join c_puesto p on gp.id_puesto = p.id_puesto
        where gp.id_gestionpuesto = @id_gestionpuesto;";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id_gestionpuesto", id_gestionpuesto);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new GestionPuestoViewModel
                {
                    id_gestionpuesto = reader.GetInt32("id_gestionpuesto"),
                    id_empleado = reader.GetInt32("id_empleado"),
                    id_departamento = reader.GetInt32("id_departamento"),
                    id_puesto = reader.GetInt32("id_puesto"),
                    fecha_asignacion = reader.GetDateTime("fecha_asignacion"),
                    fecha_final = reader.IsDBNull("fecha_final") ? null : reader.GetDateTime("fecha_final"),
                    observacion = reader["observacion"]?.ToString(),
                    documento = reader["documento"]?.ToString(),
                    ruta = reader["ruta"]?.ToString(),
                    num_empleado = reader["num_empleado"]?.ToString(),
                    nombre_completo = reader["nombre_completo"]?.ToString(),
                    NombreDepartamento = reader["NombreDepartamento"]?.ToString(),
                    nom_puesto = reader["nom_puesto"]?.ToString()
                };
            }
            // Aquí debes decidir qué hacer si no se encuentra el registro
            throw new Exception("No se encontró el registro solicitado.");
        }
        public async Task<IEnumerable<GestionPuestoViewModel>> VObtenerListadoFecha(DateTime fecha_asignacion)
        {
            var lista = new List<GestionPuestoViewModel>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"
        SELECT
            gp.id_gestionpuesto,
            gp.id_empleado,
            gp.id_departamento,
            gp.id_puesto,
            gp.fecha_asignacion,
            gp.fecha_final,
            gp.observacion,
            gp.documento,
            gp.ruta,
            e.num_empleado,
            e.nombre_completo,
            d.NombreDepartamento,
            p.nom_puesto
        FROM gestion_puestos gp
        JOIN empleados e ON gp.id_empleado = e.id_empleado
        JOIN c_departamentos d ON gp.id_departamento = d.idDepartamento
        JOIN c_puesto p ON gp.id_puesto = p.id_puesto
        WHERE gp.fecha_asignacion >= @fechaAsignacion
        ORDER BY gp.fecha_asignacion DESC";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@fechaAsignacion", fecha_asignacion);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new GestionPuestoViewModel
                {
                    id_gestionpuesto = reader.GetInt32("id_gestionpuesto"),
                    id_empleado = reader.GetInt32("id_empleado"),
                    id_departamento = reader.GetInt32("id_departamento"),
                    id_puesto = reader.GetInt32("id_puesto"),
                    fecha_asignacion = reader.GetDateTime("fecha_asignacion"),
                    fecha_final = reader.IsDBNull("fecha_final") ? null : reader.GetDateTime("fecha_final"),
                    observacion = reader["observacion"]?.ToString(),
                    documento = reader["documento"]?.ToString(),
                    ruta = reader["ruta"]?.ToString(),
                    num_empleado = reader["num_empleado"]?.ToString(),
                    nombre_completo = reader["nombre_completo"]?.ToString(),
                    NombreDepartamento = reader["NombreDepartamento"]?.ToString(),
                    nom_puesto = reader["nom_puesto"]?.ToString()
                });
            }

            return lista;
        }





    }
}
