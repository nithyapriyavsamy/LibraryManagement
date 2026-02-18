namespace LibraryManagement.Models.DTO
{
    public class UserDetails
    {
        public int Id { get; set; }
        public string EmailId { get; set; }
        public string? Role { get; set; }
        public string? Status { get; set; }
        public string? Token { get; set; }
    }
}
