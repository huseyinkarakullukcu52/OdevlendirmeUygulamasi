using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OdevlendirmeUygulamasi.Models;

namespace OdevlendirmeUygulamasi.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options){}

        public DbSet<Classroom> Classrooms { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Student> Students { get; set; }

        public DbSet<Teacher> Teachers { get; set; }

        public DbSet<TeacherCourse> TeacherCourses { get; set; }

        public DbSet<Homework> Homeworks { get; set; }

        public DbSet<HomeworkAssignment> HomeworkAssignments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Sınıf - Öğrenci ilişkisi
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Classroom)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.ClassroomId)
                .OnDelete(DeleteBehavior.Restrict);

            // Öğretmen - Ders ilişkisi
            modelBuilder.Entity<TeacherCourse>()
                .HasOne(tc => tc.Teacher)
                .WithMany(t => t.TeacherCourses)
                .HasForeignKey(tc => tc.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TeacherCourse>()
                .HasOne(tc => tc.Course)
                .WithMany(c => c.TeacherCourses)
                .HasForeignKey(tc => tc.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Aynı öğretmen-ders eşleşmesi tekrar oluşturulamasın
            modelBuilder.Entity<TeacherCourse>()
                .HasIndex(tc => new { tc.TeacherId, tc.CourseId })
                .IsUnique();

            // Ödev - Öğretmen ilişkisi
            modelBuilder.Entity<Homework>()
                .HasOne(h => h.Teacher)
                .WithMany(t => t.Homeworks)
                .HasForeignKey(h => h.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ödev - Ders ilişkisi
            modelBuilder.Entity<Homework>()
                .HasOne(h => h.Course)
                .WithMany(c => c.Homeworks)
                .HasForeignKey(h => h.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ödev - Sınıf ilişkisi
            modelBuilder.Entity<Homework>()
                .HasOne(h => h.Classroom)
                .WithMany(c => c.Homeworks)
                .HasForeignKey(h => h.ClassroomId)
                .OnDelete(DeleteBehavior.Restrict);

            // Öğrenci - Ödev takip ilişkisi
            modelBuilder.Entity<HomeworkAssignment>()
                .HasOne(ha => ha.Student)
                .WithMany(s => s.HomeworkAssignments)
                .HasForeignKey(ha => ha.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HomeworkAssignment>()
                .HasOne(ha => ha.Homework)
                .WithMany(h => h.HomeworkAssignments)
                .HasForeignKey(ha => ha.HomeworkId)
                .OnDelete(DeleteBehavior.Restrict);

            // Aynı ödev aynı öğrenciye iki kez atanamasın
            modelBuilder.Entity<HomeworkAssignment>()
                .HasIndex(ha => new { ha.HomeworkId, ha.StudentId })
                .IsUnique();

            // Öğrenci - Kullanıcı ilişkisi
            modelBuilder.Entity<Student>()
                .HasOne(s => s.User)
                .WithOne()
                .HasForeignKey<Student>(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Öğretmen - Kullanıcı ilişkisi
            modelBuilder.Entity<Teacher>()
                .HasOne(t => t.User)
                .WithOne()
                .HasForeignKey<Teacher>(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Bir kullanıcıya yalnızca bir öğrenci veya öğretmen profili
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.UserId)
                .IsUnique();

            modelBuilder.Entity<Teacher>()
                .HasIndex(t => t.UserId)
                .IsUnique();
        }
    }
}