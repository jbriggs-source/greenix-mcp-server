using Greenix.McpServer.Models;

namespace Greenix.McpServer.Services;

/// <summary>
/// Service interface for customer operations.
/// </summary>
public interface ICustomerService
{
    /// <summary>
    /// Retrieves a customer by their ID.
    /// </summary>
    /// <param name="customerId">The customer ID to search for.</param>
    /// <returns>The customer if found, null otherwise.</returns>
    Task<Customer?> GetCustomerByIdAsync(int customerId);

    /// <summary>
    /// Searches for customers by various criteria.
    /// </summary>
    /// <param name="searchTerm">Search term (name, email, phone).</param>
    /// <param name="limit">Maximum number of results to return.</param>
    /// <returns>List of matching customers.</returns>
    Task<IEnumerable<Customer>> SearchCustomersAsync(string searchTerm, int limit = 10);

    /// <summary>
    /// Retrieves service history for a customer.
    /// </summary>
    /// <param name="customerId">The customer ID.</param>
    /// <param name="limit">Maximum number of records to return.</param>
    /// <returns>List of service history records.</returns>
    Task<IEnumerable<ServiceHistory>> GetServiceHistoryAsync(int customerId, int limit = 10);
}
