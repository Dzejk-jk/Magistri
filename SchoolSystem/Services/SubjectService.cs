
using Microsoft.EntityFrameworkCore;
using SchoolSystem.DTO;
using SchoolSystem.Models;

namespace SchoolSystem.Services {
    public class SubjectService {
        private ApplicationDbContext _context;
        public SubjectService(ApplicationDbContext context) {
            _context = context;
        }

        public IEnumerable<SubjectDTO> GetAll() {
            List<SubjectDTO> subjectDTOs = new List<SubjectDTO>();
            var subjects = _context.Subjects.ToList();
            foreach (var subject in subjects) {
                SubjectDTO subjectDTO = ModelToDTO(subject);
                subjectDTOs.Add(subjectDTO);
            }
            return subjectDTOs;
        }
        private static SubjectDTO? ModelToDTO(Subject? subject) {
            return new SubjectDTO() {
                Id = subject.Id,
                Name = subject.Name
            };
        }
        internal async Task CreateSubjectAsync(SubjectDTO newSubject) {
            Subject subject = DTOtoModel(newSubject);
            await _context.Subjects.AddAsync(subject);
            _context.SaveChanges();
        }
        private static Subject DTOtoModel(SubjectDTO newSubject) {
            return new Subject() {
                Id = newSubject.Id,
                Name = newSubject.Name
            };
        }
        public async Task<SubjectDTO> GetByIdAsync(int id) {
            var subjectToEdit = await _context.Subjects.FirstOrDefaultAsync(sb=> sb.Id == id);
            if (subjectToEdit == null) {
                return null;
            }
            return ModelToDTO(subjectToEdit);
        }
        internal void UpdateSubject(SubjectDTO editedSubject) {
            _context.Update(DTOtoModel(editedSubject));
            _context.SaveChanges();
        }
        internal async Task RemoveAsync(int id) {
            var subjectToDelete = _context.Subjects.FirstOrDefault(sb => sb.Id == id);
            _context.Subjects.Remove(subjectToDelete);
            await _context.SaveChangesAsync();
        }
    }
}
