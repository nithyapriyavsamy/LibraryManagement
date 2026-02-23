using LibraryManagement.Models;
using LibraryManagement.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Tests.MockData
{
    public class LibrarianRepoMockData : IUserRepo<Librarian, int>
    {
        public async Task<int> Add(Librarian user)
        {
            return 1;
        }

        public async Task<Librarian> Get(Librarian user)
        {
            return new Librarian()
            {
                LibrarianId = 1,
                Name = "Librarian"
            };
        }

        public async Task<List<Librarian>> GetAll()
        {
            return new List<Librarian>()
            {
                new Librarian()
                {
                    LibrarianId= 1,
                    Name = "Librarian"
                },
                new Librarian()
                {
                    LibrarianId= 2,
                    Name = "Librarian2"
                }
            };
        }
    }
}
