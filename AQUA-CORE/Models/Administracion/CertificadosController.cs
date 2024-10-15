using AQUA_CORE.Administracion;
using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.Administracion
{
    public class CertificadosController : Controller
    {
        private readonly IRepositoriocCertificados _repositorioCertificados;
        

        public CertificadosController(IRepositoriocCertificados repositorioCertificados)
        {
            _repositorioCertificados = repositorioCertificados;
           
        }

        public async Task<IActionResult> Inventario(int? page)
        {
            var certificados = await _repositorioCertificados.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedCertificados = certificados
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(certificados.Count() / (double)pageSize);

            return View(pagedCertificados);
        }




        public async Task<IActionResult> Index(int? page)
        {
            var certificados = await _repositorioCertificados.ObtenerListado();

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedcertificados = certificados
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(certificados.Count() / (double)pageSize);

            return View(pagedcertificados);
        }

        
        // GET: Certificados/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var certificados = await _repositorioCertificados.ObtenerDetalleAsync(id);
            if (certificados == null)
            {
                return NotFound();
            }

            return View(certificados);
        }

        

        // GET: Almacenes/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var certificados = await _repositorioCertificados.ObtenerDetalleAsync(id);
            if (certificados == null)
            {
                return NotFound();
            }

            return View(certificados);
        }

        

        
        

    }
}
