using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OdevlendirmeUygulamasi.Data;
using OdevlendirmeUygulamasi.Models;
using OdevlendirmeUygulamasi.ViewModels;

namespace OdevlendirmeUygulamasi.Controllers
{
    [Authorize(Roles = UserRoles.Teacher)]
    public class TeacherController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TeacherController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Öğretmen ana sayfası
        public async Task<IActionResult> Index()
        {
            string? userId = _userManager.GetUserId(User);

            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);

            if (teacher == null)
                return NotFound();

            var homeworks = await _context.Homeworks
                .Include(h => h.Course)
                .Include(h => h.Classroom)
                .Where(h => h.TeacherId == teacher.Id)
                .OrderByDescending(h => h.AssignedDate)
                .ToListAsync();

            return View(homeworks);
        }

        // Ödev oluşturma - GET
        [HttpGet]
        public async Task<IActionResult> CreateHomework()
        {
            string? userId = _userManager.GetUserId(User);

            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.UserId == userId);

            if (teacher == null)
                return NotFound();

            var model = new HomeworkCreateViewModel();

            await LoadDropdowns(model, teacher.Id);

            return View(model);
        }

        // Ödev oluşturma - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateHomework(
            HomeworkCreateViewModel model)
        {
            string? userId = _userManager.GetUserId(User);

            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.UserId == userId);

            if (teacher == null)
                return NotFound();

            // Öğretmenin bu derse atanmış olduğunu kontrol et
            bool courseAssigned = model.CourseId.HasValue &&
                await _context.TeacherCourses.AnyAsync(tc =>
                    tc.TeacherId == teacher.Id &&
                    tc.CourseId == model.CourseId.Value);

            if (!courseAssigned)
            {
                ModelState.AddModelError(
                    "CourseId",
                    "Bu ders size atanmamış."
                );
            }

            bool classroomExists = model.ClassroomId.HasValue &&
                await _context.Classrooms.AnyAsync(c =>
                    c.Id == model.ClassroomId.Value);

            if (!classroomExists)
            {
                ModelState.AddModelError(
                    "ClassroomId",
                    "Geçerli bir sınıf seçiniz."
                );
            }

            if (model.DueDate.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    "DueDate",
                    "Teslim tarihi bugünden önce olamaz."
                );
            }

            if (ModelState.IsValid)
            {
                var students = await _context.Students
                    .Where(s => s.ClassroomId == model.ClassroomId!.Value)
                    .ToListAsync();

                if (students.Count == 0)
                {
                    ModelState.AddModelError(
                        "ClassroomId",
                        "Seçilen sınıfta kayıtlı öğrenci bulunmuyor."
                    );
                }
                else
                {
                    await using var transaction =
                        await _context.Database.BeginTransactionAsync();

                    var homework = new Homework
                    {
                        Title = model.Title.Trim(),
                        Description = model.Description.Trim(),
                        AssignedDate = DateTime.Now,
                        DueDate = model.DueDate.Date,
                        TeacherId = teacher.Id,
                        CourseId = model.CourseId!.Value,
                        ClassroomId = model.ClassroomId!.Value
                    };

                    _context.Homeworks.Add(homework);

                    await _context.SaveChangesAsync();

                    // Sınıftaki her öğrenciye ayrı takip kaydı oluştur
                    foreach (var student in students)
                    {
                        _context.HomeworkAssignments.Add(
                            new HomeworkAssignment
                            {
                                HomeworkId = homework.Id,
                                StudentId = student.Id,
                                IsCompleted = null,
                                TeacherComment = null,
                                StatusDate = null
                            }
                        );
                    }

                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    TempData["Success"] =
                        "Ödev oluşturuldu ve sınıftaki öğrencilere atandı.";

                    return RedirectToAction(nameof(Index));
                }
            }

            await LoadDropdowns(model, teacher.Id);

            return View(model);
        }

        // Öğretmenin yalnızca kendisine atanmış derslerini getir
        private async Task LoadDropdowns(
            HomeworkCreateViewModel model,
            int teacherId)
        {
            model.Courses = await _context.TeacherCourses
                .Where(tc => tc.TeacherId == teacherId)
                .Include(tc => tc.Course)
                .OrderBy(tc => tc.Course!.Name)
                .Select(tc => new SelectListItem
                {
                    Value = tc.CourseId.ToString(),
                    Text = tc.Course!.Name
                })
                .ToListAsync();

            model.Classrooms = await _context.Classrooms
                .OrderBy(c => c.Grade)
                .ThenBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Grade + ". Sınıf - " + c.Name
                })
                .ToListAsync();
        }
    }
}
