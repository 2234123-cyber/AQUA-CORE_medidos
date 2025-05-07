using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.ViewsModels.RH;
using AQUA_CORE.Servicios.RH;

namespace AQUA_CORE.Controllers
{
    public class CalendarioVacacionesController : Controller
    {
        private readonly IRepositorioVacacionesemp _repositorioVacacionesemp;

        public CalendarioVacacionesController(IRepositorioVacacionesemp repositorioVacacionesemp)
        {
            _repositorioVacacionesemp = repositorioVacacionesemp;
        }

        // Acción para mostrar el calendario de vacaciones
        [HttpGet("RH/CalendarioVacaciones/Index")]
        public async Task<IActionResult> Index(int anio, int mes)
        {
            mes = mes == 0 ? DateTime.Now.Month : mes;
            anio = anio == 0 ? DateTime.Now.Year : anio;

            ViewBag.Mes = mes;
            ViewBag.Anio = anio;

            var vacaciones = await _repositorioVacacionesemp.ObtenerListadoVacacionesCal(mes, anio);
            return View(vacaciones);
        }

    }
}

