using LibraryManagement.Models;
using LibraryManagement.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Tests.MockData
{
    public class UserRepoMockData : IUserRepo<User, int>
    {
        public async Task<int> Add(User user)
        {
            return 1;
        }

        public async Task<User> Get(User user)
        {
            return new User
            {
                Id = 1,
                EmailId = "test@gmail.com"
            };
        }

        public async Task<List<User>> GetAll()
        {
            return new List<User>
            {
                new User
                {
                    Id= 1,
                    EmailId="test@gmail.com"
                },
                new User
                {
                    Id= 2,
                    EmailId="test2@gmail.com"
                }
            };
        }
    }
}
