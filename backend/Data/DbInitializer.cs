using backend.Data;
using backend.Models;
using System;
using System.Linq;

namespace backend.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            if (context.Customers.Any()) return;

            var customers = new Customer[]
            {
                new Customer { FirstName = "Leo", LastName = "Huxley", Phone = "1234567890", Email = "leo.huxley@example.com", Suburb = "Yanderra 2574" },
                new Customer { FirstName = "Miles", LastName = "Corbin", Phone = "2345678901", Email = "miles.corbin@example.com", Suburb = "Woolooware 2230" },
                new Customer { FirstName = "Silas", LastName = "Vale", Phone = "3456789012", Email = "silas.vale@example.com", Suburb = "Carramar 6041" },
                new Customer { FirstName = "Nora", LastName = "Pike", Phone = "3454289033", Email = "nora.pike@example.com", Suburb = "Quinns Rocks 6010" }
            };
            context.Customers.AddRange(customers);
            context.SaveChanges();

            var leads = new Lead[]
            {
                new Lead { Category = LeadCategory.Plumbing, Description = "Leaking pipe under kitchen sink, needs urgent fix", Price = 180m, Status = LeadStatus.Pending, CustomerId = customers[0].Id },
                new Lead { Category = LeadCategory.Electrical, Description = "Install 2 new power outlets in garage", Price = 350m, Status = LeadStatus.Accepted, CustomerId = customers[1].Id },
                new Lead { Category = LeadCategory.Painters, Description = "Paint exterior front door (one coat, includes frame)", Price = 120m, Status = LeadStatus.Pending, CustomerId = customers[2].Id },
                new Lead { Category = LeadCategory.GeneralMaintenance, Description = "Gutter cleaning for 2-story house", Price = 400m, Status = LeadStatus.Rejected, CustomerId = customers[3].Id },
                new Lead { Category = LeadCategory.Flooring, Description = "Replace 5 cracked tiles in bathroom", Price = 275m, Status = LeadStatus.Pending, CustomerId = customers[1].Id },
                new Lead { Category = LeadCategory.InteriorPainters, Description = "Repaint hallway and ceiling (white)", Price = 650m, Status = LeadStatus.Accepted, CustomerId = customers[0].Id }
            };
            context.Leads.AddRange(leads);
            context.SaveChanges();
        }
    }
}
