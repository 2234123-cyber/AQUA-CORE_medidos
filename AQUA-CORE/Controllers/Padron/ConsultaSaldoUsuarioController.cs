using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Models.Padron;
using AQUA_CORE.Servicios;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using OfficeOpenXml;

namespace AQUA_CORE.Controllers.Padron
{
    public class ConsultaSaldoUsuarioController : Controller
    {
        private readonly IRepositorioUsuario _repositorioVUsuario;

        public ConsultaSaldoUsuarioController(IRepositorioUsuario repoVUsuario)
        {
            _repositorioVUsuario = repoVUsuario;
        }

        // Método para consultar saldo
        public async Task<IActionResult> ConsultaSaldo(int cuenta = 0)
        {
            //var usuario = await _repositorioVUsuario.ObtenerDetalleVporcuentaAsync(cuenta);
            var usuario = await _repositorioVUsuario.ObtenerDetallePL(cuenta);
            return View(usuario);
        }

        // Método para iniciar el pago, genera la cadena cifrada y la pasa a la vista
        [HttpPost]
        public IActionResult Pago(int cuenta, decimal monto)
        {
            string publicKey = "CLAVE_PUBLICA_DE_BANORTE"; // Clave pública de Banorte
            string jsonData = GeneratePaymentJson(cuenta, monto);
            string encryptedData = EncryptData(jsonData, publicKey);

            ViewBag.EncryptedData = encryptedData;
            return View();
        }

        // Método para manejar la confirmación del pago
        [HttpPost]
        public IActionResult ConfirmarPago(string transactionId, string resultado)
        {
            if (resultado == "Aprobada")
            {
                // Lógica para actualizar el estado del pago en la base de datos
                return RedirectToAction("ConsultaSaldo");
            }
            else
            {
                return View("ErrorPago");
            }
        }

        // Genera la estructura JSON con los datos del pago
        private string GeneratePaymentJson(int cuenta, decimal monto)
        {
            //var usuario = await _repositorioVUsuario.ObtenerDetalleVporcuenta(cuenta);

            var data = new
            {
                merchantId = "TU_MERCHANT_ID",
                name = "USUARIO",
                password = "CONTRASEÑA",
                mode = "AUT", // "AUT" para pruebas, "PRD" para producción
                controlNumber = $"Pago-{cuenta}-{DateTime.Now.Ticks}",
                terminalId = "95580971",
                amount = monto.ToString("F2"),
                merchantName = "CAPASHH",
                merchantCity = "HUEJUTLA",
                lang = "ES"
            };

            return JsonConvert.SerializeObject(data);
        }

        // Método para cifrar los datos con RSA
        private string EncryptData(string jsonData, string publicKey)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(publicKey);
                byte[] encryptedData = rsa.Encrypt(Encoding.UTF8.GetBytes(jsonData), true);
                return Convert.ToBase64String(encryptedData);
            }
        }


        public IActionResult SubirExcel()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SubirExcel(IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
            {
                ViewBag.Mensaje = "Archivo no válido.";
                return View();
            }

            using (var stream = new MemoryStream())
            {
                await archivo.CopyToAsync(stream);

                // 👉 ACEPTA LA LICENCIA DE EPPLUS
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage(stream))
                {
                    var hoja = package.Workbook.Worksheets.FirstOrDefault();
                    if (hoja == null)
                    {
                        ViewBag.Mensaje = "No se encontró ninguna hoja en el archivo.";
                        return View();
                    }
                    await _repositorioVUsuario.EliminarTodosPagosAsync();

                    for (int row = 2; row <= hoja.Dimension.End.Row; row++)
                    {
                        var cuenta = hoja.Cells[row, 1].Text;
                        var nombre = hoja.Cells[row, 2].Text;
                        var direccion = hoja.Cells[row, 3].Text;
                        var totalTexto = hoja.Cells[row, 4].Text;

                        if (decimal.TryParse(totalTexto, out decimal total))
                        {
                            var pago = new pago_en_linea
                            {
                                cuenta = cuenta,
                                nombre = nombre,
                                direccion = direccion,
                                total = total
                            };

                            await _repositorioVUsuario.InsertarPagoAsync(pago);
                        }
                    }

                    ViewBag.Mensaje = "Archivo procesado correctamente.";
                }
            }

            return View();
        }

    }
}
