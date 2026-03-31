using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fakturovator.API.Controllers;
using Fakturovator.API.DTOs;
using Fakturovator.API.Data;
using Fakturovator.API.Models;
using Xunit;

namespace Fakturovator.API.Tests.Controllers
{
    public class InvoicesControllerTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly InvoicesController _controller;

        public InvoicesControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new ApplicationDbContext(options);
            _controller = new InvoicesController(_context);
        }

        private async Task SetupTestData()
        {
            var company = new Company
            {
                BusinessName = "Test Company",
                Email = "company@test.com"
            };
            var client = new Client
            {
                BusinessName = "Test Client",
                Email = "client@test.com"
            };
            _context.Companies.Add(company);
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetInvoices_ReturnsEmptyList_WhenNoInvoicesExist()
        {
            // Act
            var result = await _controller.GetInvoices();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var invoices = Assert.IsAssignableFrom<IEnumerable<InvoiceResponse>>(okResult.Value);
            Assert.Empty(invoices);
        }

        [Fact]
        public async Task GetInvoices_ReturnsInvoices_WhenInvoicesExist()
        {
            // Arrange
            await SetupTestData();
            var company = await _context.Companies.FirstAsync();
            var client = await _context.Clients.FirstAsync();

            var invoice = new Invoice
            {
                SupplierCompanyId = company.Id,
                CustomerClientId = client.Id,
                InvoiceNumber = "INV-001",
                InvoiceType = "Invoice",
                DateOfIssue = DateTime.UtcNow,
                Currency = "EUR"
            };
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetInvoices();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var invoices = Assert.IsAssignableFrom<IEnumerable<InvoiceResponse>>(okResult.Value);
            Assert.Single(invoices);
            Assert.Equal("INV-001", invoices.First().InvoiceNumber);
        }

        [Fact]
        public async Task GetInvoice_ReturnsNotFound_WhenInvoiceDoesNotExist()
        {
            // Act
            var result = await _controller.GetInvoice(999);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetInvoice_ReturnsInvoice_WithCalculatedTotals()
        {
            // Arrange
            await SetupTestData();
            var company = await _context.Companies.FirstAsync();
            var client = await _context.Clients.FirstAsync();

            var invoice = new Invoice
            {
                SupplierCompanyId = company.Id,
                CustomerClientId = client.Id,
                InvoiceNumber = "INV-002",
                InvoiceType = "Invoice",
                DateOfIssue = DateTime.UtcNow,
                Currency = "EUR"
            };
            invoice.Items.Add(new InvoiceItem
            {
                ItemDescription = "Test Item",
                Unit = "ks",
                Quantity = 2,
                PricePerUnit = 100,
                VatRate = 20
            });
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetInvoice(invoice.Id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var invoiceResponse = Assert.IsType<InvoiceResponse>(okResult.Value);
            Assert.Equal("INV-002", invoiceResponse.InvoiceNumber);
            Assert.Single(invoiceResponse.Items);
            Assert.Equal(200, invoiceResponse.Subtotal); // 2 * 100
            Assert.Equal(40, invoiceResponse.TotalVat); // 200 * 20%
            Assert.Equal(240, invoiceResponse.TotalWithVat); // 200 + 40
        }

        [Fact]
        public async Task CreateInvoice_ReturnsCreatedInvoice_WhenRequestIsValid()
        {
            // Arrange
            await SetupTestData();
            var company = await _context.Companies.FirstAsync();
            var client = await _context.Clients.FirstAsync();

            var request = new CreateInvoiceRequest
            {
                SupplierCompanyId = company.Id,
                CustomerClientId = client.Id,
                InvoiceNumber = "INV-003",
                InvoiceType = "Invoice",
                DateOfIssue = DateTime.UtcNow,
                Currency = "EUR",
                Items = new List<CreateInvoiceItemRequest>
                {
                    new CreateInvoiceItemRequest
                    {
                        ItemDescription = "New Item",
                        Unit = "ks",
                        Quantity = 1,
                        PricePerUnit = 50,
                        VatRate = 20
                    }
                }
            };

            // Act
            var result = await _controller.CreateInvoice(request);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var invoiceResponse = Assert.IsType<InvoiceResponse>(createdResult.Value);
            Assert.Equal("INV-003", invoiceResponse.InvoiceNumber);
            Assert.Single(invoiceResponse.Items);
        }

        [Fact]
        public async Task UpdateInvoice_ReturnsUpdatedInvoice_WhenRequestIsValid()
        {
            // Arrange
            await SetupTestData();
            var company = await _context.Companies.FirstAsync();
            var client = await _context.Clients.FirstAsync();

            var invoice = new Invoice
            {
                SupplierCompanyId = company.Id,
                CustomerClientId = client.Id,
                InvoiceNumber = "INV-004",
                InvoiceType = "Invoice",
                DateOfIssue = DateTime.UtcNow,
                Currency = "EUR"
            };
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            var request = new UpdateInvoiceRequest
            {
                SupplierCompanyId = company.Id,
                CustomerClientId = client.Id,
                InvoiceNumber = "INV-004-UPDATED",
                InvoiceType = "Proforma",
                DateOfIssue = DateTime.UtcNow,
                Currency = "EUR",
                Items = new List<CreateInvoiceItemRequest>
                {
                    new CreateInvoiceItemRequest
                    {
                        ItemDescription = "Updated Item",
                        Unit = "hod",
                        Quantity = 5,
                        PricePerUnit = 100,
                        VatRate = 10
                    }
                }
            };

            // Act
            var result = await _controller.UpdateInvoice(invoice.Id, request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var invoiceResponse = Assert.IsType<InvoiceResponse>(okResult.Value);
            Assert.Equal("INV-004-UPDATED", invoiceResponse.InvoiceNumber);
            Assert.Equal("Proforma", invoiceResponse.InvoiceType);
        }

        [Fact]
        public async Task UpdateInvoice_ReturnsNotFound_WhenInvoiceDoesNotExist()
        {
            // Arrange
            await SetupTestData();
            var company = await _context.Companies.FirstAsync();
            var client = await _context.Clients.FirstAsync();

            var request = new UpdateInvoiceRequest
            {
                SupplierCompanyId = company.Id,
                CustomerClientId = client.Id,
                InvoiceNumber = "INV-TEST",
                DateOfIssue = DateTime.UtcNow,
                Items = new List<CreateInvoiceItemRequest>()
            };

            // Act
            var result = await _controller.UpdateInvoice(999, request);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task DeleteInvoice_ReturnsNoContent_WhenInvoiceExists()
        {
            // Arrange
            await SetupTestData();
            var company = await _context.Companies.FirstAsync();
            var client = await _context.Clients.FirstAsync();

            var invoice = new Invoice
            {
                SupplierCompanyId = company.Id,
                CustomerClientId = client.Id,
                InvoiceNumber = "INV-005",
                DateOfIssue = DateTime.UtcNow,
                Currency = "EUR"
            };
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
            var invoiceId = invoice.Id;

            // Act
            var result = await _controller.DeleteInvoice(invoiceId);

            // Assert
            Assert.IsType<NoContentResult>(result);
            Assert.Empty(_context.Invoices);
        }

        [Fact]
        public async Task DeleteInvoice_ReturnsNotFound_WhenInvoiceDoesNotExist()
        {
            // Act
            var result = await _controller.DeleteInvoice(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}