using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OdevlendirmeUygulamasi.Data;
using OdevlendirmeUygulamasi.Models;
using OdevlendirmeUygulamasi.ViewModels;

namespace OdevlendirmeUygulamasi.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public IActionResult Index()
        {
            return View();
        }

        #region Teachers
        // Öğretmenleri listele
        public async Task<IActionResult> Teachers()
        {
            var teachers = await _context.Teachers
                .Include(t => t.User)
                .ToListAsync();

            return View(teachers);
        }

        // Öğretmen ekleme sayfası
        [HttpGet]
        public IActionResult CreateTeacher()
        {
            return View();
        }

        // Öğretmen ekleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTeacher(
            TeacherCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var existingUser = await _userManager.FindByEmailAsync(model.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "Bu e-posta adresi zaten kayıtlı.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(
                user, model.Password);

            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(
                user, UserRoles.Teacher);

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }

            var teacher = new Teacher
            {
                UserId = user.Id
            };

            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Öğretmen başarıyla eklendi.";

            return RedirectToAction(nameof(Teachers));
        }

        // Öğretmen silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            var teacher = await _context.Teachers
                .Include(t => t.User)
                .Include(t => t.TeacherCourses)
                .Include(t => t.Homeworks)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null)
                return NotFound();

            // Ders veya ödev bağlantısı olan öğretmeni şimdilik sildirmiyoruz.
            if (teacher.TeacherCourses.Any() || teacher.Homeworks.Any())
            {
                TempData["Error"] =
                    "Bu öğretmenin ders veya ödev bağlantıları var. Önce bu bağlantıları kaldırmalısınız.";

                return RedirectToAction(nameof(Teachers));
            }

            var user = teacher.User;

            _context.Teachers.Remove(teacher);
            await _context.SaveChangesAsync();

            if (user != null)
            {
                var deleteResult = await _userManager.DeleteAsync(user);

                if (!deleteResult.Succeeded)
                {
                    TempData["Error"] =
                        "Öğretmen profili silindi ancak kullanıcı hesabı silinemedi: " +
                        string.Join(", ", deleteResult.Errors.Select(e => e.Description));

                    return RedirectToAction(nameof(Teachers));
                }
            }

            TempData["Success"] = "Öğretmen silindi.";

            return RedirectToAction(nameof(Teachers));
        }


        #endregion

        #region Students
        // Öğrenci listesi
        public async Task<IActionResult> Students()
        {
            var students = await _context.Students
                .Include(s => s.User)
                .Include(s => s.Classroom)
                .OrderBy(s => s.StudentNumber)
                .ToListAsync();

            return View(students);
        }

        // Öğrenci ekleme sayfası
        [HttpGet]
        public async Task<IActionResult> CreateStudent()
        {
            await LoadClassrooms();
            return View();
        }

        // Öğrenci ekleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStudent(
            StudentCreateViewModel model)
        {
            if (model.ClassroomId.HasValue)
            {
                var classroomExists = await _context.Classrooms
                    .AnyAsync(c => c.Id == model.ClassroomId.Value);

                if (!classroomExists)
                {
                    ModelState.AddModelError(
                        nameof(model.ClassroomId),
                        "Seçilen sınıf bulunamadı.");
                }
            }

            if (await _context.Students.AnyAsync(
                s => s.StudentNumber == model.StudentNumber))
            {
                ModelState.AddModelError(
                    nameof(model.StudentNumber),
                    "Bu öğrenci numarası zaten kullanılıyor.");
            }

            if (await _userManager.FindByEmailAsync(model.Email) != null)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Bu e-posta adresi zaten kayıtlı.");
            }

            if (!ModelState.IsValid)
            {
                await LoadClassrooms(model.ClassroomId);
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(
                user, model.Password);

            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                await LoadClassrooms(model.ClassroomId);
                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(
                user, UserRoles.Student);

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                await LoadClassrooms(model.ClassroomId);
                return View(model);
            }

            var student = new Student
            {
                UserId = user.Id,
                StudentNumber = model.StudentNumber,
                ClassroomId = model.ClassroomId!.Value
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Öğrenci başarıyla eklendi.";

            return RedirectToAction(nameof(Students));
        }

        // Sınıfları forma yükleyen yardımcı metot
        private async Task LoadClassrooms(int? selectedClassroomId = null)
        {
            ViewBag.Classrooms = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                await _context.Classrooms
                    .OrderBy(c => c.Grade)
                    .ThenBy(c => c.Name)
                    .ToListAsync(),
                "Id",
                "Name",
                selectedClassroomId
            );
        }

        // Öğrenci silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students
                .Include(s => s.User)
                .Include(s => s.HomeworkAssignments)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            if (student.HomeworkAssignments.Any())
            {
                TempData["Error"] =
                    "Bu öğrencinin ödev kayıtları bulunduğu için silinemiyor.";

                return RedirectToAction(nameof(Students));
            }

            var user = student.User;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            if (user != null)
            {
                var result = await _userManager.DeleteAsync(user);

                if (!result.Succeeded)
                {
                    TempData["Error"] =
                        "Öğrenci profili silindi ancak kullanıcı hesabı silinemedi: " +
                        string.Join(", ", result.Errors.Select(e => e.Description));

                    return RedirectToAction(nameof(Students));
                }
            }

            TempData["Success"] = "Öğrenci başarıyla silindi.";

            return RedirectToAction(nameof(Students));
        }
        #endregion


        #region Classsrooms
        // Sınıfları listele
        public async Task<IActionResult> Classrooms()
        {
            var classrooms = await _context.Classrooms
                .Include(c => c.Students)
                .OrderBy(c => c.Grade)
                .ThenBy(c => c.Name)
                .ToListAsync();

            return View(classrooms);
        }

        // Yeni sınıf ekleme sayfası
        [HttpGet]
        public IActionResult CreateClassroom()
        {
            return View();
        }

        // Yeni sınıf kaydet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateClassroom(
            ClassroomViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var exists = await _context.Classrooms.AnyAsync(c =>
                c.Name == model.Name && c.Grade == model.Grade);

            if (exists)
            {
                ModelState.AddModelError(
                    "Name",
                    "Bu sınıf zaten kayıtlı.");

                return View(model);
            }

            var classroom = new Classroom
            {
                Name = model.Name,
                Grade = model.Grade
            };

            _context.Classrooms.Add(classroom);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Sınıf başarıyla oluşturuldu.";

            return RedirectToAction(nameof(Classrooms));
        }

        // Sınıf düzenleme sayfası
        [HttpGet]
        public async Task<IActionResult> EditClassroom(int id)
        {
            var classroom = await _context.Classrooms.FindAsync(id);

            if (classroom == null)
                return NotFound();

            var model = new ClassroomViewModel
            {
                Id = classroom.Id,
                Name = classroom.Name,
                Grade = classroom.Grade
            };

            return View(model);
        }

        // Sınıf düzenleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditClassroom(
            ClassroomViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var classroom = await _context.Classrooms.FindAsync(model.Id);

            if (classroom == null)
                return NotFound();

            var exists = await _context.Classrooms.AnyAsync(c =>
                c.Id != model.Id &&
                c.Name == model.Name &&
                c.Grade == model.Grade);

            if (exists)
            {
                ModelState.AddModelError(
                    "Name",
                    "Bu sınıf zaten kayıtlı.");

                return View(model);
            }

            classroom.Name = model.Name;
            classroom.Grade = model.Grade;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Sınıf bilgileri güncellendi.";

            return RedirectToAction(nameof(Classrooms));
        }

        // Sınıf silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteClassroom(int id)
        {
            var classroom = await _context.Classrooms
                .Include(c => c.Students)
                .Include(c => c.Homeworks)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (classroom == null)
                return NotFound();

            if (classroom.Students.Any() || classroom.Homeworks.Any())
            {
                TempData["Error"] =
                    "Bu sınıfa bağlı öğrenci veya ödev bulunduğu için sınıf silinemiyor.";

                return RedirectToAction(nameof(Classrooms));
            }

            _context.Classrooms.Remove(classroom);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Sınıf başarıyla silindi.";

            return RedirectToAction(nameof(Classrooms));
        }
        #endregion

        #region Courses
        // Dersleri listeleme
        public async Task<IActionResult> Courses()
        {
            var courses = await _context.Courses
                .Include(c => c.TeacherCourses)
                .Include(c => c.Homeworks)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(courses);
        }

        // Ders ekleme - GET
        public IActionResult CreateCourse()
        {
            return View();
        }

        // Ders ekleme - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCourse(CourseViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool exists = await _context.Courses
                .AnyAsync(c => c.Name.ToLower() == model.Name.Trim().ToLower());

            if (exists)
            {
                ModelState.AddModelError("Name", "Bu ders zaten kayıtlı.");
                return View(model);
            }

            var course = new Course
            {
                Name = model.Name.Trim()
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Courses));
        }

        // Ders düzenleme - GET
        public async Task<IActionResult> EditCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
                return NotFound();

            var model = new CourseViewModel
            {
                Id = course.Id,
                Name = course.Name
            };

            return View(model);
        }

        // Ders düzenleme - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCourse(CourseViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var course = await _context.Courses.FindAsync(model.Id);

            if (course == null)
                return NotFound();

            bool exists = await _context.Courses.AnyAsync(c =>
                c.Id != model.Id &&
                c.Name.ToLower() == model.Name.Trim().ToLower());

            if (exists)
            {
                ModelState.AddModelError("Name", "Bu ders adı başka bir kayıtta kullanılıyor.");
                return View(model);
            }

            course.Name = model.Name.Trim();

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Courses));
        }

        // Ders silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var course = await _context.Courses
                .Include(c => c.TeacherCourses)
                .Include(c => c.Homeworks)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
                return NotFound();

            if (course.TeacherCourses.Any() || course.Homeworks.Any())
            {
                TempData["Error"] =
                    "Bu derse öğretmen veya ödev bağlı olduğu için ders silinemez.";

                return RedirectToAction(nameof(Courses));
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Ders başarıyla silindi.";

            return RedirectToAction(nameof(Courses));
        }
        #endregion


        //Öğretmen Atanan dersler
        #region TeacherCourses
        // Öğretmen-ders atama sayfası
        [HttpGet]
        public async Task<IActionResult> TeacherCourses(int? teacherId)
        {
            var model = new TeacherCourseViewModel();

            model.Teachers = await _context.Teachers
                .Include(t => t.User)
                .Select(t => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.User!.FirstName + " " + t.User.LastName,
                    Selected = teacherId.HasValue && t.Id == teacherId.Value
                })
                .ToListAsync();

            model.Courses = await _context.Courses
                .OrderBy(c => c.Name)
                .Select(c => new CourseOptionViewModel
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync();

            if (teacherId.HasValue)
            {
                var teacherExists = await _context.Teachers
                    .AnyAsync(t => t.Id == teacherId.Value);

                if (!teacherExists)
                    return NotFound();

                model.TeacherId = teacherId.Value;

                model.SelectedCourseIds = await _context.TeacherCourses
                    .Where(tc => tc.TeacherId == teacherId.Value)
                    .Select(tc => tc.CourseId)
                    .ToListAsync();

                foreach (var course in model.Courses)
                {
                    course.IsSelected = model.SelectedCourseIds
                        .Contains(course.Id);
                }
            }

            return View(model);
        }


        // Öğretmen-ders atama işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TeacherCourses(TeacherCourseViewModel model)
        {
            var teacherExists = await _context.Teachers
                .AnyAsync(t => t.Id == model.TeacherId);

            if (!teacherExists)
                return NotFound();

            var selectedIds = model.SelectedCourseIds
                .Distinct()
                .ToHashSet();

            var validCourseIds = await _context.Courses
                .Where(c => selectedIds.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync();

            if (validCourseIds.Count != selectedIds.Count)
                return BadRequest("Geçersiz ders seçimi.");

            var existingAssignments = await _context.TeacherCourses
                .Where(tc => tc.TeacherId == model.TeacherId)
                .ToListAsync();

            // Artık seçili olmayan ders atamalarını kaldır
            var assignmentsToRemove = existingAssignments
                .Where(tc => !selectedIds.Contains(tc.CourseId))
                .ToList();

            _context.TeacherCourses.RemoveRange(assignmentsToRemove);

            // Yeni seçilen dersleri ekle
            var existingCourseIds = existingAssignments
                .Select(tc => tc.CourseId)
                .ToHashSet();

            foreach (var courseId in selectedIds)
            {
                if (!existingCourseIds.Contains(courseId))
                {
                    _context.TeacherCourses.Add(new TeacherCourse
                    {
                        TeacherId = model.TeacherId,
                        CourseId = courseId
                    });
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Öğretmen ders atamaları güncellendi.";

            return RedirectToAction(
                nameof(TeacherCourses),
                new { teacherId = model.TeacherId }
            );
        }
        #endregion
    }
}
