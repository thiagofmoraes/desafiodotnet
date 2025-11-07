using backend.Models;
using backend.Dtos;

namespace backend.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetAllCustomersAsync();
        Task<Customer?> GetCustomerByIdAsync(int id);
        Task<Customer> CreateCustomerAsync(Customer customer);
        Task<Customer?> UpdateCustomerAsync(int id, CustomerUpdateDto patchDto);
        Task<bool> DeleteCustomerAsync(int id);
    }
}