namespace LibraryManagement.Models.DTO
{
    public class UserRegisterModel
    {
        public string EmailId { get; set; }
        public string Password { get; set; }
        public string? Role { get; set; }
    }
}
