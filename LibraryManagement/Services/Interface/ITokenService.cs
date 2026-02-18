using LibraryManagement.Models;

namespace LibraryManagement.Services.Interface
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
