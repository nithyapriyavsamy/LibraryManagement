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
        public int Add(Librarian librarian)
        {
            _context.Librarians.Add(librarian);
            _context.SaveChanges();
            return librarian.LibrarianId;
        }

        public Librarian Get(Librarian librarian)
        {
            var details = _context.Librarians.Where(l => l.LibrarianId == librarian.LibrarianId).FirstOrDefault();
            return details;
        }

        public List<Librarian> GetAll()
        {
            return _context.Librarians.ToList();
        }
    }
}
