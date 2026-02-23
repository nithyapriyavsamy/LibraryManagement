using LibraryManagement.Context;
using LibraryManagement.Models;
using LibraryManagement.Repositories.Interface;

namespace LibraryManagement.Repositories.Implementation
{
    public class LibrarianRepository : IUserRepo<Librarian, int>
    {
        private readonly LibraryContext _context;
        public LibrarianRepository(LibraryContext context)
        {
            _context = context;
        }
        public async Task<int> Add(Librarian librarian)
        {
            _context.Librarians.Add(librarian);
            await _context.SaveChangesAsync();
            return librarian.LibrarianId;
        }

        public async Task<Librarian> Get(Librarian librarian)
        {
            var details = _context.Librarians.Where(l => l.LibrarianId == librarian.LibrarianId).FirstOrDefault();
            return details;
        }

        public async Task<List<Librarian>> GetAll()
        {
            return _context.Librarians.ToList();
        }
    }
}
