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
using Humanizer.Bytes;

namespace AQUA_CORE.Controllers
{
    public class EmpresasController : Controller
    {
        private readonly DbA8c8a1Aquan6Context _context;
        //
        private byte[] _myVariablelog;

        public EmpresasController(DbA8c8a1Aquan6Context context)
        {
            _context = context;

        }

        // GET: Empresas
        List<Empresa> listEmp;
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            listEmp = _context.Empresa.ToList();

            //Paginación
            //var usuarios1 = _context.TaxRegimes.ToList();
            var emp = listEmp.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = _context.Empresa.OrderBy(e => e.Cod_Empresa).Count(); // Total number of elements




            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            return View(emp);
            //Paginación
        }
        

        // GET: Empresas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Empresa == null)
            {
                return NotFound();
            }

            var empresa = await _context.Empresa
                .FirstOrDefaultAsync(m => m.Cod_Empresa == id);
            if (empresa == null)
            {
                return NotFound();
            }

            return View(empresa);
        }

        // GET: Empresas/Create
        public IActionResult Create()
        {

            return View();
        }

        // POST: Empresas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Empresa empresa, IFormFile imagenFile)
        {
            
            byte[] bytes;
            if (empresa.File != null && empresa.Nombre_Empresa != null)
            {
                using (Stream fs = empresa.File.OpenReadStream())
                {
                    using(BinaryReader br = new(fs))
                    {
                        bytes = br.ReadBytes((int)fs.Length);
                        //empresa.Logo_Empresa = Convert.ToBase64String(bytes, 0, bytes.Length);
                        empresa.Logo_Empresa = bytes;

                        _context.Empresa.Add(empresa);
                        _context.SaveChanges();
                        return RedirectToAction("Index");

                    }
                }
            }
            else
            {
                return BadRequest();
            }

        }

        // GET: Empresas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Empresa == null)
            {
                return NotFound();
            }

            var empresa = await _context.Empresa.FindAsync(id);
            var hol = Convert.ToBase64String(empresa.Logo_Empresa);
            ViewBag.Empresa1 = hol;
            if (empresa == null)
            {
                return NotFound();
            }
            return View(empresa);
        }

        // POST: Empresas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Cod_Empresa,Nombre_Empresa,Nom_Admin_Empresa,Domicilio_Empresa,Colonia_Empresa,Poblacion_Empresa,Provincia_Empresa,Cod_Postal_Empresa,Email_Empresa,RFC_Empresa,Siglas_Empresa,Logo_Empresa,Folio_OrdTrabajo,File")] Empresa empresa)
        {
            if (id != empresa.Cod_Empresa)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    byte[] bytes;
                    if (empresa.File != null && empresa.Nombre_Empresa != null)
                    {
                        using (Stream fs = empresa.File.OpenReadStream())
                        {
                            using (BinaryReader br = new(fs))
                            {
                                bytes = br.ReadBytes((int)fs.Length);
                                //empresa.Logo_Empresa = Convert.ToBase64String(bytes, 0, bytes.Length);
                                empresa.Logo_Empresa = bytes;

                                _context.Update(empresa);
                                await _context.SaveChangesAsync();

                            }
                        }
                    }
                    else
                    {
                        return BadRequest();
                        

                        

                    }
                    
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmpresaExists(empresa.Cod_Empresa))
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
            return View(empresa);
        }

        // GET: Empresas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Empresa == null)
            {
                return NotFound();
            }

            var empresa = await _context.Empresa
                .FirstOrDefaultAsync(m => m.Cod_Empresa == id);
            if (empresa == null)
            {
                return NotFound();
            }

            return View(empresa);
        }

        // POST: Empresas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Empresa == null)
            {
                return Problem("Entity set 'DbA8c8a1Aquan6Context.Empresa'  is null.");
            }
            var empresa = await _context.Empresa.FindAsync(id);
            if (empresa != null)
            {
                _context.Empresa.Remove(empresa);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmpresaExists(int id)
        {
          return (_context.Empresa?.Any(e => e.Cod_Empresa == id)).GetValueOrDefault();
        }
    }
}
