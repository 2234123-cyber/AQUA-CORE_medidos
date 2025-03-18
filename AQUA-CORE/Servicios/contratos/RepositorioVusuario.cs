using AQUA_CORE.Models.Clientes;
using AQUA_CORE.Models.Padron;

using MySqlConnector;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioVUsuario
    {
       
     
        Task<Usuario> ObtenerUsuarioPorId(int idUsuario);
       
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<VUsuario> VUsuario, string nombreEmpresa);
       
    }

    public class RepositorioVUsuario : IRepositorioVUsuario
    {
        private readonly string connectionString;

        public RepositorioVUsuario(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

   

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<VUsuario> listaUsuarios, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Clientes");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:Z1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Clientes";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:Z2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:Z3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    string[] headers = new string[]
                    {
                "ID Usuario", "Cuenta", "Nombre", "Calle", "Colonia", "Municipio", "Estado", "País", "Código Postal",
                "Número Ext.", "Número Int.", "Referencias", "Teléfono", "Teléfono 2", "Email", "Región", "Ruta",
                "Giro", "Tarifa", "Latitud", "Longitud", "Ubicación", "Manzana", "Lote", "Estado Toma", "Material Calle",
                "Material Banqueta", "Material Toma", "Color Estado", "Mostrar", "Total"
                    };

                    for (int i = 0; i < headers.Length; i++)
                    {
                        worksheet.Cells[5, i + 1].Value = headers[i];
                    }

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells[$"A5:{(char)('A' + headers.Length - 1)}5"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }

                    // Rellenar la hoja de trabajo con los datos de los clientes
                    int row = 6;
                    foreach (var usuario in listaUsuarios)
                    {
                        worksheet.Cells[row, 1].Value = usuario.IDUsuario;
                        worksheet.Cells[row, 2].Value = usuario.Cuenta;
                        worksheet.Cells[row, 3].Value = usuario.Nombre;
                        worksheet.Cells[row, 4].Value = usuario.Calle;
                        worksheet.Cells[row, 5].Value = usuario.NombreAsentamiento;
                        worksheet.Cells[row, 6].Value = usuario.Municipio;
                        worksheet.Cells[row, 7].Value = usuario.Estado;
                        worksheet.Cells[row, 8].Value = usuario.Pais;
                        worksheet.Cells[row, 9].Value = usuario.Cp;
                        worksheet.Cells[row, 10].Value = usuario.NumExt;
                        worksheet.Cells[row, 11].Value = usuario.NumInt;
                        worksheet.Cells[row, 12].Value = usuario.Referencias;
                        worksheet.Cells[row, 13].Value = usuario.Telefono;
                        worksheet.Cells[row, 14].Value = usuario.Telefono2;
                        worksheet.Cells[row, 15].Value = usuario.Email;
                        worksheet.Cells[row, 16].Value = usuario.Region;
                        worksheet.Cells[row, 17].Value = usuario.Ruta;
                        worksheet.Cells[row, 18].Value = usuario.Giro;
                        worksheet.Cells[row, 19].Value = usuario.Tarifa;
                        worksheet.Cells[row, 20].Value = usuario.Latitud;
                        worksheet.Cells[row, 21].Value = usuario.Longitud;
                        worksheet.Cells[row, 22].Value = usuario.Ubicacion;
                        worksheet.Cells[row, 23].Value = usuario.Manzana;
                        worksheet.Cells[row, 24].Value = usuario.Lote;
                        worksheet.Cells[row, 25].Value = usuario.EstadoToma;
                        worksheet.Cells[row, 26].Value = usuario.MatCalle;
                        worksheet.Cells[row, 27].Value = usuario.Banqueta;
                        worksheet.Cells[row, 28].Value = usuario.Toma;
                        worksheet.Cells[row, 29].Value = usuario.Colorestado;
                        worksheet.Cells[row, 30].Value = usuario.Mostrar;
                        worksheet.Cells[row, 31].Value = usuario.Total;

                        row++;
                    }

                    // Ajustar el tamaño de las columnas
                    worksheet.Cells.AutoFitColumns();

                    // Guardar el paquete Excel en un flujo de memoria
                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    return stream;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar el catálogo de clientes en Excel", ex);
            }
        }


    }
}






