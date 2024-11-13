using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Layout;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Document = iText.Layout.Document;
using Table = iText.Layout.Element.Table;
using Cell = iText.Layout.Element.Cell;
using Border = iText.Layout.Borders.Border;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Image = iText.Layout.Element.Image;
using Microsoft.AspNetCore.Mvc.Rendering;
using AQUA_CORE.Models.Compras;
using AQUA_CORE.Servicios.Compras;
using System.Security.Claims;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
using AQUA_CORE.Servicios.Inventario;
using AQUA_CORE.Models.Padron;

using AQUA_CORE.ViewsModels;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using SIAAPI.Reportes;

namespace AQUA_CORE.Controllers.Compras
{
    public class OrdenCompraRequisicion : Controller
    {
        private readonly IRepositorioOrdenCompraRequisicion _repositorioOrdenCompraRequisicion;

        public OrdenCompraRequisicion(IRepositorioOrdenCompraRequisicion repositorioOrdenCompraRequisicion)

        {
            this._repositorioOrdenCompraRequisicion = repositorioOrdenCompraRequisicion;

        }


        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)


        {

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await _repositorioOrdenCompraRequisicion.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.IDOrdenCompra).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }



        public async Task<IActionResult> Crear()
        {

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(ordencomprarequisicion modeloordencomprarequisicion)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloordencomprarequisicion);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            _repositorioOrdenCompraRequisicion.CrearAsync(modeloordencomprarequisicion);

            return RedirectToAction("Index");
        }


    }


}
