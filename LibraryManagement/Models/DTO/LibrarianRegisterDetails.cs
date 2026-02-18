namespace LibraryManagement.Models.DTO
{
    public class LibrarianRegisterDetails
    {
        public string EmailId { get; set; }
        public string Password { get; set; }
        public string? Role { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public int Experience { get; set; }
    }
}
