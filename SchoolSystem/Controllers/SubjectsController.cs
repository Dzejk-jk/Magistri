using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolSystem.DTO;
using SchoolSystem.Services;

namespace SchoolSystem.Controllers {
    [Authorize(Roles = "Admin")]
    public class SubjectsController : Controller {
        private SubjectService _subjectService;
        public SubjectsController(SubjectService subjectService) {
            _subjectService = subjectService;
        }
        [HttpGet]
        public IActionResult Index() {
            var allSubjects = _subjectService.GetAll();
            return View(allSubjects);
        }

        [HttpGet]
        public IActionResult Create() {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync(SubjectDTO newSubject) {
            if (ModelState.IsValid) {
                await _subjectService.CreateSubjectAsync(newSubject);
                return RedirectToAction("Index");
            }
            return View();
            
        }

        [HttpGet]
        public async Task<IActionResult> EditAsync(int id) {
            var subjectToEdit = await _subjectService.GetByIdAsync(id);
            if (subjectToEdit == null) {
                return View("NotFound");
            }
            return View(subjectToEdit);
        }
        [HttpPost]
        public IActionResult Edit(SubjectDTO editedSubject) {
            _subjectService.UpdateSubject(editedSubject);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteAsync(int id) {
            var subjectToDelete = await _subjectService.GetByIdAsync(id);
            if (subjectToDelete == null) {
                return View("NotFound");
            }
            return View(subjectToDelete);
        }
        [HttpPost]
        public async Task<IActionResult> RemoveAsync(int id) {
            await _subjectService.RemoveAsync(id);
            return RedirectToAction("Index");
        }
    }
}
