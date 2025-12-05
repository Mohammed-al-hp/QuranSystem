using Microsoft.EntityFrameworkCore;
using QuranSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;

namespace QuranSystem.Data
{
    public class QuranSystemContext : IdentityDbContext
    {
        public QuranSystemContext([NotNull] DbContextOptions<QuranSystemContext> options)
            : base(options)
        {
        }

        // ******** الجداول الأساسية ********
        public DbSet<Halaqa> Halaqat { get; set; } = default!;
        public DbSet<Student> Students { get; set; } = default!;
        public DbSet<ProgressRecord> ProgressRecords { get; set; } = default!;

        // ******** الجداول الإضافية ********
        public DbSet<Teacher> Teachers { get; set; } = default!;
        public DbSet<Attendance> Attendance { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ******** أسماء الجداول ********
            modelBuilder.Entity<Halaqa>().ToTable("Halaqat");
            modelBuilder.Entity<Student>().ToTable("Students");
            modelBuilder.Entity<ProgressRecord>().ToTable("ProgressRecords");
            modelBuilder.Entity<Teacher>().ToTable("Teachers");
            modelBuilder.Entity<Attendance>().ToTable("Attendance");

            // ******** العلاقات ********

            // علاقة: الطالب → الحلقة (Many-to-One)
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Halaqa)
                .WithMany(h => h.Students)
                .HasForeignKey(s => s.HalaqaId)
                .OnDelete(DeleteBehavior.Cascade);

            // علاقة: تقدم الطالب → الطالب (Many-to-One)
            modelBuilder.Entity<ProgressRecord>()
                .HasOne(p => p.Student)
                .WithMany(s => s.ProgressRecords)
                .HasForeignKey(p => p.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // علاقة: الحضور → الطالب
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Attendance)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // علاقة: الحضور → الحلقة
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Halaqa)
                .WithMany(h => h.Attendance)
                .HasForeignKey(a => a.HalaqaId)
                .OnDelete(DeleteBehavior.NoAction);

            // علاقة: الحلقة → المعلم
            modelBuilder.Entity<Halaqa>()
                .HasOne(h => h.Teacher)
                .WithMany(t => t.Halaqat)
                .HasForeignKey(h => h.TeacherId)
                .OnDelete(DeleteBehavior.SetNull);

            // ******** إعدادات إضافية ********

            modelBuilder.Entity<Student>()
                .Property(s => s.Name)
                .HasMaxLength(150)
                .IsRequired();

            modelBuilder.Entity<Teacher>()
                .Property(t => t.Name)
                .HasMaxLength(150)
                .IsRequired();

            modelBuilder.Entity<Attendance>()
                .Property(a => a.Status)
                .HasMaxLength(20)
                .IsRequired();

            // ******** Seed Data (اختياري / يمكنك إبقاؤه أو حذفه) ********

            modelBuilder.Entity<Teacher>().HasData(
                new Teacher { Id = 1, Name = "الشيخ أحمد" }
            );

            modelBuilder.Entity<Halaqa>().HasData(
                new Halaqa { Id = 1, Name = "حلقة الفجر", TeacherId = 1 }
            );
        }
    }
}
