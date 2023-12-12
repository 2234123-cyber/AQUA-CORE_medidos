using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Models;

namespace AQUA_CORE.Controllers.CatalogTax
{
    public class CBancoesController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;

        public CBancoesController(DbA8c8a1Aquan6Context context)
        {
            _context = context;
        }

        // GET: CBancoes
        List<CBanco> listOfBanc;
        public IActionResult Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listOfBanc = _context.CBancos.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var banc = listOfBanc.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.CBancos.OrderBy(e => e.Idbanco).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(banc);
            //Paginación
        }

        // GET: CBancoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CBancos == null)
            {
                return NotFound();
            }

            var cBanco = await _context.CBancos
                .FirstOrDefaultAsync(m => m.Idbanco == id);
            if (cBanco == null)
            {
                return NotFound();
            }

            return View(cBanco);
        }

        // GET: CBancoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CBancoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idbanco,ClaveBanco,Nombre,RazonSocial,Rfc")] CBanco cBanco)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cBanco);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cBanco);
        }

        // GET: CBancoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CBancos == null)
            {
                return NotFound();
            }

            var cBanco = await _context.CBancos.FindAsync(id);
            if (cBanco == null)
            {
                return NotFound();
            }
            return View(cBanco);
        }

        // POST: CBancoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idbanco,ClaveBanco,Nombre,RazonSocial,Rfc")] CBanco cBanco)
        {
            if (id != cBanco.Idbanco)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cBanco);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CBancoExists(cBanco.Idbanco))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(cBanco);
        }

        // GET: CBancoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CBancos == null)
            {
                return NotFound();
            }

            var cBanco = await _context.CBancos
                .FirstOrDefaultAsync(m => m.Idbanco == id);
            if (cBanco == null)
            {
                return NotFound();
            }

            return View(cBanco);
        }

        // POST: CBancoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CBancos == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.CBancos'  is null.");
            }
            var cBanco = await _context.CBancos.FindAsync(id);
            if (cBanco != null)
            {
                _context.CBancos.Remove(cBanco);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CBancoExists(int id)
        {
          return (_context.CBancos?.Any(e => e.Idbanco == id)).GetValueOrDefault();
        }
    }
}
