using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Models.Padron;
using AQUA_CORE.Servicios;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using OfficeOpenXml;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace AQUA_CORE.Controllers.Padron
{
    public class ConsultaSaldoUsuarioController : Controller
    {
        private readonly IRepositorioUsuario _repositorioVUsuario;

        private readonly IWebHostEnvironment _env;

        public ConsultaSaldoUsuarioController(IRepositorioUsuario repoVUsuario, IWebHostEnvironment env)
        {
            _repositorioVUsuario = repoVUsuario;
            _env = env;
        }

        // 👉 Método para consultar saldo
        public async Task<IActionResult> ConsultaSaldo(int cuenta = 0)
        {
            var usuario = await _repositorioVUsuario.ObtenerDetallePL(cuenta);
            return View(usuario);
        }

        // 👉 Método para iniciar el pago
        [HttpPost]
        public async Task<IActionResult> Pago(int cuenta, decimal monto)
        {
            // Ruta al certificado
            string cerPath = Path.Combine(_env.ContentRootPath, "certificados", "banorte.cer");

            // Generar JSON con los datos del pago
            string jsonData = GeneratePaymentJson(cuenta, monto);

            // Cifrar con el .cer
            string encryptedData = EncryptDataHybrid(jsonData, cerPath);

            // Simulación de envío a Banorte (cuando tengas endpoint se sustituye)
            using (var client = new HttpClient())
            {
                var values = new Dictionary<string, string>
                {
                    { "xmlreq", encryptedData }
                };

                // ⚠️ Cambia la URL por la de Banorte (pruebas o producción)
                var response = await client.PostAsync(
    "https://multicobros.banorte.com/internet/CIBV2/homepublico",
    new FormUrlEncodedContent(values)
);
                string responseString = await response.Content.ReadAsStringAsync();

                ViewBag.Respuesta = responseString;

                return RedirectToAction("ConsultaSaldo", new {cuenta=cuenta});
            }

            //return View();
        }

        [HttpPost]
        public IActionResult ConfirmarPago(string transactionId, string resultado)
        {
            if (resultado == "Aprobada")
            {
                // Actualizar estado en BD
                return RedirectToAction("ConsultaSaldo");
            }
            else
            {
                return View("ErrorPago");
            }
        }
        // 👉 Genera el JSON con datos del pago
        private string GeneratePaymentJson(int cuenta, decimal monto)
        {
            var data = new
            {
                merchantId = "09558097",         // Banorte te lo da
                user = "carreta85@gmail.com",        // tu usuario
                password = "Capash..25",              // tu contraseña
                mode = "AUT",                         // "AUT" pruebas, "PRD" producción
                controlNumber = $"Pago-{cuenta}-{DateTime.Now.ToShortDateString().Replace("/","")}",
                terminalId = "00000001",        // Banorte te lo da
                amount = monto.ToString("F2"),
                merchantName = "CAPASHH",
                merchantCity = "HUEJUTLA",
                lang = "ES"
            };

            return JsonConvert.SerializeObject(data);
        }
        // 👉 Método para cifrar con el certificado .cer
        private string EncryptDataHybrid(string jsonData, string cerPath)
        {
            // 1. Cargar certificado y obtener clave pública
            var cert = new X509Certificate2(System.IO.File.ReadAllBytes(cerPath));
            using var rsa = cert.GetRSAPublicKey();

            // 2. Generar clave AES
            using var aes = Aes.Create();
            aes.KeySize = 256;
            aes.GenerateKey();
            aes.GenerateIV();

            // 3. Cifrar los datos con AES
            byte[] encryptedData;
            using (var ms = new MemoryStream())
            using (var crypto = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
            using (var sw = new StreamWriter(crypto))
            {
                sw.Write(jsonData);
                sw.Flush();
                crypto.FlushFinalBlock();
                encryptedData = ms.ToArray();
            }

            // 4. Cifrar la clave AES con RSA
            byte[] encryptedKey = rsa.Encrypt(aes.Key, RSAEncryptionPadding.OaepSHA1);

            // 5. Combinar clave cifrada + IV + datos cifrados
            var result = new
            {
                Key = Convert.ToBase64String(encryptedKey),
                IV = Convert.ToBase64String(aes.IV),
                Data = Convert.ToBase64String(encryptedData)
            };

            return System.Text.Json.JsonSerializer.Serialize(result);

        }



        // 👉 Subida de Excel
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
        private string GetPublicKeyFromCer(string cerPath)
        {
            var cert = new X509Certificate2(System.IO.File.ReadAllBytes(cerPath));
            using (var rsa = cert.GetRSAPublicKey())
            {
                return rsa.ToXmlString(false); // Solo clave pública
            }
        }


       


    

       

    }
}
