using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fakturovator.API.Controllers;
using Fakturovator.API.DTOs;
using Fakturovator.API.Data;
using Fakturovator.API.Models;
using Moq;
using Xunit;
using Microsoft.Extensions.Logging;

namespace Fakturovator.API.Tests.Controllers
{
    public class CompaniesControllerTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly CompaniesController _controller;

        public CompaniesControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new ApplicationDbContext(options);
            _controller = new CompaniesController(_context);
        }

        [Fact]
        public async Task GetCompanies_ReturnsEmptyList_WhenNoCompaniesExist()
        {
            // Act
            var result = await _controller.GetCompanies();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var companies = Assert.IsAssignableFrom<IEnumerable<Company>>(okResult.Value);
            Assert.Empty(companies);
        }

        [Fact]
        public async Task GetCompanies_ReturnsCompanies_WhenCompaniesExist()
        {
            // Arrange
            var company = new Company
            {
                BusinessName = "Test Company",
                Email = "test@test.com",
                Phone = "123456789"
            };
            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetCompanies();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var companies = Assert.IsAssignableFrom<IEnumerable<Company>>(okResult.Value);
            Assert.Single(companies);
            Assert.Equal("Test Company", companies.First().BusinessName);
        }

        [Fact]
        public async Task GetCompany_ReturnsNotFound_WhenCompanyDoesNotExist()
        {
            // Act
            var result = await _controller.GetCompany(999);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetCompany_ReturnsCompany_WhenCompanyExists()
        {
            // Arrange
            var company = new Company
            {
                BusinessName = "Test Company",
                Email = "test@test.com"
            };
            _context.Companies.Add(company);
            await _context.SaveChangesAsync();
            var companyId = company.Id;

            // Act
            var result = await _controller.GetCompany(companyId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var companyResponse = Assert.IsType<Company>(okResult.Value);
            Assert.Equal("Test Company", companyResponse.BusinessName);
        }

        [Fact]
        public async Task CreateCompany_ReturnsCreatedCompany_WhenRequestIsValid()
        {
            // Arrange
            var request = new CreateCompanyRequest
            {
                BusinessName = "New Company",
                Email = "new@test.com",
                Phone = "987654321"
            };

            // Act
            var result = await _controller.CreateCompany(request);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var companyResponse = Assert.IsType<Company>(createdResult.Value);
            Assert.Equal("New Company", companyResponse.BusinessName);
            Assert.NotEqual(0, companyResponse.Id);
        }

        [Fact]
        public async Task UpdateCompany_ReturnsUpdatedCompany_WhenRequestIsValid()
        {
            // Arrange
            var company = new Company
            {
                BusinessName = "Old Name",
                Email = "old@test.com"
            };
            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            var request = new UpdateCompanyRequest
            {
                BusinessName = "Updated Name",
                Email = "updated@test.com"
            };

            // Act
            var result = await _controller.UpdateCompany(company.Id, request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var companyResponse = Assert.IsType<Company>(okResult.Value);
            Assert.Equal("Updated Name", companyResponse.BusinessName);
        }

        [Fact]
        public async Task UpdateCompany_ReturnsNotFound_WhenCompanyDoesNotExist()
        {
            // Arrange
            var request = new UpdateCompanyRequest
            {
                BusinessName = "Test"
            };

            // Act
            var result = await _controller.UpdateCompany(999, request);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task DeleteCompany_ReturnsNoContent_WhenCompanyExists()
        {
            // Arrange
            var company = new Company
            {
                BusinessName = "To Delete"
            };
            _context.Companies.Add(company);
            await _context.SaveChangesAsync();
            var companyId = company.Id;

            // Act
            var result = await _controller.DeleteCompany(companyId);

            // Assert
            Assert.IsType<NoContentResult>(result);
            Assert.Empty(_context.Companies);
        }

        [Fact]
        public async Task DeleteCompany_ReturnsNotFound_WhenCompanyDoesNotExist()
        {
            // Act
            var result = await _controller.DeleteCompany(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}