using LibraryManagement.Models;
using LibraryManagement.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Tests.MockData
{
    public class TokenServiceMockData : ITokenService
    {
        public async Task<string> GenerateToken(User user)
        {
            return "this is the token for mock data";
        }
    }
}
