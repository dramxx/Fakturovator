using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fakturovator.API.Controllers;
using Fakturovator.API.DTOs;
using Fakturovator.API.Data;
using Fakturovator.API.Models;
using Xunit;
using System.Security.Claims;

namespace Fakturovator.API.Tests.Controllers
{
    public class ClientsControllerTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly ClientsController _controller;

        public ClientsControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new ApplicationDbContext(options);
            _controller = new ClientsController(_context);
            SetUserId(1);
        }

        private void SetUserId(int userId)
        {
            var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext { User = principal }
            };
        }

        [Fact]
        public async Task GetClients_ReturnsEmptyList_WhenNoClientsExist()
        {
            var result = await _controller.GetClients();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var clients = Assert.IsAssignableFrom<IEnumerable<Client>>(okResult.Value);
            Assert.Empty(clients);
        }

        [Fact]
        public async Task GetClients_ReturnsClients_WhenClientsExist()
        {
            var client = new Client { BusinessName = "Test Client", Email = "test@test.com", UserId = 1 };
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            var result = await _controller.GetClients();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var clients = Assert.IsAssignableFrom<IEnumerable<Client>>(okResult.Value);
            Assert.Single(clients);
        }

        [Fact]
        public async Task GetClient_ReturnsNotFound_WhenClientDoesNotExist()
        {
            var result = await _controller.GetClient(999);
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetClient_ReturnsClient_WhenClientExists()
        {
            var client = new Client { BusinessName = "Test Client", Email = "test@test.com", UserId = 1 };
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            var result = await _controller.GetClient(client.Id);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var clientResponse = Assert.IsType<Client>(okResult.Value);
            Assert.Equal("Test Client", clientResponse.BusinessName);
        }

        [Fact]
        public async Task CreateClient_ReturnsCreatedClient_WhenRequestIsValid()
        {
            var request = new CreateClientRequest
            {
                BusinessName = "New Client",
                Email = "new@test.com"
            };

            var result = await _controller.CreateClient(request);
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var clientResponse = Assert.IsType<Client>(createdResult.Value);
            Assert.Equal("New Client", clientResponse.BusinessName);
        }

        [Fact]
        public async Task UpdateClient_ReturnsUpdatedClient_WhenRequestIsValid()
        {
            var client = new Client { BusinessName = "Old Name", Email = "old@test.com", UserId = 1 };
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            var request = new UpdateClientRequest
            {
                BusinessName = "Updated Name",
                Email = "updated@test.com"
            };

            var result = await _controller.UpdateClient(client.Id, request);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var clientResponse = Assert.IsType<Client>(okResult.Value);
            Assert.Equal("Updated Name", clientResponse.BusinessName);
        }

        [Fact]
        public async Task UpdateClient_ReturnsNotFound_WhenClientDoesNotExist()
        {
            var request = new UpdateClientRequest { BusinessName = "Test" };
            var result = await _controller.UpdateClient(999, request);
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task DeleteClient_ReturnsNoContent_WhenClientExists()
        {
            var client = new Client { BusinessName = "To Delete", UserId = 1 };
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            var result = await _controller.DeleteClient(client.Id);
            Assert.IsType<NoContentResult>(result);
            Assert.Empty(_context.Clients);
        }

        [Fact]
        public async Task DeleteClient_ReturnsNotFound_WhenClientDoesNotExist()
        {
            var result = await _controller.DeleteClient(999);
            Assert.IsType<NotFoundResult>(result);
        }

        public void Dispose() => _context.Dispose();
    }
}
