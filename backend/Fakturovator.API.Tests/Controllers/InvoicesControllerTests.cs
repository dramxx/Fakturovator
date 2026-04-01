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

        private async Task SetupTestData()
        {
            var company = new Company { BusinessName = "Test Company", Email = "company@test.com", UserId = 1 };
            var client = new Client { BusinessName = "Test Client", Email = "client@test.com", UserId = 1 };
            _context.Companies.Add(company);
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetInvoices_ReturnsEmptyList_WhenNoInvoicesExist()
        {
            var result = await _controller.GetInvoices();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var invoices = Assert.IsAssignableFrom<IEnumerable<InvoiceResponse>>(okResult.Value);
            Assert.Empty(invoices);
        }

        [Fact]
        public async Task GetInvoices_ReturnsInvoices_WhenInvoicesExist()
        {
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
                Currency = "EUR",
                UserId = 1
            };
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            var result = await _controller.GetInvoices();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var invoices = Assert.IsAssignableFrom<IEnumerable<InvoiceResponse>>(okResult.Value);
            Assert.Single(invoices);
            Assert.Equal("INV-001", invoices.First().InvoiceNumber);
        }

        [Fact]
        public async Task GetInvoice_ReturnsNotFound_WhenInvoiceDoesNotExist()
        {
            var result = await _controller.GetInvoice(999);
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetInvoice_ReturnsInvoice_WithCalculatedTotals()
        {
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
                Currency = "EUR",
                UserId = 1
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

            var result = await _controller.GetInvoice(invoice.Id);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var invoiceResponse = Assert.IsType<InvoiceResponse>(okResult.Value);
            Assert.Equal("INV-002", invoiceResponse.InvoiceNumber);
            Assert.Single(invoiceResponse.Items);
            Assert.Equal(200, invoiceResponse.Subtotal);
            Assert.Equal(40, invoiceResponse.TotalVat);
            Assert.Equal(240, invoiceResponse.TotalWithVat);
        }

        [Fact]
        public async Task CreateInvoice_ReturnsCreatedInvoice_WhenRequestIsValid()
        {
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

            var result = await _controller.CreateInvoice(request);
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var invoiceResponse = Assert.IsType<InvoiceResponse>(createdResult.Value);
            Assert.Equal("INV-003", invoiceResponse.InvoiceNumber);
            Assert.Single(invoiceResponse.Items);
        }

        [Fact]
        public async Task UpdateInvoice_ReturnsUpdatedInvoice_WhenRequestIsValid()
        {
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
                Currency = "EUR",
                UserId = 1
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

            var result = await _controller.UpdateInvoice(invoice.Id, request);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var invoiceResponse = Assert.IsType<InvoiceResponse>(okResult.Value);
            Assert.Equal("INV-004-UPDATED", invoiceResponse.InvoiceNumber);
            Assert.Equal("Proforma", invoiceResponse.InvoiceType);
        }

        [Fact]
        public async Task UpdateInvoice_ReturnsNotFound_WhenInvoiceDoesNotExist()
        {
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

            var result = await _controller.UpdateInvoice(999, request);
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task DeleteInvoice_ReturnsNoContent_WhenInvoiceExists()
        {
            await SetupTestData();
            var company = await _context.Companies.FirstAsync();
            var client = await _context.Clients.FirstAsync();

            var invoice = new Invoice
            {
                SupplierCompanyId = company.Id,
                CustomerClientId = client.Id,
                InvoiceNumber = "INV-005",
                DateOfIssue = DateTime.UtcNow,
                Currency = "EUR",
                UserId = 1
            };
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
            var invoiceId = invoice.Id;

            var result = await _controller.DeleteInvoice(invoiceId);
            Assert.IsType<NoContentResult>(result);
            Assert.Empty(_context.Invoices);
        }

        [Fact]
        public async Task DeleteInvoice_ReturnsNotFound_WhenInvoiceDoesNotExist()
        {
            var result = await _controller.DeleteInvoice(999);
            Assert.IsType<NotFoundResult>(result);
        }

        public void Dispose() => _context.Dispose();
    }
}
