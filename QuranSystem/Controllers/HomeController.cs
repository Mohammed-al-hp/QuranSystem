using Microsoft.AspNetCore.Mvc;
using QuranSystem.Models;
using QuranSystem.Data; // يجب أن يكون هذا السطر موجوداً
using Microsoft.EntityFrameworkCore; // يجب أن يكون هذا السطر موجوداً

namespace QuranSystem.Controllers
{
    // تأكد أن المتحكم يستخدم الـ DbContext
    public class HomeController : Controller
    {
        private readonly QuranSystemContext _context;

        // المُنشئ (Constructor) لتضمين قاعدة البيانات
        public HomeController(QuranSystemContext context)
        {
            _context = context;
        }

        // دالة عرض لوحة التحكم
        public async Task<IActionResult> Index()
        {
            // 1. حساب الإحصائيات العلوية (Top Statistics)

            // عدد الحلقات النشطة
            var activeHalaqatCount = await _context.Halaqat.CountAsync();

            // عدد الطلاب
            var studentsCount = await _context.Students.CountAsync();

            // عدد المعلمين (نحسب عدد الأسماء الفريدة للمعلمين)
            var teachersCount = await _context.Halaqat
                .Where(h => h.TeacherName != null)
                .Select(h => h.TeacherName)
                .Distinct()
                .CountAsync();

            // 2. جلب الحلقات النشطة للقائمة السفلية
            var activeHalaqat = await _context.Halaqat
                .OrderBy(h => h.Name)
                .Take(5) // لعرض أول 5 حلقات فقط في القائمة السفلية
                .ToListAsync();

            // 3. بناء بيانات الرسم البياني (بيانات وهمية مؤقتاً)
            var progressData = new List<ProgressSummary>
            {
                new ProgressSummary { Month = "يناير", MemorizationScore = 45 },
                new ProgressSummary { Month = "فبراير", MemorizationScore = 60 },
                new ProgressSummary { Month = "مارس", MemorizationScore = 80 },
                new ProgressSummary { Month = "أبريل", MemorizationScore = 95 },
                new ProgressSummary { Month = "مايو", MemorizationScore = 120 }
            };

            // 4. بناء نموذج العرض (ViewModel)
            var viewModel = new DashboardViewModel
            {
                ActiveHalaqatCount = activeHalaqatCount,
                StudentsCount = studentsCount,
                TeachersCount = teachersCount,
                ActiveHalaqat = activeHalaqat,
                ProgressData = progressData
            };

            return View(viewModel);
        }

        // *************** لا تنسَ إضافة المُنشئ (Constructor) إذا لم يكن موجوداً ***************
        // يجب أن تتأكد أن المتحكم يحتوي على المُنشئ التالي لاستقبال DbContext:
        /*
        private readonly QuranSystemContext _context; 
        public HomeController(QuranSystemContext context)
        {
            _context = context;
        }
        */
        // **********************************************************************************

        // ... دالة Privacy() و Error() موجودة بالأسفل ...

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}