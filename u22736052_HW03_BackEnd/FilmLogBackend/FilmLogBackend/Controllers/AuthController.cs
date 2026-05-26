using Microsoft.AspNetCore.Mvc;
using FilmLogBackend.DTOs;
using FilmLogBackend.Helpers;
using FilmLogBackend.Models;
using FilmLogBackend.Repositories;
using FilmLogBackend.Services;

namespace FilmLogBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly IAuthService _authSvc;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IUserRepository userRepo, IAuthService authSvc, ILogger<AuthController> logger)
        {
            _userRepo = userRepo;
            _authSvc = authSvc;
            _logger = logger;
        }

        // Create new user account
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto regInfo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            //check if email exists
            var userFound = await _userRepo.EmailExistsAsync(regInfo.Email);
            if (userFound)
            {
                return BadRequest(new { message = "This email is already taken" });
            }

            var hashedPwd = BCryptHelper.HashPassword(regInfo.Password);

            var newUser = new User
            {
                Email = regInfo.Email,
                PasswordHash = hashedPwd,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepo.CreateUserAsync(newUser);

            _logger.LogInformation("New account created: {Email}", newUser.Email);

            return Ok(new { message = "Account created successfully" });
        }

        // Login and get JWT token
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginInfo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingUser = await _userRepo.GetUserByEmailAsync(loginInfo.Email);
            if (existingUser == null)
            {
                return Unauthorized(new { message = "Incorrect email or password" });
            }

            //handles password validation
            var pwdValid = BCryptHelper.VerifyPassword(loginInfo.Password, existingUser.PasswordHash);
            if (!pwdValid)
            {
                return Unauthorized(new { message = "Incorrect email or password" });
            }

            //Retrieve token
            var accessToken = _authSvc.GenerateJwtToken(existingUser.Id, existingUser.Email);

            _logger.LogInformation("User logged in: {Email}", existingUser.Email);

            return Ok(new { token = accessToken, email = existingUser.Email });
        }
    }
}