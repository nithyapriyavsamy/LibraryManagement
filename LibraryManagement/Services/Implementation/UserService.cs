using LibraryManagement.Models;
using LibraryManagement.Models.DTO;
using LibraryManagement.Repositories.Interface;
using LibraryManagement.Services.Interface;
using System.Security.Cryptography;
using System.Text;

namespace LibraryManagement.Services.Implementation
{
    public class UserService : IUserService
    {
        private readonly IUserRepo<User, int> _userRepo;
        private readonly IUserRepo<Librarian, int> _librarianRepo;
        private readonly ITokenService _tokenService;
        public UserService(IUserRepo<User, int> userRepo
            , IUserRepo<Librarian, int> librarianRepo
            , ITokenService tokenService)
        {
            _userRepo = userRepo;
            _librarianRepo = librarianRepo;
            _tokenService = tokenService;
        }
        public int RegisterLibrarian(LibrarianRegisterDetails details)
        {
            bool isExists = IsUserAlreadyExists(details.EmailId);
            if (isExists)
            {
                return -1;
            }
            var id = RegisterUser(details);
            AddLibrarianDetails(details, id );
            return id;
        }

        private int AddLibrarianDetails(LibrarianRegisterDetails details, int id)
        {
            Librarian lib = new Librarian();
            lib.LibrarianId = id;
            lib.Name = details.Name;
            lib.Age = details.Age;
            lib.Gender = details.Gender;
            lib.Experience = details.Experience;
            _librarianRepo.Add(lib);
            return id;
        }
        private int RegisterUser(LibrarianRegisterDetails model)
        {
            User user = new User();
            user.EmailId = model.EmailId;
            var hmac = new HMACSHA512();
            user.PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(model.Password));
            user.HashKey = hmac.Key;
            user.Role = model.Role;
            user.Status = "Active";
            var id = _userRepo.Add(user);
            return id;
        }

        private bool IsUserAlreadyExists(string username)
        {
            var users = _userRepo.GetAll();
            if(users.Count > 0)
            {
                bool isExist = users.Any(u=>u.EmailId == username);
                return isExist;
            }
            else
            {
                return false;
            }
        }

        public UserDetails LoginLibrarian(string username, string password)
        {
            User user = new User() { EmailId = username };
            user = _userRepo.Get(user);
            if(user == null)
            {
                return null;
            }
            var hmac = new HMACSHA512(user.HashKey);
            var passwordhash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            for( int i = 0; i < user.PasswordHash.Length; i++)
            {
                if (user.PasswordHash[i]!= passwordhash[i])
                {
                    return null;
                }
            }
            UserDetails userDetails = new UserDetails()
            {
                EmailId = username,
                Id = user.Id,
                Role = user.Role,
                Status = user.Status,
                Token = _tokenService.GenerateToken(user)
            };
            return userDetails;
        }

        public List<Librarian> GetLibrarians()
        {
            return _librarianRepo.GetAll();
        }
    }
}
