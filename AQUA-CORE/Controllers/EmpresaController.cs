using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AQUA_CORE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AQUA_CORE.Controllers
{
    public class EmpresaController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public EmpresaController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return _context.EmpresaContext != null ? 
                          View(_context.CBancos.ToList()) :
                          Problem("Entity set 'DbA8c8a1Aquan6Context.EmpresaContext'  is null.");
        }
        

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}