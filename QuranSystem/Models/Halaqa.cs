using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuranSystem.Models
{
    public class Halaqa
    {
        public int Id { get; set; }

        // اسم الحلقة
        [Required(ErrorMessage = "اسم الحلقة مطلوب")]
        [Display(Name = "اسم الحلقة")]
        public string Name { get; set; }

        // وصف مختصر
        [Display(Name = "وصف الحلقة")]
        public string? Description { get; set; }

        // نوع الحلقة (بنين - بنات)
        [Required]
        [Display(Name = "نوع الحلقة")]
        public string Gender { get; set; }  // Male - Female

        // مستوى الحلقة (مبتدئ - متوسط - متقدم)
        [Display(Name = "مستوى الحلقة")]
        public string? Level { get; set; }

        // وقت الحلقة
        [Required]
        [Display(Name = "وقت الحلقة")]
        public string Time { get; set; }  // صباحية / مسائية

        // تاريخ بداية الحلقة
        [Display(Name = "تاريخ البداية")]
        public DateTime? StartDate { get; set; }

        // موقع الحلقة
        [Display(Name = "موقع الحلقة")]
        public string? Location { get; set; }

        // ⬅️ ربط المعلم
        [Display(Name = "المعلم")]
        public int? TeacherId { get; set; }

        public Teacher? Teacher { get; set; }

        // ⬅️ قائمة الطلاب في الحلقة
        public ICollection<Student>? Students { get; set; }

        // ⬅️ سجلات التقدم الخاصة بالحلقة
        public ICollection<ProgressRecord>? ProgressRecords { get; set; }

        // ⬅️ سجلات الحضور
        public ICollection<Attendance>? AttendanceRecords { get; set; }
    }
}
