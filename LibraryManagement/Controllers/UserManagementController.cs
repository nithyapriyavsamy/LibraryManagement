using LibraryManagement.Models.DTO;
using LibraryManagement.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserManagementController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserManagementController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("registerLibrarian")]
        public async Task<IActionResult> RegisterLibrarian(LibrarianRegisterDetails details)
        {
            var id = await _userService.RegisterLibrarian(details);
            if(id < 0)
            {
                return BadRequest();
            }
            return Ok(id);
        }

        [HttpPost("loginLibrarian")]
        public async Task<IActionResult> LoginLibrarian(LoginRequest loginRequest)
        {
            var user = await _userService.LoginLibrarian(loginRequest.EmailId, loginRequest.Password);
            if(user == null)
            {
                return BadRequest();
            }
            return Ok(user);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllLibrarian()
        {
            return Ok(await _userService.GetLibrarians());
        }
    }
}
