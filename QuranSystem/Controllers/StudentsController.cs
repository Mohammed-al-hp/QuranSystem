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
    public class StudentsController : Controller
    {
        private readonly QuranSystemContext _context;

        public StudentsController(QuranSystemContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> Index(string search)
        {
            var students = _context.Students
                .Include(s => s.Halaqa)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                students = students.Where(s =>
                    s.Name.Contains(search) ||
                    s.Phone.Contains(search));
            }

            return View(await students.ToListAsync());
        }

        // GET: Students/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _context.Students
                .Include(s => s.Halaqa)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            ViewData["HalaqaId"] = new SelectList(_context.Halaqat, "Id", "Name");
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Phone,HalaqaId")] Student student)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(student);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "تمت إضافة الطالب بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    TempData["Error"] = "حدث خطأ أثناء إضافة الطالب";
                }
            }

            ViewData["HalaqaId"] = new SelectList(_context.Halaqat, "Id", "Name", student.HalaqaId);
            return View(student);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            ViewData["HalaqaId"] = new SelectList(_context.Halaqat, "Id", "Name", student.HalaqaId);
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Phone,HalaqaId")] Student student)
        {
            if (id != student.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "تم تعديل بيانات الطالب بنجاح";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.Id))
                        return NotFound();
                    else
                        throw;
                }
                catch (Exception)
                {
                    TempData["Error"] = "حدث خطأ أثناء تعديل بيانات الطالب";
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["HalaqaId"] = new SelectList(_context.Halaqat, "Id", "Name", student.HalaqaId);
            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _context.Students
                .Include(s => s.Halaqa)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var student = await _context.Students.FindAsync(id);
                if (student != null)
                {
                    _context.Students.Remove(student);
                    TempData["Success"] = "تم حذف الطالب بنجاح";
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                TempData["Error"] = "تعذر حذف الطالب";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.Id == id);
        }
    }
}
