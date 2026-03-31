using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fakturovator.API.Controllers;
using Fakturovator.API.DTOs;
using Fakturovator.API.Data;
using Fakturovator.API.Models;
using Xunit;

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
        }

        [Fact]
        public async Task GetClients_ReturnsEmptyList_WhenNoClientsExist()
        {
            // Act
            var result = await _controller.GetClients();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var clients = Assert.IsAssignableFrom<IEnumerable<Client>>(okResult.Value);
            Assert.Empty(clients);
        }

        [Fact]
        public async Task GetClients_ReturnsClients_WhenClientsExist()
        {
            // Arrange
            var client = new Client
            {
                BusinessName = "Test Client",
                Email = "client@test.com"
            };
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetClients();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var clients = Assert.IsAssignableFrom<IEnumerable<Client>>(okResult.Value);
            Assert.Single(clients);
            Assert.Equal("Test Client", clients.First().BusinessName);
        }

        [Fact]
        public async Task GetClient_ReturnsNotFound_WhenClientDoesNotExist()
        {
            // Act
            var result = await _controller.GetClient(999);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetClient_ReturnsClient_WhenClientExists()
        {
            // Arrange
            var client = new Client
            {
                BusinessName = "Test Client",
                Email = "client@test.com",
                TotalDiscountPercent = 10,
                DueDateDays = 15
            };
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            var clientId = client.Id;

            // Act
            var result = await _controller.GetClient(clientId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var clientResponse = Assert.IsType<Client>(okResult.Value);
            Assert.Equal("Test Client", clientResponse.BusinessName);
            Assert.Equal(10, clientResponse.TotalDiscountPercent);
            Assert.Equal(15, clientResponse.DueDateDays);
        }

        [Fact]
        public async Task CreateClient_ReturnsCreatedClient_WhenRequestIsValid()
        {
            // Arrange
            var request = new CreateClientRequest
            {
                BusinessName = "New Client",
                Email = "new@test.com",
                TotalDiscountPercent = 5,
                DueDateDays = 30
            };

            // Act
            var result = await _controller.CreateClient(request);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var clientResponse = Assert.IsType<Client>(createdResult.Value);
            Assert.Equal("New Client", clientResponse.BusinessName);
            Assert.Equal(5, clientResponse.TotalDiscountPercent);
            Assert.Equal(30, clientResponse.DueDateDays);
        }

        [Fact]
        public async Task UpdateClient_ReturnsUpdatedClient_WhenRequestIsValid()
        {
            // Arrange
            var client = new Client
            {
                BusinessName = "Old Name",
                Email = "old@test.com"
            };
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            var request = new UpdateClientRequest
            {
                BusinessName = "Updated Name",
                Email = "updated@test.com",
                TotalDiscountPercent = 20,
                DueDateDays = 60
            };

            // Act
            var result = await _controller.UpdateClient(client.Id, request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var clientResponse = Assert.IsType<Client>(okResult.Value);
            Assert.Equal("Updated Name", clientResponse.BusinessName);
            Assert.Equal(20, clientResponse.TotalDiscountPercent);
        }

        [Fact]
        public async Task UpdateClient_ReturnsNotFound_WhenClientDoesNotExist()
        {
            // Arrange
            var request = new UpdateClientRequest
            {
                BusinessName = "Test"
            };

            // Act
            var result = await _controller.UpdateClient(999, request);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task DeleteClient_ReturnsNoContent_WhenClientExists()
        {
            // Arrange
            var client = new Client
            {
                BusinessName = "To Delete"
            };
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            var clientId = client.Id;

            // Act
            var result = await _controller.DeleteClient(clientId);

            // Assert
            Assert.IsType<NoContentResult>(result);
            Assert.Empty(_context.Clients);
        }

        [Fact]
        public async Task DeleteClient_ReturnsNotFound_WhenClientDoesNotExist()
        {
            // Act
            var result = await _controller.DeleteClient(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}