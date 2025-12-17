using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolSystem.DTO;
using SchoolSystem.Services;

namespace SchoolSystem.Controllers {
    [Authorize]
    public class GradesController : Controller {
        private GradeService _gradeService;
        public GradesController(GradeService gradeService) {
            _gradeService = gradeService;
        }

        [HttpGet]
        public IActionResult Index() {
            IEnumerable<GradeDTO> allGrades = new List<GradeDTO>();
            if (User.Identity.IsAuthenticated && User.IsInRole("Student")) {
                allGrades = _gradeService.GetForStudent(User.Identity.Name);
            } else if (User.Identity.IsAuthenticated && (User.IsInRole("Admin") || User.IsInRole("Teacher"))) {
                allGrades = _gradeService.GetAll();
            }
            return View(allGrades);
        }

        [Authorize(Roles = "Admin, Teacher")]
        [HttpGet]
        public IActionResult Create() {
            var dropdownsData = _gradeService.GetGradesDropdownsData();
            //ViewBag.Students = new SelectList(dropdownsData.Students, "Id", "FullName");
            ViewBag.Subjects = new SelectList(dropdownsData.Subjects, "Id", "Name");
            ViewData["Students"] = new SelectList(dropdownsData.Students, "Id", "FullName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync(GradeDTO gradeDTO) {
            await _gradeService.CreateAsync(gradeDTO);
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin, Teacher")]
        [HttpGet]
        public async Task<IActionResult> EditAsync(int id) {
            var dropdownsData = _gradeService.GetGradesDropdownsData();
            //ViewBag.Students = new SelectList(dropdownsData.Students, "Id", "FullName");
            ViewBag.Subjects = new SelectList(dropdownsData.Subjects, "Id", "Name");
            ViewData["Students"] = new SelectList(dropdownsData.Students, "Id", "FullName");
            GradeDTO gradeToEdit = await _gradeService.GetByIdAsync(id);
            if (gradeToEdit == null) {
                return View("NotFound");
            }
            return View(gradeToEdit);
        }
        [HttpPost]
        public async Task<IActionResult> EditAsync(GradeDTO gradeDTO) {
            await _gradeService.UpdateAsync(gradeDTO);
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin, Teacher")]
        [HttpGet]
        public async Task<IActionResult> DeleteAsync(int id) {
            GradeDTO gradeToDelete = await _gradeService.GetByIdAsync(id);
            if (gradeToDelete == null) {
                return View("NotFound");
            }
            return View(gradeToDelete);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id) {
            await _gradeService.Remove(id);
            return RedirectToAction("Index");
        }
    }
}
