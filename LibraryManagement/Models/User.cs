using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string EmailId { get; set; }
        public Byte[] PasswordHash { get; set; }
        public Byte[] HashKey { get; set; }
        public string? Role { get; set; }
        public string? Status { get; set;}
    }
}