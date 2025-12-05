using System.Collections.Generic;
using QuranSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace QuranSystem.Models
{
    public class DashboardViewModel
    {
        // 1. الإحصائيات العلوية الأساسية (بدون تعديل)
        [Display(Name = "الحلقات النشطة")]
        public int ActiveHalaqatCount { get; set; }

        [Display(Name = "عدد المعلمين")]
        public int TeachersCount { get; set; }

        [Display(Name = "عدد الطلاب")]
        public int StudentsCount { get; set; }

        // --- إضافة ميزات جديدة لفعالية الإدارة والتحفيز ---

        // 2. بيانات التحفيز (أفضل الطلاب)
        [Display(Name = "أفضل طالب في الحفظ")]
        public StudentRanking? TopMemorizationStudent { get; set; }

        [Display(Name = "معدل الحضور العام")]
        public decimal AverageAttendancePercentage { get; set; } // لعرض مؤشر أداء المعلمين

        // 3. مؤشرات النجاح والرسوب
        [Display(Name = "نسبة النجاح الكلية")]
        public decimal SuccessRate { get; set; } // نسبة الطلاب الذين اجتازوا الاختبارات

        // 4. الإحصائيات المالية (اختياري)
        [Display(Name = "إجمالي الرسوم المحصلة")]
        [DataType(DataType.Currency)]
        public decimal TotalCollectedFees { get; set; }

        [Display(Name = "الرسوم المتأخرة")]
        [DataType(DataType.Currency)]
        public decimal PendingFees { get; set; }

        // 5. بيانات الرسم البياني (لا تعديل جوهري)
        public List<ProgressSummary>? ProgressData { get; set; }

        // 6. الحلقات النشطة للقائمة السفلية (لا تعديل جوهري)
        public List<Halaqa>? ActiveHalaqat { get; set; }
    }

    // نموذج جديد لتصنيف وعرض أفضل طالب
    public class StudentRanking
    {
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public int Score { get; set; } // مجموع نقاط الحفظ أو الإنجاز
    }

    // نموذج لبيانات الرسم البياني (لا تعديل جوهري)
    public class ProgressSummary
    {
        public string? Month { get; set; }
        public int MemorizationScore { get; set; }
    }
}