using System.ComponentModel.DataAnnotations;

namespace QuranSystem.Models
{
    public class Teacher
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "يرجى إدخال اسم المعلم")]
        [Display(Name = "اسم المعلم")]
        public string Name { get; set; }

        [Display(Name = "رقم الهاتف")]
        public string? Phone { get; set; }

        [Display(Name = "تاريخ التعيين")]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; } = DateTime.Now;

        // يمكننا لاحقاً ربط المعلم بحساب المستخدم في النظام (IdentityUser)
        [Display(Name = "البريد الإلكتروني (للدخول)")]
        public string? Email { get; set; }
    }
}