using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;
using Microsoft.Extensions.Hosting;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
using System.Drawing;
using System.IO;
using System.Text;
using iText.Commons.Actions.Contexts;
using AQUA_CORE.Servicios;
using SIAAPI.Reportes;

namespace AQUA_CORE.Controllers
{
    
        public class EmpresasController : Controller
        {
            private readonly IRespositorioDatosEmpresa _repositorioEmpresa;

            public EmpresasController(IRespositorioDatosEmpresa repositorioEmpresa)
            {
                _repositorioEmpresa = repositorioEmpresa;
            }

        [HttpGet("Empresas/Index")]
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
            {
            List<Empresa> listado = new List<Empresa>();

            var datosEmpresa = await _repositorioEmpresa.ObtenerDatosAsync();
            listado.Add(datosEmpresa);
                return View(listado);
            }

            // GET: Empresas/Detalles/5
            public async Task<IActionResult> Details(int id)
            {
                var empresa = await _repositorioEmpresa.ObtenerDatosSingletonAsync(id);

                if (empresa == null )
                {
                    return NotFound();
                }

                return View(empresa);
            }



            // GET: Empresas/Crear
            public IActionResult Crear()
            {
                return View();
            }

            // POST: Empresas/Crear
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Crear([Bind("CodEmpresa,NombreEmpresa,NomAdminEmpresa,DomicilioEmpresa,ColoniaEmpresa,PoblacionEmpresa,ProvinciaEmpresa,CodPostalEmpresa,EmailEmpresa,RFCEmpresa,SiglasEmpresa,LogoEmpresa,FolioOrdTrabajo,ManejaComboCalle,Activa,NombreRecibeDinero,NombreFirmaContrato,NombreDirectorComercial,NumeroDeCajas,SerieFactura,FolioFactura,FolioContrato,ContrComu")] Empresa empresa)
            {
                if (ModelState.IsValid)
                {
                    await _repositorioEmpresa.CrearEmpresa(empresa);
                    return RedirectToAction(nameof(Index));
                }
                return View(empresa);
            }

        //GET: Empresas/Editar/5
        //public async Task<IActionResult> Edit(int id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }



        //    var empresa = await _repositorioEmpresa.ObtenerDatosSingletonAsync(id);

        //    var colores = new ClsColoresReporte(empresa.ColorReporte).colores;

        //    ViewBag.colores = colores;



        //    if (empresa == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(empresa);
        //}

        public async Task<IActionResult> Edit(int id)
        {
            // Verifica que el ID sea válido
            if (id <= 0)
            {
                return NotFound();
            }

            // Obtén la información de la empresa
            var empresa = await _repositorioEmpresa.ObtenerDatosSingletonAsync(id);

            ViewBag.googleapikey = empresa.googlemapapikey;
            if (empresa == null)
            {
                return NotFound();
            }

            // Cargar todos los colores disponibles
            var coloresReporte = new List<ClsColoresReporte>();

            // Rellena la lista de colores usando el diccionario de colores
            foreach (string colorName in ClsColoresReporte.ColoresDict.Keys)
            {
                coloresReporte.Add(new ClsColoresReporte(colorName));
            }

            // Asignar la lista de colores al ViewBag
            ViewBag.colores = coloresReporte;

            // Retornar la vista con la información de la empresa
            return View(empresa);
        }





        // POST: Empresas/Editar/5
        [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Edit( Empresa empresa)
            {

            ViewBag.googleapikey = empresa.googlemapapikey;

                try
                    {
                if (empresa.NomAdminEmpresa== null)
                {
                    empresa.NomAdminEmpresa = " ";
                }
                if (empresa.NombreDirectorComercial == null)
                {
                    empresa.NombreDirectorComercial = " ";
                }

                if (empresa.NombreFirmaContrato == null)
                {
                    empresa.NombreFirmaContrato = " ";
                }

                if (empresa.SerieFactura == null)
                {
                    empresa.SerieFactura = " ";
                }

                if (empresa.NombreRecibeDinero == null)
                {
                    empresa.NombreRecibeDinero = " ";
                }



                bool actualizalogo = false;
                if (empresa.LogoEmpresa != null)
                {
                     actualizalogo = true;
                }


                await _repositorioEmpresa.EditarEmpresaAsync(empresa,actualizalogo);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error al editar la empresa: {ex.Message}");
                        return View(empresa);
                    }
                    return RedirectToAction(nameof(Index));
              
               
            }

       
    }
    }


