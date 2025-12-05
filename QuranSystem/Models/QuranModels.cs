using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuranSystem.Models
{
    // **********************************************
    // 4. نموذج بيانات المعلم (Teacher) - نموذج جديد
    // **********************************************
    public class Teacher
    {
        public int Id { get; set; }

        [Display(Name = "اسم المعلم")]
        [Required(ErrorMessage = "يجب إدخال اسم المعلم")]
        public string? Name { get; set; }

        [Display(Name = "رقم هاتف المعلم")]
        public string? Phone { get; set; }

        [Display(Name = "البريد الإلكتروني")]
        [EmailAddress]
        public string? Email { get; set; }

        // خاصية للملاحة لعرض الحلقات التي يشرف عليها
        public List<Halaqa>? Halaqat { get; set; }
    }

    // **********************************************
    // 1. بيانات الحلقة (Halaqa) - تم التعديل
    // **********************************************
    public class Halaqa
    {
        public int Id { get; set; }

        [Display(Name = "اسم الحلقة")]
        [Required(ErrorMessage = "يجب إدخال اسم الحلقة")]
        public string? Name { get; set; }

        // تغيير: ربط الحلقة بالمعلم باستخدام المفتاح الخارجي
        [Display(Name = "المعلم المسؤول")]
        public int TeacherId { get; set; }

        [ForeignKey("TeacherId")]
        public Teacher? Teacher { get; set; } // خاصية الملاحة للمعلم

        [Display(Name = "المستوى")] // جديد: لتصنيف الحلقة (مبتدئ / متوسط / متقدم)
        public string? Level { get; set; }

        public List<Student>? Students { get; set; }
    }

    // **********************************************
    // 2. بيانات الطالب (Student) - تم التعديل
    // **********************************************
    public class Student
    {
        public int Id { get; set; }

        [Display(Name = "اسم الطالب")]
        [Required(ErrorMessage = "يجب إدخال اسم الطالب")]
        public string? Name { get; set; }

        // جديد: إضافة بيانات ولي الأمر
        [Display(Name = "اسم ولي الأمر")]
        public string? ParentName { get; set; }

        [Display(Name = "هاتف ولي الأمر")]
        public string? ParentPhone { get; set; }

        // جديد: خاصية لتجميع النقاط التحفيزية
        [Display(Name = "نقاط الإنجاز")]
        public int AchievementPoints { get; set; } = 0;

        [Display(Name = "الحلقة")]
        public int HalaqaId { get; set; }

        [ForeignKey("HalaqaId")]
        public Halaqa? Halaqa { get; set; }

        // خاصية للملاحة لتاريخ حضور الطالب
        public List<Attendance>? Attendances { get; set; }

        // خاصية للملاحة لتاريخ متابعة الطالب
        public List<ProgressRecord>? ProgressRecords { get; set; }
    }

    // **********************************************
    // 3. سجل المتابعة اليومي (ProgressRecord) - تم التعديل
    // **********************************************
    public class ProgressRecord
    {
        public int Id { get; set; }

        [Display(Name = "الطالب")]
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        [Display(Name = "تاريخ التسميع")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Now;

        [Display(Name = "نوع التسميع")] // جديد: (حفظ جديد / مراجعة)
        public string? Type { get; set; }

        [Display(Name = "السورة / الآيات")]
        public string? SurahAndAyat { get; set; }

        [Display(Name = "التقييم (درجة من 100)")] // تغيير نوع الحقل ليكون رقمي
        public int GradeScore { get; set; }

        [Display(Name = "ملاحظات المعلم")] // جديد: لإضافة تقييم مفصل
        public string? TeacherNotes { get; set; }
    }

    // **********************************************
    // 5. نموذج تتبع الحضور والغياب (Attendance) - نموذج جديد
    // **********************************************
    public class Attendance
    {
        public int Id { get; set; }

        [Display(Name = "الطالب")]
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        [Display(Name = "التاريخ")]
        [DataType(DataType.Date)]
        public DateTime SessionDate { get; set; } = DateTime.Now;

        [Display(Name = "حالة الحضور")] // (حاضر / غائب بعذر / غائب بدون عذر / متأخر)
        public string? Status { get; set; } = "حاضر";

        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }
    }
}