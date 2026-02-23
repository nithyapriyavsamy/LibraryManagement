using LibraryManagement.Models;
using LibraryManagement.Models.DTO;
using LibraryManagement.Repositories.Interface;
using LibraryManagement.Services.Implementation;
using LibraryManagement.Services.Interface;
using LibraryManagement.Tests.MockData;

namespace LibraryManagement.Tests
{
    public class Tests
    {
        private IUserRepo<User, int> _userRepoMock;
        private IUserRepo<Librarian, int> _librarianRepoMock;
        private ITokenService _tokenServiceMock;
        private IUserService _userService;
        [SetUp]
        public void Setup()
        {
            _userRepoMock = new UserRepoMockData();
            _librarianRepoMock = new LibrarianRepoMockData();
            _tokenServiceMock = new TokenServiceMockData();
            _userService = new UserService(_userRepoMock, _librarianRepoMock, _tokenServiceMock);
        }

        [Test]
        public async Task RegisterLibrarian_Returns_ValidInteger()
        {
            //Arrange
            LibrarianRegisterDetails librarianRegisterDetails = new LibrarianRegisterDetails()
            {
                EmailId = "test3@gmail.com",
                Role = "Librarian",
                Password = "password",
                Age = 0,
                Gender = "male",
                Experience = 0,
            };

            //Act
            var result = await _userService.RegisterLibrarian(librarianRegisterDetails);

            //Assert
            Assert.AreEqual(1, result);
        }

        [Test]
        public async Task RegisterLibrarian_Returns_InvalidInteger()
        {
            //Arrange
            LibrarianRegisterDetails librarianRegisterDetails = new LibrarianRegisterDetails()
            {
                EmailId = "test@gmail.com",
                Role = "Librarian",
                Password = "password",
                Age = 0,
                Gender = "male",
                Experience = 0,
            };

            //Act
            var result = await _userService.RegisterLibrarian(librarianRegisterDetails);

            //Assert
            Assert.AreEqual(-1, result);
        }
    }
}