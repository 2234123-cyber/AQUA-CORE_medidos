using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Models.Padron;
using AQUA_CORE.Servicios;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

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
            var usuario = await _repositorioVUsuario.ObtenerDetalleVporcuentaAsync(cuenta);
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
                terminalId = "12345",
                amount = monto.ToString("F2"),
                merchantName = "Mi Comercio",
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
    }
}
