using System.ComponentModel;
using Greenix.McpServer.Services;
using ModelContextProtocol.Server;

namespace Greenix.McpServer.Tools;

/// <summary>
/// MCP tools for customer-related operations.
/// These tools are automatically discovered and registered by the MCP server.
/// </summary>
[McpServerToolType]
public class CustomerTools
{
    /// <summary>
    /// Retrieves customer information by customer ID.
    /// </summary>
    /// <param name="customerId">The unique identifier of the customer.</param>
    /// <param name="customerService">Injected customer service.</param>
    /// <returns>Customer details including contact information and address.</returns>
    [McpServerTool]
    [Description("Get detailed information about a customer by their ID. Returns customer name, contact info, address, and status.")]
    public static async Task<object> GetCustomerInfo(
        [Description("The customer ID to look up (e.g., 1001)")] int customerId,
        ICustomerService customerService)
    {
        // Input validation
        if (customerId <= 0)
        {
            return new
            {
                success = false,
                error = "Invalid customer ID. Customer ID must be a positive integer."
            };
        }

        try
        {
            var customer = await customerService.GetCustomerByIdAsync(customerId);

            if (customer == null)
            {
                return new
                {
                    success = false,
                    error = $"Customer with ID {customerId} not found."
                };
            }

            // Return sanitized customer data (no sensitive internal IDs or system data)
            return new
            {
                success = true,
                customer = new
                {
                    customerId = customer.CustomerId,
                    name = $"{customer.FirstName} {customer.LastName}",
                    firstName = customer.FirstName,
                    lastName = customer.LastName,
                    email = customer.Email,
                    phone = customer.PhoneNumber,
                    address = new
                    {
                        street = customer.Address,
                        city = customer.City,
                        state = customer.State,
                        zipCode = customer.ZipCode
                    },
                    status = customer.Status,
                    customerSince = customer.CreatedDate.ToString("yyyy-MM-dd")
                }
            };
        }
        catch (Exception)
        {
            // Log exception but don't expose internal details to the AI
            return new
            {
                success = false,
                error = "An error occurred while retrieving customer information. Please try again."
            };
        }
    }

    /// <summary>
    /// Searches for customers by name, email, phone, or address.
    /// </summary>
    /// <param name="searchTerm">The search term to match against customer records.</param>
    /// <param name="limit">Maximum number of results to return (default: 10, max: 50).</param>
    /// <param name="customerService">Injected customer service.</param>
    /// <returns>List of matching customers.</returns>
    [McpServerTool]
    [Description("Search for customers by name, email, phone number, or address. Returns a list of matching customers.")]
    public static async Task<object> SearchCustomers(
        [Description("Search term (name, email, phone, or address)")] string searchTerm,
        [Description("Maximum number of results (1-50, default 10)")] int limit = 10,
        ICustomerService customerService = null!)
    {
        // Input validation
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return new
            {
                success = false,
                error = "Search term cannot be empty."
            };
        }

        if (searchTerm.Length < 2)
        {
            return new
            {
                success = false,
                error = "Search term must be at least 2 characters long."
            };
        }

        // Limit validation
        if (limit < 1)
        {
            limit = 10;
        }
        else if (limit > 50)
        {
            limit = 50;
        }

        try
        {
            var customers = await customerService.SearchCustomersAsync(searchTerm, limit);
            var customerList = customers.ToList();

            return new
            {
                success = true,
                count = customerList.Count,
                searchTerm = searchTerm,
                customers = customerList.Select(c => new
                {
                    customerId = c.CustomerId,
                    name = $"{c.FirstName} {c.LastName}",
                    email = c.Email,
                    phone = c.PhoneNumber,
                    city = c.City,
                    state = c.State,
                    status = c.Status
                })
            };
        }
        catch (Exception)
        {
            return new
            {
                success = false,
                error = "An error occurred while searching for customers. Please try again."
            };
        }
    }

    /// <summary>
    /// Retrieves service history for a specific customer.
    /// </summary>
    /// <param name="customerId">The customer ID to get service history for.</param>
    /// <param name="limit">Maximum number of service records to return (default: 10, max: 100).</param>
    /// <param name="customerService">Injected customer service.</param>
    /// <returns>List of service history records for the customer.</returns>
    [McpServerTool]
    [Description("Get the service history for a customer. Returns past and scheduled services with dates, types, and costs.")]
    public static async Task<object> GetServiceHistory(
        [Description("The customer ID to get service history for")] int customerId,
        [Description("Maximum number of records (1-100, default 10)")] int limit = 10,
        ICustomerService customerService = null!)
    {
        // Input validation
        if (customerId <= 0)
        {
            return new
            {
                success = false,
                error = "Invalid customer ID. Customer ID must be a positive integer."
            };
        }

        // Limit validation
        if (limit < 1)
        {
            limit = 10;
        }
        else if (limit > 100)
        {
            limit = 100;
        }

        try
        {
            var serviceHistory = await customerService.GetServiceHistoryAsync(customerId, limit);
            var historyList = serviceHistory.ToList();

            return new
            {
                success = true,
                customerId = customerId,
                count = historyList.Count,
                services = historyList.Select(sh => new
                {
                    serviceId = sh.ServiceId,
                    serviceDate = sh.ServiceDate.ToString("yyyy-MM-dd"),
                    serviceType = sh.ServiceType,
                    description = sh.Description,
                    technician = sh.TechnicianName,
                    cost = sh.Cost,
                    status = sh.Status
                })
            };
        }
        catch (Exception)
        {
            return new
            {
                success = false,
                error = "An error occurred while retrieving service history. Please try again."
            };
        }
    }
}
