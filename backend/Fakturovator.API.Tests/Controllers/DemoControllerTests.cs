using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fakturovator.API.Data;
using Fakturovator.API.Models;
using Fakturovator.API.DTOs;
using Fakturovator.API.Controllers;
using Xunit;

namespace Fakturovator.API.Tests.Controllers
{
    public class DemoControllerTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly DemoController _controller;

        public DemoControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new ApplicationDbContext(options);
            _controller = new DemoController(_context);
        }

        [Fact]
        public async Task GetDemos_ReturnsEmptyList_WhenNoDemosExist()
        {
            // Act
            var result = await _controller.GetDemos();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var demos = Assert.IsAssignableFrom<IEnumerable<Demo>>(okResult.Value);
            Assert.Empty(demos);
        }

        [Fact]
        public async Task GetDemos_ReturnsDemos_WhenDemosExist()
        {
            // Arrange
            var demo = new Demo { Id = Guid.NewGuid(), Content = "Test Content", CreatedAt = DateTime.UtcNow };
            _context.Demos.Add(demo);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetDemos();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var demos = Assert.IsAssignableFrom<IEnumerable<Demo>>(okResult.Value);
            Assert.Single(demos);
            Assert.Equal("Test Content", demos.First().Content);
        }

        [Fact]
        public async Task CreateDemo_ReturnsBadRequest_WhenRequestIsNull()
        {
            // Act
            var result = await _controller.CreateDemo(null!);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateDemo_ReturnsBadRequest_WhenContentIsEmpty()
        {
            // Arrange
            var request = new CreateDemoRequest { Content = "" };

            // Act
            var result = await _controller.CreateDemo(request);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateDemo_ReturnsCreatedDemo_WhenContentIsValid()
        {
            // Arrange
            var request = new CreateDemoRequest { Content = "New Demo Content" };

            // Act
            var result = await _controller.CreateDemo(request);

            // Assert
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var createdDemo = Assert.IsType<Demo>(createdAtActionResult.Value);
            Assert.Equal(request.Content, createdDemo.Content);
            Assert.NotEqual(Guid.Empty, createdDemo.Id);
        }

        [Fact]
        public async Task CreateDemo_ReturnsBadRequest_WhenContentIsWhitespace()
        {
            // Arrange
            var request = new CreateDemoRequest { Content = "   " };

            // Act
            var result = await _controller.CreateDemo(request);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task DeleteDemo_ReturnsNoContent_WhenDemoExists()
        {
            // Arrange
            var demo = new Demo { Id = Guid.NewGuid(), Content = "Test", CreatedAt = DateTime.UtcNow };
            _context.Demos.Add(demo);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.DeleteDemo(demo.Id);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteDemo_ReturnsNotFound_WhenDemoDoesNotExist()
        {
            // Arrange
            var demoId = Guid.NewGuid();

            // Act
            var result = await _controller.DeleteDemo(demoId);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
