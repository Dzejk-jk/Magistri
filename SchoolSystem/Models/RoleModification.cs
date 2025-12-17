namespace SchoolSystem.Models {
    public class RoleModification {
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public string[] AddIds { get; set; } = new string[0];
        public string[] DeleteIds { get; set; } = new string[0];
    }
}
