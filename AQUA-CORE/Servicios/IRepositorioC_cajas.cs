using AQUA_CORE.Models;
using MySqlConnector;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using AQUA_CORE.Models.caja;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioC_cajas
    {
        Task CrearAsync(C_cajas objCaja);
        Task<IEnumerable<C_cajas>> ObtenerListado();
        Task<C_cajas> ObtenerDetalleAsync(int id);
        Task ModificarAsync(C_cajas objCaja);
        Task EliminarAsync(int id);
    }

    public class RepositorioC_cajas : IRepositorioC_cajas
    {
        private readonly string connectionString;

        public RepositorioC_cajas(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<C_cajas>> ObtenerListado()
        {
            List<C_cajas> listado = new List<C_cajas>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

					string selectQuery = "SELECT * FROM c_cajas order by IDCajas";

					using (var selectCommand = new MySqlCommand(selectQuery, connection))
					{
						using (var reader = await selectCommand.ExecuteReaderAsync())
						{
							while (await reader.ReadAsync())
							{
								C_cajas objcaja = new C_cajas
								{
									IDCajas = (int)reader["IDCajas"],
									Caja = reader["Caja"] as string,
									Serie = (string)reader["Serie"],
									Folio = (int)reader["Folio"]

								};

                                listado.Add(objCaja);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado: {ex.Message}");
            }

            return listado;
        }

        public async Task<C_cajas> ObtenerDetalleAsync(int id)
        {
            C_cajas cajaDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_cajas WHERE IDCajas = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", id);

						using (var reader = await selectCommand.ExecuteReaderAsync())
						{
							if (await reader.ReadAsync())
							{
								cajaDetalle = new C_cajas
								{
									IDCajas = (int)reader["IDCajas"],
									Caja = reader["Caja"] as string,
									Serie = (string)reader["Serie"],
									Folio = (int)reader["Folio"]
								};
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error al obtener el detalle del descuento: {ex.Message}");
			}

            return cajaDetalle;
        }

        public async Task CrearAsync(C_cajas objCaja)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

				string insertQuery = "INSERT INTO c_cajas (Caja, Serie, Folio) VALUES (@Caja, @Serie, @Folio)";

				using (var insertCommand = new MySqlCommand(insertQuery, connection))
				{
					insertCommand.Parameters.AddWithValue("@Caja", objcaja.Caja);
					insertCommand.Parameters.AddWithValue("@Serie", objcaja.Serie);
					insertCommand.Parameters.AddWithValue("@Folio", objcaja.Folio);

					await insertCommand.ExecuteNonQueryAsync();
				}
			}
		}

		 catch (Exception ex)
            {
                Console.WriteLine($"Error al crear caja: {ex.Message}");
            }
        }

        public async Task ModificarAsync(C_cajas objCaja)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

				string updateQuery = "UPDATE c_cajas SET Caja = @Caja, Serie = @Serie, Folio = @Folio WHERE IDCajas = @IDCajas";

				using (var updateCommand = new MySqlCommand(updateQuery, connection))
				{
					updateCommand.Parameters.AddWithValue("@Caja", objcaja.Caja);
					updateCommand.Parameters.AddWithValue("@Serie", objcaja.Serie);
					updateCommand.Parameters.AddWithValue("@Folio", objcaja.Folio);

					await updateCommand.ExecuteNonQueryAsync();
				}
			}
		}

		public async Task EliminarAsync(int IDCajas)
		{
			try
			{
				using (MySqlConnection connection = new MySqlConnection(connectionString))
				{
					await connection.OpenAsync();

					string deleteQuery = "DELETE FROM c_cajas WHERE IDCajas = @IDCajas";

					using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
					{
						deleteCommand.Parameters.AddWithValue("@IDCajas", IDCajas);
						await deleteCommand.ExecuteNonQueryAsync();
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error al eliminar la caja: {ex.Message}");
			}
		}

        public async Task EliminarAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM c_cajas WHERE IDCajas = @ID";

					using (var selectCommand = new MySqlCommand(selectQuery, connection))
					{
						using (var reader = await selectCommand.ExecuteReaderAsync())
						{
							if (await reader.ReadAsync())
							{
								logotipo = (byte[])reader["Logo_Empresa"];
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error al obtener el logotipo de la empresa: {ex.Message}");
			}

			return logotipo;
		}


		// Agregar una nueva función en el servicio para obtener el nombre de la empresa
		public async Task<string> ObtenerNombreEmpresaAsync()
		{
			string nombreEmpresa = null;

			try
			{
				Console.WriteLine("Intentando obtener el nombre de la empresa...");

				using (MySqlConnection connection = new MySqlConnection(connectionString))
				{
					await connection.OpenAsync();
					Console.WriteLine("Conexión abierta.");

					string selectQuery = "SELECT Nombre_Empresa FROM empresa ";
					Console.WriteLine("Query SQL: " + selectQuery);

					using (var selectCommand = new MySqlCommand(selectQuery, connection))
					{
						using (var reader = await selectCommand.ExecuteReaderAsync())
						{
							if (await reader.ReadAsync())
							{
								nombreEmpresa = reader.GetString("Nombre_Empresa");
								Console.WriteLine("Nombre de empresa obtenido: " + nombreEmpresa);
							}
							else
							{
								Console.WriteLine("No se encontraron filas en el resultado.");
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error al obtener el nombre de la empresa: {ex.Message}");
			}

			return nombreEmpresa;
		}
		public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<C_cajas> cajas, string nombreEmpresa)
		{
			try
			{
				using (var package = new ExcelPackage())
				{
					var worksheet = package.Workbook.Worksheets.Add("Catalogo Cajas");

					// Encabezado
					worksheet.Cells["A1"].Value = "Listado de Cajas";
					worksheet.Cells["A2"].Value = nombreEmpresa;
					worksheet.Cells["A3"].Value = DateTime.UtcNow.ToString("dd-MM-yyyy");

					// Encabezados de columnas
					worksheet.Cells[5, 1].Value = "IDCajas";
					worksheet.Cells[5, 2].Value = "Caja";
					worksheet.Cells[5, 3].Value = "Serie";
					worksheet.Cells[5, 4].Value = "Folio";

					// Estilo
					worksheet.Cells["A1:C1"].Style.Font.Bold = true;
					worksheet.Cells["A5:C5"].Style.Font.Bold = true;

					// Datos
					int row = 6;
					foreach (var caja in cajas)
					{
						worksheet.Cells[row, 1].Value = caja.IDCajas;
						worksheet.Cells[row, 2].Value = caja.Caja;
						worksheet.Cells[row, 3].Value = caja.Serie;
						worksheet.Cells[row, 1].Value = caja.Folio;
						row++;
					}

					worksheet.Cells.AutoFitColumns();

					var stream = new MemoryStream();
					package.SaveAs(stream);
					stream.Position = 0;

					return stream;
				}
			}
			catch (Exception ex)
			{
				throw new Exception("Error al generar el catálogo de cajas en Excel", ex);
			}
		}
	}
}
