using Greenix.McpServer.Models;

namespace Greenix.McpServer.Services;

/// <summary>
/// Mock implementation of ICustomerService for demonstration purposes.
/// In production, this would connect to the actual Greenix database.
/// </summary>
public class MockCustomerService : ICustomerService
{
    private readonly List<Customer> _customers;
    private readonly List<ServiceHistory> _serviceHistories;

    public MockCustomerService()
    {
        // Initialize with sample data
        _customers = new List<Customer>
        {
            new Customer
            {
                CustomerId = 1001,
                FirstName = "John",
                LastName = "Smith",
                Email = "john.smith@example.com",
                PhoneNumber = "(555) 123-4567",
                Address = "123 Main St",
                City = "Salt Lake City",
                State = "UT",
                ZipCode = "84101",
                Status = "Active",
                CreatedDate = DateTime.Now.AddYears(-2)
            },
            new Customer
            {
                CustomerId = 1002,
                FirstName = "Sarah",
                LastName = "Johnson",
                Email = "sarah.johnson@example.com",
                PhoneNumber = "(555) 234-5678",
                Address = "456 Oak Ave",
                City = "Provo",
                State = "UT",
                ZipCode = "84601",
                Status = "Active",
                CreatedDate = DateTime.Now.AddYears(-1)
            },
            new Customer
            {
                CustomerId = 1003,
                FirstName = "Michael",
                LastName = "Williams",
                Email = "m.williams@example.com",
                PhoneNumber = "(555) 345-6789",
                Address = "789 Pine Rd",
                City = "Ogden",
                State = "UT",
                ZipCode = "84401",
                Status = "Active",
                CreatedDate = DateTime.Now.AddMonths(-6)
            }
        };

        _serviceHistories = new List<ServiceHistory>
        {
            new ServiceHistory
            {
                ServiceId = 5001,
                CustomerId = 1001,
                ServiceDate = DateTime.Now.AddDays(-30),
                ServiceType = "Pest Control - Quarterly",
                Description = "General pest treatment - exterior and interior",
                TechnicianName = "Mike Rodriguez",
                Cost = 95.00m,
                Status = "Completed"
            },
            new ServiceHistory
            {
                ServiceId = 5002,
                CustomerId = 1001,
                ServiceDate = DateTime.Now.AddDays(-120),
                ServiceType = "Pest Control - Quarterly",
                Description = "General pest treatment with spider web removal",
                TechnicianName = "Mike Rodriguez",
                Cost = 95.00m,
                Status = "Completed"
            },
            new ServiceHistory
            {
                ServiceId = 5003,
                CustomerId = 1002,
                ServiceDate = DateTime.Now.AddDays(-15),
                ServiceType = "Lawn Care - Fertilization",
                Description = "Spring fertilization and weed control",
                TechnicianName = "David Chen",
                Cost = 125.00m,
                Status = "Completed"
            },
            new ServiceHistory
            {
                ServiceId = 5004,
                CustomerId = 1003,
                ServiceDate = DateTime.Now.AddDays(7),
                ServiceType = "Pest Control - Initial",
                Description = "Initial pest control treatment",
                TechnicianName = "Mike Rodriguez",
                Cost = 149.00m,
                Status = "Scheduled"
            }
        };
    }

    public Task<Customer?> GetCustomerByIdAsync(int customerId)
    {
        var customer = _customers.FirstOrDefault(c => c.CustomerId == customerId);
        return Task.FromResult(customer);
    }

    public Task<IEnumerable<Customer>> SearchCustomersAsync(string searchTerm, int limit = 10)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return Task.FromResult(_customers.Take(limit));
        }

        var searchLower = searchTerm.ToLower();
        var results = _customers.Where(c =>
            c.FirstName.ToLower().Contains(searchLower) ||
            c.LastName.ToLower().Contains(searchLower) ||
            c.Email.ToLower().Contains(searchLower) ||
            c.PhoneNumber.Contains(searchTerm) ||
            c.Address.ToLower().Contains(searchLower) ||
            c.City.ToLower().Contains(searchLower) ||
            c.ZipCode.Contains(searchTerm)
        ).Take(limit);

        return Task.FromResult(results);
    }

    public Task<IEnumerable<ServiceHistory>> GetServiceHistoryAsync(int customerId, int limit = 10)
    {
        var history = _serviceHistories
            .Where(sh => sh.CustomerId == customerId)
            .OrderByDescending(sh => sh.ServiceDate)
            .Take(limit);

        return Task.FromResult(history);
    }
}
