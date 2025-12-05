using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuranSystem.Data;
using QuranSystem.Models;
using Microsoft.AspNetCore.Authorization; // ⬅️ إضافة التضمين الضروري

namespace QuranSystem.Controllers
{
    // ⬅️ تقييد الوصول: هذا المتحكم متاح للمستخدمين الذين يحملون دور "Admin" أو "Teacher"
    [Authorize(Roles = "Admin,Teacher")]
    public class ProgressRecordsController : Controller
    {
        private readonly QuranSystemContext _context;

        public ProgressRecordsController(QuranSystemContext context)
        {
            _context = context;
        }

        // GET: ProgressRecords
        public async Task<IActionResult> Index()
        {
            var quranSystemContext = _context.ProgressRecords.Include(p => p.Student);
            return View(await quranSystemContext.ToListAsync());
        }

        // GET: ProgressRecords/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var progressRecord = await _context.ProgressRecords
                .Include(p => p.Student)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (progressRecord == null)
            {
                return NotFound();
            }

            return View(progressRecord);
        }

        // GET: ProgressRecords/Create
        public IActionResult Create()
        {
            // تحسين: عرض اسم الطالب بدلاً من Id
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Name");
            return View();
        }

        // POST: ProgressRecords/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StudentId,Date,SurahAndAyat,Grade")] ProgressRecord progressRecord)
        {
            if (ModelState.IsValid)
            {
                _context.Add(progressRecord);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // تحسين: عرض اسم الطالب بدلاً من Id
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Name", progressRecord.StudentId);
            return View(progressRecord);
        }

        // GET: ProgressRecords/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var progressRecord = await _context.ProgressRecords.FindAsync(id);
            if (progressRecord == null)
            {
                return NotFound();
            }
            // تحسين: عرض اسم الطالب بدلاً من Id
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Name", progressRecord.StudentId);
            return View(progressRecord);
        }

        // POST: ProgressRecords/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StudentId,Date,SurahAndAyat,Grade")] ProgressRecord progressRecord)
        {
            if (id != progressRecord.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(progressRecord);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProgressRecordExists(progressRecord.Id))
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
            // تحسين: عرض اسم الطالب بدلاً من Id
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Name", progressRecord.StudentId);
            return View(progressRecord);
        }

        // GET: ProgressRecords/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var progressRecord = await _context.ProgressRecords
                .Include(p => p.Student)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (progressRecord == null)
            {
                return NotFound();
            }

            return View(progressRecord);
        }

        // POST: ProgressRecords/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var progressRecord = await _context.ProgressRecords.FindAsync(id);
            if (progressRecord != null)
            {
                _context.ProgressRecords.Remove(progressRecord);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProgressRecordExists(int id)
        {
            return _context.ProgressRecords.Any(e => e.Id == id);
        }
    }
}