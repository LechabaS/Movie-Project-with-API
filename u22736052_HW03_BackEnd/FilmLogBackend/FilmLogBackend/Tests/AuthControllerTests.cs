using FilmLogBackend.Controllers;
using FilmLogBackend.DTOs;
using FilmLogBackend.Helpers;
using FilmLogBackend.Models;
using FilmLogBackend.Repositories;
using FilmLogBackend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace FilmLogBackend.Tests
{
    public class AuthControllerTests
    {
        [Fact]
        public async Task Register_ReturnsOk_WhenNewUser()
        {
            var mockUserRepo = new Mock<IUserRepository>();
            var mockAuthSvc = new Mock<IAuthService>();
            var mockLogger = new Mock<ILogger<AuthController>>();

            var regInfo = new RegisterDto
            {
                Email = "fresh@example.com",
                Password = "secure123"
            };

            mockUserRepo.Setup(r => r.EmailExistsAsync(regInfo.Email)).ReturnsAsync(false);
            mockUserRepo.Setup(r => r.CreateUserAsync(It.IsAny<User>())).ReturnsAsync(new User { Id = 1, Email = regInfo.Email });

            var controller = new AuthController(mockUserRepo.Object, mockAuthSvc.Object, mockLogger.Object);

            var response = await controller.Register(regInfo);

            var okResponse = Assert.IsType<OkObjectResult>(response);
            Assert.Equal(200, okResponse.StatusCode);
        }

        [Fact]
        public async Task Register_ReturnsBadRequest_WhenEmailTaken()
        {
            var mockUserRepo = new Mock<IUserRepository>();
            var mockAuthSvc = new Mock<IAuthService>();
            var mockLogger = new Mock<ILogger<AuthController>>();

            var regInfo = new RegisterDto
            {
                Email = "taken@example.com",
                Password = "secure123"
            };

            mockUserRepo.Setup(r => r.EmailExistsAsync(regInfo.Email)).ReturnsAsync(true);

            var controller = new AuthController(mockUserRepo.Object, mockAuthSvc.Object, mockLogger.Object);

            var response = await controller.Register(regInfo);

            var badResponse = Assert.IsType<BadRequestObjectResult>(response);
            Assert.Equal(400, badResponse.StatusCode);
        }

        [Fact]
        public async Task Login_ReturnsOk_WhenValidCredentials()
        {
            var mockUserRepo = new Mock<IUserRepository>();
            var mockAuthSvc = new Mock<IAuthService>();
            var mockLogger = new Mock<ILogger<AuthController>>();

            var loginInfo = new LoginDto
            {
                Email = "user@example.com",
                Password = "correct123"
            };

            var user = new User
            {
                Id = 1,
                Email = loginInfo.Email,
                PasswordHash = BCryptHelper.HashPassword("correct123")
            };

            mockUserRepo.Setup(r => r.GetUserByEmailAsync(loginInfo.Email)).ReturnsAsync(user);
            mockAuthSvc.Setup(s => s.GenerateJwtToken(user.Id, user.Email)).Returns("fake_jwt_token");

            var controller = new AuthController(mockUserRepo.Object, mockAuthSvc.Object, mockLogger.Object);

            var response = await controller.Login(loginInfo);

            var okResponse = Assert.IsType<OkObjectResult>(response);
            Assert.Equal(200, okResponse.StatusCode);
        }

        [Fact]
        public async Task Login_ReturnsUnauthorized_WhenWrongPassword()
        {
            var mockUserRepo = new Mock<IUserRepository>();
            var mockAuthSvc = new Mock<IAuthService>();
            var mockLogger = new Mock<ILogger<AuthController>>();

            var loginInfo = new LoginDto
            {
                Email = "user@example.com",
                Password = "wrongpassword"
            };

            var user = new User
            {
                Id = 1,
                Email = loginInfo.Email,
                PasswordHash = BCryptHelper.HashPassword("correct123")
            };

            mockUserRepo.Setup(r => r.GetUserByEmailAsync(loginInfo.Email)).ReturnsAsync(user);

            var controller = new AuthController(mockUserRepo.Object, mockAuthSvc.Object, mockLogger.Object);

            var response = await controller.Login(loginInfo);

            var unauthorizedResponse = Assert.IsType<UnauthorizedObjectResult>(response);
            Assert.Equal(401, unauthorizedResponse.StatusCode);
        }

        [Fact]
        public async Task Login_ReturnsUnauthorized_WhenUserNotFound()
        {
            var mockUserRepo = new Mock<IUserRepository>();
            var mockAuthSvc = new Mock<IAuthService>();
            var mockLogger = new Mock<ILogger<AuthController>>();

            var loginInfo = new LoginDto
            {
                Email = "missing@example.com",
                Password = "anything"
            };

            mockUserRepo.Setup(r => r.GetUserByEmailAsync(loginInfo.Email)).ReturnsAsync((User)null);

            var controller = new AuthController(mockUserRepo.Object, mockAuthSvc.Object, mockLogger.Object);

            var response = await controller.Login(loginInfo);

            var unauthorizedResponse = Assert.IsType<UnauthorizedObjectResult>(response);
            Assert.Equal(401, unauthorizedResponse.StatusCode);
        }
    }
}