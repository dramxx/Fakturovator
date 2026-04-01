using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Fakturovator.API.Controllers;
using Fakturovator.API.DTOs;
using Fakturovator.API.Data;
using Fakturovator.API.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Xunit;

namespace Fakturovator.API.Tests.Controllers
{
    public class AuthControllerTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthController _controller;
        private const string TestJwtKey = "TestKeyForJwtAuthentication123456!";

        public AuthControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new ApplicationDbContext(options);
            
            var inMemorySettings = new Dictionary<string, string?> {
                { "JWT_SECRET_KEY", TestJwtKey },
                { "JWT_EXPIRY_HOURS", "24" }
            };
            
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            var mockLogger = new Mock<ILogger<AuthController>>();
            
            _controller = new AuthController(_context, configuration, mockLogger.Object);
            
            var httpContext = new DefaultHttpContext();
            httpContext.Request.Scheme = "http";
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };
        }

        [Fact]
        public async Task Register_ReturnsToken_WhenRegistrationIsSuccessful()
        {
            var request = new RegisterRequest
            {
                Email = "newuser@test.com",
                Password = "Test1234"
            };

            var result = await _controller.Register(request);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<LoginResponse>(okResult.Value);
            Assert.NotNull(response.Token);
            Assert.NotEqual(0, response.UserId);
            Assert.Equal("newuser@test.com", response.Email);
        }

        [Fact]
        public async Task Register_ReturnsBadRequest_WhenEmailAlreadyExists()
        {
            var existingUser = new User
            {
                Email = "existing@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password")
            };
            _context.Users.Add(existingUser);
            await _context.SaveChangesAsync();

            var request = new RegisterRequest
            {
                Email = "existing@test.com",
                Password = "newpassword"
            };

            var result = await _controller.Register(request);

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task Login_ReturnsToken_WhenCredentialsAreValid()
        {
            var user = new User
            {
                Email = "login@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123")
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request = new LoginRequest
            {
                Email = "login@test.com",
                Password = "password123"
            };

            var result = await _controller.Login(request);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<LoginResponse>(okResult.Value);
            Assert.NotNull(response.Token);
            Assert.Equal(user.Id, response.UserId);
        }

        [Fact]
        public async Task Login_ReturnsUnauthorized_WhenPasswordIsIncorrect()
        {
            var user = new User
            {
                Email = "fail@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("correctpassword")
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request = new LoginRequest
            {
                Email = "fail@test.com",
                Password = "wrongpassword"
            };

            var result = await _controller.Login(request);

            Assert.IsType<UnauthorizedObjectResult>(result.Result);
        }

        [Fact]
        public async Task Login_ReturnsUnauthorized_WhenUserDoesNotExist()
        {
            var request = new LoginRequest
            {
                Email = "nonexistent@test.com",
                Password = "password123"
            };

            var result = await _controller.Login(request);

            Assert.IsType<UnauthorizedObjectResult>(result.Result);
        }

        [Fact]
        public void GenerateJwtToken_ReturnsValidToken()
        {
            var user = new User
            {
                Id = 1,
                Email = "token@test.com"
            };

            var generateMethod = typeof(AuthController).GetMethod(
                "GenerateJwtToken",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var token = generateMethod?.Invoke(_controller, new[] { user }) as string;

            Assert.NotNull(token);
            
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtToken = tokenHandler.ReadJwtToken(token);
            
            Assert.Equal("token@test.com", jwtToken.Claims.First(c => c.Type == ClaimTypes.Email).Value);
            Assert.Equal("1", jwtToken.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
