using LibraryManagement.Models;
using LibraryManagement.Models.DTO;

namespace LibraryManagement.Services.Interface
{
    public interface IUserService
    {
        Task<int> RegisterLibrarian(LibrarianRegisterDetails details);
        Task<UserDetails> LoginLibrarian(string username, string password);
        Task<List<Librarian>> GetLibrarians();
    }
}
