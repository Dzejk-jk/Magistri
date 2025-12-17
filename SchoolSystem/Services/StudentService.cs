using Microsoft.EntityFrameworkCore;
using SchoolSystem.DTO;
using SchoolSystem.Models;

namespace SchoolSystem.Services {
    public class StudentService {
        private ApplicationDbContext _context;
        public StudentService(ApplicationDbContext context) {
            _context = context;
        }

        public IEnumerable<StudentDTO> GetAll() {
            List<StudentDTO> studentDTOs = new List<StudentDTO>();
            var students = _context.Students.ToList();
            foreach (var student in students) {
                StudentDTO studentDTO = ModelToDTO(student);
                studentDTOs.Add(studentDTO);
            }
            return studentDTOs;
        }

        private static StudentDTO? ModelToDTO(Student? student) {
            return new StudentDTO() {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                DateOfBirth = student.DateOfBirth
            };
        }

        internal async Task CreateStudentAsync(StudentDTO newStudent) {
            Student student = DTOtoModel(newStudent);
            await _context.Students.AddAsync(student);
            _context.SaveChanges();
        }

        private static Student DTOtoModel(StudentDTO newStudent) {
            return new Student() {
                FirstName = newStudent.FirstName,
                LastName = newStudent.LastName,
                DateOfBirth = newStudent.DateOfBirth,
                Id = newStudent.Id
            };
        }

        public async Task<StudentDTO> GetByIdAsync(int id) {
            var studentToEdit = await _context.Students.FirstOrDefaultAsync(st=> st.Id == id);
            if (studentToEdit == null) {
                return null;
            }
            return ModelToDTO(studentToEdit);
        }

        internal void UpdateStudent(StudentDTO editedStudent) {
            _context.Update(DTOtoModel(editedStudent));
            _context.SaveChanges();
        }

        internal async Task RemoveAsync(int id) {
            var studentToDelete = _context.Students.FirstOrDefault(st => st.Id == id);
            _context.Students.Remove(studentToDelete);
            await _context.SaveChangesAsync();
        }

        internal IEnumerable<StudentDTO> FindStudentsByName(string studentName) {
            var nameParts = studentName.Split(' ');
            var studentsThatMatch = _context.Students
                .Where(st => st.LastName == nameParts[0].Trim())
                .Where(st => st.FirstName == nameParts[1].Trim());
            var returnedStudents = new List<StudentDTO>();
            foreach (var student in studentsThatMatch) {
                returnedStudents.Add(ModelToDTO(student));
            }
            return returnedStudents;
        }
    }
}
