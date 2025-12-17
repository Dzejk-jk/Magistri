using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolSystem.DTO;
using SchoolSystem.Models;
using SchoolSystem.Services;
using System.Threading.Tasks;

namespace SchoolSystem.Controllers {
    [Authorize(Roles = "Teacher, Admin")]
    public class StudentsController : Controller {
        private StudentService _studentService;
        private UserManager<AppUser> _userManager;
        public StudentsController(StudentService studentService, UserManager<AppUser> userManager) {
            _studentService = studentService;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Index() {
            var allStudents = _studentService.GetAll();
            return View(allStudents);
        }

        [HttpGet]
        public IActionResult Search(string q) {
            IEnumerable<StudentDTO> studentsThatMatch = _studentService.FindStudentsByName(q);
            return View("Index", studentsThatMatch);
        }
        [HttpGet]
        public IActionResult CancelFilter() {
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Create() {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync(StudentDTO newStudent) {
            AppUser appUser = null;
            var result = await _userManager.CreateAsync(new AppUser {
                UserName = newStudent.FirstName,
                Email = $"{newStudent.FirstName}@{newStudent.FirstName}.cz"
            }, "Abcd1234");
            if (result.Succeeded) {
                appUser = await _userManager.FindByNameAsync(newStudent.FirstName);
                if (appUser != null) {
                    await _userManager.AddToRoleAsync(appUser, "Student");
                }
            }
            await _studentService.CreateStudentAsync(newStudent);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditAsync(int id) {
            var studentToEdit = await _studentService.GetByIdAsync(id);
            if (studentToEdit == null) {
                return View("NotFound");
            }
            return View(studentToEdit);
        }
        [HttpPost]
        public IActionResult Edit(StudentDTO editedStudent) {
            _studentService.UpdateStudent(editedStudent);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> DeleteAsync(int id) {
            var studentToDelete = await _studentService.GetByIdAsync(id);
            if (studentToDelete == null) {
                return View("NotFound");
            }
            return View(studentToDelete);
        }
        [HttpPost]
        public async Task<IActionResult> RemoveAsync(int id) {
            await _studentService.RemoveAsync(id);
            return RedirectToAction("Index");
        }
    }
}
