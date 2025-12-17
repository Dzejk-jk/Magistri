using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Serialization;

namespace SchoolSystem.DTO {
    public class StudentDTO {
        public int Id { get; set; }
        [DisplayName("First Name")]
        public string FirstName { get; set; } = string.Empty;
        [DisplayName("Last Name")]
        public string LastName { get; set; } = string.Empty;
        [DisplayName("Date of Birth")]
        public DateOnly DateOfBirth { get; set; }
        [XmlIgnore]
        public string Sex { get; set; }
    }
}
