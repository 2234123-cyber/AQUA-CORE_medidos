using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers
{
    public class SectoresController : Controller
    {
        private readonly IRepositorioSectores repositorioSectores;

        public SectoresController(IRepositorioSectores repositorioSectores)
        {
            this.repositorioSectores = repositorioSectores;
        }

        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            try
            {
                var listadoSectores = repositorioSectores.ObtenerListado().Result;

                var elementosPag = listadoSectores.Skip((page - 1) * pageSize).Take(pageSize);

                int count = listadoSectores.Count();

                ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
                ViewBag.CurrentPage = page;

                return View(elementosPag);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al cargar la lista de sectores: {ex.Message}";
                return View("Error");
            }
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> EliminarConfirmar(string claveSec)
        {
            try
            {
                // Obtener los detalles del sector antes de eliminarlo
                var sector = await repositorioSectores.ObtenerPorClaveAsync(claveSec);

                if (sector == null)
                {
                    return NotFound();
                }

                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }


        [HttpPost]
        public async Task<IActionResult> EliminarAsync(string claveSec)
        {
            try
            {
                var sector = await repositorioSectores.ObtenerPorClaveAsync(claveSec);

                if (sector == null)
                {
                    return NotFound();
                }

                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el sector: {ex.Message}";
                return View("Error");
            }
        }



        public async Task<IActionResult> Detalles(string claveSec)
        {
            try
            {
                var sector = repositorioSectores.ObtenerPorClaveAsync(claveSec).Result;
                if (sector == null)
                {
                    return NotFound();
                }

                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al obtener detalles del sector: {ex.Message}";
                return View("Error");
            }
        }

        // Agregar la acción Editar al controlador SectoresController
        public async Task<IActionResult> Editar(string claveSec)
        {
            try
            {
                //Mostrar datos para editar
                var sector = await repositorioSectores.ObtenerPorClaveAsync(claveSec);

                if (sector == null)
                {
                    return NotFound(); // Devuelve una respuesta 
                }

                // Devuelve la vista Editar.cshtml con los datos del sector obtenidos
                return View(sector);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al obtener detalles del sector: {ex.Message}";
                return View("Error");
            }
        }

    }
}