// Em Services/CustomerService.cs
using backend.Data;
using backend.Models;
using backend.Dtos;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;

        public CustomerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task<Customer> CreateCustomerAsync(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<Customer?> UpdateCustomerAsync(int id, CustomerUpdateDto CustomerUpdateDto)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return null;

            if (CustomerUpdateDto.FirstName != null) customer.FirstName = CustomerUpdateDto.FirstName;
            if (CustomerUpdateDto.LastName != null)  customer.LastName  = CustomerUpdateDto.LastName;
            if (CustomerUpdateDto.Email != null)     customer.Email     = CustomerUpdateDto.Email;
            if (CustomerUpdateDto.Phone != null)     customer.Phone     = CustomerUpdateDto.Phone;
            if (CustomerUpdateDto.Suburb != null)    customer.Suburb    = CustomerUpdateDto.Suburb;

            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return false;

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true; 
        }
    }
}