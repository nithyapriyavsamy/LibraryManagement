using LibraryManagement.Models;
using LibraryManagement.Models.DTO;

namespace LibraryManagement.Services.Interface
{
    public interface IUserService
    {
        int RegisterLibrarian(LibrarianRegisterDetails details);
        UserDetails LoginLibrarian(string username, string password);
        List<Librarian> GetLibrarians();
    }
}
