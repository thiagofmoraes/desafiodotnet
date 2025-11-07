using backend.Dtos;
using backend.Models;

namespace backend.Services
{
    public interface ILeadService
    {
        Task<IEnumerable<Lead>> GetAllLeadsAsync();
        Task<Lead?> GetLeadByIdAsync(int id);
        Task<Lead> CreateLeadAsync(Lead lead);
        Task<Lead?> UpdateLeadAsync(int id, LeadUpdateDto leadDto);
        Task<bool> DeleteLeadAsync(int id);
    }
}