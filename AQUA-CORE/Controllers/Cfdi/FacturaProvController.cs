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
using System.Security.Claims;
using AQUA_CORE.Servicios.Compras;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
using AQUA_CORE.Servicios.Inventario;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using AQUA_CORE.Servicios.Cfdi;


namespace AQUA_CORE.Controllers.Cfdi
{
    public class FacturaProvController : Controller
    {
        private readonly IRepositorioFacturaProv _facturaRepositorio;
        private readonly IRepositorioProveedores _repositorioProveedores;


        public FacturaProvController(IRepositorioFacturaProv facturaRepositorio, IRepositorioProveedores repositorioProveedores)
        {
            _facturaRepositorio = facturaRepositorio;
            _repositorioProveedores = repositorioProveedores;
        }

        public async Task<IActionResult> Index(string ticket, string estado, int idProveedor)
        {
            var facturas = await _facturaRepositorio.ObtenerFacturasAsync(ticket, estado, idProveedor);
            return View(facturas);
        }


      

        public async Task<IActionResult> Detalles(int idFactura)
        {
            var factura = await _facturaRepositorio.ObtenerDetalleAsync(idFactura);
            if (factura == null)
            {
                return NotFound();
            }
            return View(factura);
        }
    }
}
