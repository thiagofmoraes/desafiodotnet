using backend.Data;
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace backend.Tests
{
    public class LeadServiceTests
    {
        // https://learn.microsoft.com/en-us/ef/core/testing/testing-without-the-database
        // por mais que seja desencorajado o uso de db fake em memória, para este teste não terá problema
        // gracas a simplicidade.
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;
            
            var context = new AppDbContext(options);
            SeedData(context);
            return context;
        }

        private void SeedData(AppDbContext context)
        {
            var customer1 = new Customer { Id = 1, FirstName = "Customer", LastName = "One", Email = "teste@cliente.com" };
            context.Customers.Add(customer1);

            context.Leads.AddRange(
                new Lead 
                { 
                    Id = 1, Description = "A description", Price = 100, 
                    CustomerId = 1, Customer = customer1,
                    Status = LeadStatus.Pending
                },
                new Lead 
                { 
                    Id = 2, Description = "A description 2", Price = 200, 
                    CustomerId = 1, Customer = customer1,
                    Status = LeadStatus.Accepted
                }
            );
            context.SaveChanges();
        }


        [Fact]
        public async Task CreateLeadAsync_AppliesDiscount_WhenPriceIsOver500()
        {
            // Arrange
            await using var context = GetInMemoryDbContext();
            var TestEmailService = new TestEmailService();
            var service = new LeadService(context, TestEmailService);

            var newLead = new Lead { Description = "Lead with discount", Price = 600m, CustomerId = 1 };

            // Act
            var createdLead = await service.CreateLeadAsync(newLead);

            // (600 * 0.9 = 540)
            Assert.Equal(540m, createdLead.Price); 
        }

        [Fact]
        public async Task CreateLeadAsync_DoesNotApplyDiscount_WhenPriceIsUnder500()
        {
            // Arrange
            await using var context = GetInMemoryDbContext();
            var TestEmailService = new TestEmailService();
            var service = new LeadService(context, TestEmailService);

            var newLead = new Lead { Description = "Lead with no discount", Price = 400m, CustomerId = 1 };

            // Act
            var createdLead = await service.CreateLeadAsync(newLead);

            // 400
            Assert.Equal(400m, createdLead.Price);
        }

        [Fact]
        public async Task UpdateLeadAsync_SendsEmail_WhenStatusChangesFromPendingToAccepted()
        {
            // Arrange
            await using var context = GetInMemoryDbContext();
            var TestEmailService = new TestEmailService();
            var service = new LeadService(context, TestEmailService);
            
            int leadId = 1;
            var dto = new LeadUpdateDto { Status = LeadStatus.Accepted };

            // Act
            await service.UpdateLeadAsync(leadId, dto);


            Assert.True(TestEmailService.EmailWasSent);
            Assert.Equal("vendas@test.com", TestEmailService.LastRecipient);
            Assert.Contains("Lead Accepted: #1", TestEmailService.LastSubject);
        }

        [Fact]
        public async Task UpdateLeadAsync_DoesNotSendEmail_WhenStatusIsAlreadyAccepted()
        {
            // Arrange
            await using var context = GetInMemoryDbContext();
            var TestEmailService = new TestEmailService();
            var service = new LeadService(context, TestEmailService);

            int leadId = 2;

            var dto = new LeadUpdateDto { Description = "New description" };

            // Act
            await service.UpdateLeadAsync(leadId, dto);

            Assert.False(TestEmailService.EmailWasSent);
        }
        
        
    }
}