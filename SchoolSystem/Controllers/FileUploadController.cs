using Microsoft.AspNetCore.Mvc;
using SchoolSystem.DTO;
using SchoolSystem.Services;
using System.Globalization;
using System.Threading.Tasks;
using System.Xml;

namespace SchoolSystem.Controllers {
    public class FileUploadController : Controller {
        private StudentService _studentService;
        public FileUploadController(StudentService studentService) {
            _studentService = studentService;
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file) {
            string tempPath = Path.GetTempFileName();
            using (var stream = new FileStream(tempPath, FileMode.Create))
                await file.CopyToAsync(stream);

            var settings = new XmlReaderSettings {
                IgnoreWhitespace = true,
            };
            
            var students = new List<StudentDTO>();
            using (var reader = XmlReader.Create(tempPath, settings)) {
                while (reader.ReadToFollowing("Student")) {
                    reader.ReadToFollowing("Sex");
                    reader.Skip();
                    var student = new StudentDTO() {
                        FirstName = reader.ReadElementContentAsString(),
                        LastName = reader.ReadElementContentAsString(),
                        DateOfBirth = DateOnly.ParseExact(reader.ReadElementContentAsString(), "d.M.yyyy", CultureInfo.InvariantCulture)
                    };
                    students.Add(student);
                }
            }

            foreach (var student in students) {
                await _studentService.CreateStudentAsync(student);
            }

            System.IO.File.Delete(tempPath);

            return RedirectToAction("Index", "Students");
        }
    }
}
