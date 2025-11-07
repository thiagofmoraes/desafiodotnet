using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    public class LeadService : ILeadService
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        public LeadService(AppDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }
        private const decimal DiscountPrice = 500.0m;
        private const decimal Discount = 0.10m;

        private void ApplyDiscount(Lead lead)
        {
            if (lead.Price > DiscountPrice)
            {
                var discountAmount = lead.Price * Discount;
                lead.Price -= discountAmount;
            }
        }

        public async Task<Lead> CreateLeadAsync(Lead lead)
        {
            ApplyDiscount(lead); 

            _context.Leads.Add(lead);
            await _context.SaveChangesAsync();
            return lead;
        }

        public async Task<Lead?> UpdateLeadAsync(int id, LeadUpdateDto leadDto)
        {
            var lead = await _context.Leads.FindAsync(id);
            if (lead == null) return null;

            var oldStatus = lead.Status;
            
            if (leadDto.Price.HasValue)
            {
                lead.Price = leadDto.Price.Value;
                ApplyDiscount(lead);
            }

            if (leadDto.Status.HasValue)
            {
                lead.Status = leadDto.Status.Value;
            }

            await _context.SaveChangesAsync();
            
            await _context.Entry(lead).Reference(l => l.Customer).LoadAsync();

            if (lead.Status == LeadStatus.Accepted && oldStatus != LeadStatus.Accepted)
            {
                var customerName = $"{lead.Customer?.FirstName} {lead.Customer?.LastName}".Trim();

                var subject = $"Lead Accepted: #{lead.Id} - {(!string.IsNullOrWhiteSpace(customerName) ? customerName : "Customer")}";
                var body = $@"""
                    The bellow lead was marked as Accepted:

                    ID: {lead.Id}
                    Customer: {(!string.IsNullOrWhiteSpace(customerName) ? customerName : "Customer")}
                    Descriptiom: {lead.Description}
                    Final Price:  ${lead.Price:F2} USD
                    """;

                await _emailService.SendEmailAsync("vendas@test.com", subject, body);
            }

            return lead;
        }


        public async Task<IEnumerable<Lead>> GetAllLeadsAsync()
        {
            return await _context.Leads
                                 .Include(l => l.Customer)
                                 .ToListAsync();
        }

        public async Task<Lead?> GetLeadByIdAsync(int id)
        {
            return await _context.Leads
                                 .Include(l => l.Customer)
                                 .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<bool> DeleteLeadAsync(int id)
        {
            var lead = await _context.Leads.FindAsync(id);
            if (lead == null) return false;
            
            _context.Leads.Remove(lead);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}