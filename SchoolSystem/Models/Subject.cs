using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models {
    public class Subject {
        public int Id { get; set; }
        //TODO: Přidat validaci StringLength
        [Required]
        public string Name { get; set; }
    }
}
