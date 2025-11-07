using backend.Controllers;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Moq; // Importante: Pacote Moq
using Xunit; // Importante: Pacote xUnit
using System.Threading.Tasks;

namespace backend.Tests
{
    public class CustomerControllerTests
    {
        // Variáveis globais para o mock e o controller
        private readonly Mock<ICustomerService> _mockCustomerService;
        private readonly CustomersController _controller;

        // --- SETUP (Construtor) ---
        // Isso é executado antes de CADA teste
        public CustomerControllerTests()
        {
            // 1. Criamos um "Mock" (um simulador) da interface ICustomerService
            _mockCustomerService = new Mock<ICustomerService>();
            
            // 2. Criamos uma instância real do CustomersController,
            //    mas injetamos o serviço "falso" (o mock) nele.
            _controller = new CustomersController(_mockCustomerService.Object);
        }

        // --- TESTE 1 (Essencial) ---
        [Fact]
        public async Task GetCustomer_ReturnsNotFound_WhenServiceReturnsNull()
        {
            // Arrange
            int inexsitentID = 99;
            
            _mockCustomerService.Setup(service => service.GetCustomerByIdAsync(inexsitentID))
                            .ReturnsAsync((Customer?)null);

            // Act
            var result = await _controller.GetCustomer(inexsitentID);
            
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetCustomer_ReturnsOk_WhenServiceReturnsCustomer()
        {
            // Arrange
            int existingId = 1;
            var fakeCustomer = new Customer 
            { 
                Id = existingId, 
                FirstName = "Customer", 
                LastName = "Two",
                Suburb = "Street 123"
            };
            _mockCustomerService.Setup(service => service.GetCustomerByIdAsync(existingId))
                            .ReturnsAsync(fakeCustomer);
            
            // Act
            var result = await _controller.GetCustomer(existingId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            
            var returnedCustomer = Assert.IsType<Customer>(okResult.Value);
            
            Assert.Equal(existingId, returnedCustomer.Id);
            Assert.Equal("Customer", returnedCustomer.FirstName);
            Assert.Equal("Two", returnedCustomer.LastName);
            Assert.Equal("Street 123", returnedCustomer.Suburb);
        }
    }
}