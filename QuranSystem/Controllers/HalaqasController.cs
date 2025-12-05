using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuranSystem.Data;
using QuranSystem.Models;
using Microsoft.AspNetCore.Authorization;

namespace QuranSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HalaqasController : Controller
    {
        private readonly QuranSystemContext _context;

        public HalaqasController(QuranSystemContext context)
        {
            _context = context;
        }

        // GET: Halaqas
        public async Task<IActionResult> Index(string search)
        {
            var halaqat = _context.Halaqat
                .Include(h => h.Teacher)
                .Include(h => h.Students)
                .AsQueryable();

            // 🔍 ميزة البحث
            if (!string.IsNullOrEmpty(search))
            {
                halaqat = halaqat.Where(h =>
                    h.Name.Contains(search) ||
                    h.Teacher.Name.Contains(search));
            }

            ViewData["Search"] = search;

            return View(await halaqat.ToListAsync());
        }

        // GET: Halaqas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var halaqa = await _context.Halaqat
                .Include(h => h.Teacher)
                .Include(h => h.Students)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (halaqa == null)
                return NotFound();

            return View(halaqa);
        }

        // GET: Halaqas/Create
        public IActionResult Create()
        {
            ViewData["TeacherId"] = new SelectList(_context.Teachers, "Id", "Name");
            return View();
        }

        // POST: Halaqas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,TeacherId")] Halaqa halaqa)
        {
            if (ModelState.IsValid)
            {
                _context.Add(halaqa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["TeacherId"] = new SelectList(_context.Teachers, "Id", "Name", halaqa.TeacherId);
            return View(halaqa);
        }

        // GET: Halaqas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var halaqa = await _context.Halaqat.FindAsync(id);
            if (halaqa == null)
                return NotFound();

            ViewData["TeacherId"] = new SelectList(_context.Teachers, "Id", "Name", halaqa.TeacherId);
            return View(halaqa);
        }

        // POST: Halaqas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,TeacherId")] Halaqa halaqa)
        {
            if (id != halaqa.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(halaqa);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HalaqaExists(halaqa.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["TeacherId"] = new SelectList(_context.Teachers, "Id", "Name", halaqa.TeacherId);
            return View(halaqa);
        }

        // GET: Halaqas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var halaqa = await _context.Halaqat
                .Include(h => h.Teacher)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (halaqa == null)
                return NotFound();

            return View(halaqa);
        }

        // POST: Halaqas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var halaqa = await _context.Halaqat.FindAsync(id);
            if (halaqa != null)
                _context.Halaqat.Remove(halaqa);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HalaqaExists(int id)
        {
            return _context.Halaqat.Any(e => e.Id == id);
        }
    }
}
