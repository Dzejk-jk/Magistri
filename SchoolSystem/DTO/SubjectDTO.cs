using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.DTO {
    public class SubjectDTO {
        public int Id { get; set; }
        [Required]
        [StringLength(25, ErrorMessage = "Name cannot be shorter than 3 characters.", MinimumLength = 3)]
        public string Name { get; set; }
    }
}
