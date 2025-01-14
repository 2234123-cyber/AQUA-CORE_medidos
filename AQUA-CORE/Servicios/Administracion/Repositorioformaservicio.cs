// REPOSITORIO SERVICIO
using AQUA_CORE.Models;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using OfficeOpenXml.Style;
using OfficeOpenXml;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioFormaServicio
    {
        Task CrearAsync(FormaServicio objServicio);
        Task<IEnumerable<FormaServicio>> ObtenerListadoAsync();
        Task<IEnumerable<SelectListItem>> GetComboAsync(int IDFormaservicio);
        Task ModificarAsync(FormaServicio objServicio);
        Task<FormaServicio> ObtenerDetalleAsync(int IDFormaservicio);
        Task EliminarAsync(int IDFormaservicio);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<FormaServicio> servicios, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
    }

    public class RepositorioServicio : IRepositorioFormaServicio
    {
        private readonly string connectionString;

        public RepositorioServicio(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<FormaServicio>> ObtenerListadoAsync()
        {
            var listado = new List<FormaServicio>();

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string selectQuery = "SELECT * FROM c_formaservicio";

                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            FormaServicio objFormaPago = new FormaServicio

                            {
                                IDFormaservicio = (int)reader["IDFormaservicio"],

                                Descripcion = (string)reader["Descripcion"]
                            };

                            listado.Add(objFormaPago);
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<SelectListItem>> GetComboAsync(int id)
        {
            List<SelectListItem> listado = new List<SelectListItem>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_formaservicio order by descripcion";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem();
                                bool sel = false;

                                if (reader["IDFormaservicio"].ToString() == id.ToString())
                                {
                                    sel = true;
                                }

                                // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                option.Value = reader["IDFormaservicio"].ToString();
                                option.Text = (string)reader["Descripcion"];
                                option.Selected = sel;



                                listado.Add(option);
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

        public async Task CrearAsync(FormaServicio formaServicio)
        {
          

            
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            
            string insertQuery = "INSERT INTO c_formaservicio (Descripcion) VALUES (@Descripcion);";

           
            using var insertCommand = new MySqlCommand(insertQuery, connection);
            insertCommand.Parameters.AddWithValue("@Descripcion", formaServicio.Descripcion);

            
            await insertCommand.ExecuteNonQueryAsync();
        }

        public async Task ModificarAsync(FormaServicio formaServicio)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            string updateQuery = "UPDATE c_formaservicio SET  Descripcion = @Descripcion where IDFormaservicio = @Id";

            using var updateCommand = new MySqlCommand(updateQuery, connection);
            updateCommand.Parameters.AddWithValue("@Id", formaServicio.IDFormaservicio);
            updateCommand.Parameters.AddWithValue("@Descripcion", formaServicio.Descripcion);
            

            await updateCommand.ExecuteNonQueryAsync();
        }

        public async Task<FormaServicio> ObtenerDetalleAsync(int IDFormaservicio)
        {
            FormaServicio servicioDetalle = null;

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string selectQuery = "SELECT * FROM c_formaservicio WHERE IDFormaservicio = @IDFormaservicio";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                selectCommand.Parameters.AddWithValue("@IDFormaservicio", IDFormaservicio);

                using var reader = await selectCommand.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    servicioDetalle = new FormaServicio
                    {
                        IDFormaservicio = reader.GetInt32("IDFormaservicio"),
                        Descripcion = reader.GetString("Descripcion"),
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle del servicio: {ex.Message}");
            }

            return servicioDetalle;
        }

        public async Task EliminarAsync(int IDFormaservicio)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string deleteQuery = "DELETE FROM c_formaservicio WHERE IDFormaservicio = @IDFormaservicio";

                using var deleteCommand = new MySqlCommand(deleteQuery, connection);
                deleteCommand.Parameters.AddWithValue("@IDFormaservicio", IDFormaservicio);
                await deleteCommand.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el servicio: {ex.Message}");
            }
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<FormaServicio> servicios, string nombreEmpresa)
        {
            try
            {
                using var package = new ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add("Catalogo Servicios");

                // Configuración del encabezado
                worksheet.Cells["A1"].Value = "Listado de forma de servicios";
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                worksheet.Cells[5, 1].Value = "IDFormaservicio";;
                worksheet.Cells[5, 3].Value = "Descripción";
              
                worksheet.Cells["A5:D5"].Style.Font.Bold = true;

                // Rellenar datos
                int row = 6;
                foreach (var servicio in servicios)
                {
                    worksheet.Cells[row, 1].Value = servicio.IDFormaservicio;
                    worksheet.Cells[row, 3].Value = servicio.Descripcion;
                    row++;
                }

                worksheet.Cells.AutoFitColumns();
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                return stream;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar el catálogo de servicios en Excel", ex);
            }
        }

        public async Task<byte[]> ObtenerLogotipoEmpresaAsync()
        {
            byte[] logotipo = null;

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string selectQuery = "SELECT Logo_Empresa FROM empresa";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                using var reader = await selectCommand.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    logotipo = (byte[])reader["Logo_Empresa"];
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el logotipo de la empresa: {ex.Message}");
            }

            return logotipo;
        }

        public async Task<string> ObtenerNombreEmpresaAsync()
        {
            string nombreEmpresa = null;

            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                string selectQuery = "SELECT Nombre_Empresa FROM empresa";

                using var selectCommand = new MySqlCommand(selectQuery, connection);
                using var reader = await selectCommand.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    nombreEmpresa = reader.GetString("Nombre_Empresa");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el nombre de la empresa: {ex.Message}");
            }

            return nombreEmpresa;
        }
    }
}
