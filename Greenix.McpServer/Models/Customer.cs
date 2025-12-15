namespace Greenix.McpServer.Models;

/// <summary>
/// Represents a customer in the Greenix system.
/// </summary>
public class Customer
{
    /// <summary>
    /// Unique identifier for the customer.
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Customer's first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Customer's last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Customer's email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Customer's phone number.
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Customer's service address.
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Customer's city.
    /// </summary>
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Customer's state.
    /// </summary>
    public string State { get; set; } = string.Empty;

    /// <summary>
    /// Customer's ZIP code.
    /// </summary>
    public string ZipCode { get; set; } = string.Empty;

    /// <summary>
    /// Customer status (Active, Inactive, Cancelled).
    /// </summary>
    public string Status { get; set; } = "Active";

    /// <summary>
    /// Date when the customer was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }
}
