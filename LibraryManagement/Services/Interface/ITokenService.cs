using LibraryManagement.Models;

namespace LibraryManagement.Services.Interface
{
    public interface ITokenService
    {
        Task<string> GenerateToken(User user);
    }
}
