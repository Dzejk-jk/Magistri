using Microsoft.EntityFrameworkCore;
using SchoolSystem.DTO;
using SchoolSystem.Models;

namespace SchoolSystem.Services {
    public class GradeService {
        private ApplicationDbContext _context;
        public GradeService(ApplicationDbContext context) {
            _context = context;
        }

        public IEnumerable<GradeDTO> GetAll() {
            var grades = _context.Grades.Include(gr => gr.Subject).Include(gr => gr.Student);
            var gradeDTOs = new List<GradeDTO>();
            foreach (var grade in grades) {
                GradeDTO gradeDto = ModelToDTO(grade);
                gradeDTOs.Add(gradeDto);
            }
            return gradeDTOs;
        }

        public IEnumerable<GradeDTO> GetForStudent(string name) {
            var grades = _context.Grades
                .Include(gr => gr.Subject)
                .Include(gr => gr.Student)
                .Where(gr => gr.Student.User.UserName==name);
            var gradeDTOs = new List<GradeDTO>();
            foreach (var grade in grades) {
                GradeDTO gradeDto = ModelToDTO(grade);
                gradeDTOs.Add(gradeDto);
            }
            return gradeDTOs;
        }

        private static GradeDTO ModelToDTO(Grades grade) {
            return new GradeDTO() {
                Id = grade.Id,
                Date = grade.Date,
                Mark = grade.Mark,
                StudentId = grade.Student.Id,
                SubjectId = grade.Subject.Id,
                Topic = grade.Topic,
                SubjectName = grade.Subject.Name,
                StudentFullName = $"{grade.Student.FirstName} {grade.Student.LastName}"
            };
        }

        public GradesDropdownsViewModel GetGradesDropdownsData() {
            var gradesDropdonwsData = new GradesDropdownsViewModel() {
                Students = _context.Students.OrderBy(st => st.LastName),
                Subjects = _context.Subjects.OrderBy(sb => sb.Name)
            };
            return gradesDropdonwsData;
        }

        public async Task CreateAsync(GradeDTO gradeDTO) {
            Grades grade = await DTOtoModel(gradeDTO);
            await _context.Grades.AddAsync(grade);
            await _context.SaveChangesAsync();
        }

        private async Task<Grades> DTOtoModel(GradeDTO gradeDTO) {
            return new Grades() {
                Date = DateTime.Now,
                Id = gradeDTO.Id,
                Mark = gradeDTO.Mark,
                Topic = gradeDTO.Topic,
                Student = await _context.Students.FirstOrDefaultAsync(st => st.Id == gradeDTO.StudentId),
                Subject = await _context.Subjects.FirstOrDefaultAsync(sb => sb.Id == gradeDTO.SubjectId)
            };
        }

        internal async Task<GradeDTO> GetByIdAsync(int id) {
            var gradeToEdit = await _context.Grades.Include(gr => gr.Student).Include(gr => gr.Subject).FirstOrDefaultAsync(gr => gr.Id == id);
            if (gradeToEdit == null) {
                return null;
            }
            return ModelToDTO(gradeToEdit);
        }

        internal async Task UpdateAsync(GradeDTO gradeDTO) {
            _context.Grades.Update(await DTOtoModel(gradeDTO));
            await _context.SaveChangesAsync();
        }

        internal async Task Remove(int id) {
            var gradeToDelete = await _context.Grades.FirstOrDefaultAsync(gr => gr.Id == id);
            _context.Grades.Remove(gradeToDelete);
            await _context.SaveChangesAsync();
        }
    }
}
