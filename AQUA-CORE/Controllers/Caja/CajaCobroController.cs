using AQUA_CORE.ViewsModels.caja;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.Caja
{
    public class CajaCobroController : Controller
    {
        public IActionResult Index()
        {
            CajaViewModel X = new CajaViewModel();
            return View(X);
        }
    }


}
