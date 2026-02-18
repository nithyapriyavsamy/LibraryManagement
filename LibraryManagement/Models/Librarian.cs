using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    public class Librarian
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LibrarianId { get; set; }
        [ForeignKey("LibrarianId")]
        public User? User { get; set; }

        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public int Experience { get; set; }
    }
}
