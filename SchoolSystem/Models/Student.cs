using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolSystem.Models {
    public class Student {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public AppUser? User { get; set; }
        [NotMapped]
        public string FullName { get => $"{FirstName} {LastName}"; }    
    }
}
