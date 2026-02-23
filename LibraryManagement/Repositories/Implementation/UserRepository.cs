using LibraryManagement.Context;
using LibraryManagement.Models;
using LibraryManagement.Models.DTO;
using LibraryManagement.Repositories.Interface;

namespace LibraryManagement.Repositories.Implementation
{
    public class UserRepository : IUserRepo<User, int>
    {
        private readonly LibraryContext _context;
        public UserRepository(LibraryContext context)
        {
            _context = context;
        }
        public async Task<int> Add(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            var registeredUser = _context.Users.Where(u=> u.EmailId == user.EmailId).FirstOrDefault();
            return registeredUser.Id;
        }

        public async Task<User> Get(User user)
        {
            var registeredUser = _context.Users.Where(u => u.EmailId == user.EmailId).FirstOrDefault();
            return registeredUser;
        }

        public async Task<List<User>> GetAll()
        {
            return _context.Users.ToList();
        }
    }
}
