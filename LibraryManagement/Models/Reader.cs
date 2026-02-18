using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Reader
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ReaderId { get; set; }
        [ForeignKey("ReaderId")]
        public User? User { get; set; }

        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public bool IsSubscribed { get; set; }
        public int NoOfBooks { get; set; }
    }
}
