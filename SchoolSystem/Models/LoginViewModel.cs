namespace SchoolSystem.Models {
    public class LoginViewModel {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string ReturnUrl { get; set; } // kvůli asp
        public bool Remember { get; set; }
    }
}
