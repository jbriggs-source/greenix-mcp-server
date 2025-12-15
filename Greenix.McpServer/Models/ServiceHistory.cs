namespace Greenix.McpServer.Models;

/// <summary>
/// Represents a service history record for a customer.
/// </summary>
public class ServiceHistory
{
    /// <summary>
    /// Unique identifier for the service record.
    /// </summary>
    public int ServiceId { get; set; }

    /// <summary>
    /// Customer ID associated with this service.
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Date of service.
    /// </summary>
    public DateTime ServiceDate { get; set; }

    /// <summary>
    /// Type of service performed.
    /// </summary>
    public string ServiceType { get; set; } = string.Empty;

    /// <summary>
    /// Description of service performed.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Technician who performed the service.
    /// </summary>
    public string TechnicianName { get; set; } = string.Empty;

    /// <summary>
    /// Service cost.
    /// </summary>
    public decimal Cost { get; set; }

    /// <summary>
    /// Service status (Scheduled, Completed, Cancelled).
    /// </summary>
    public string Status { get; set; } = "Scheduled";
}
