namespace KayraExportTask3.LogService.Domain.Entities;

/// <summary>
/// Log entry entity for storing application logs
/// </summary>
public class LogEntry
{
    public Guid Id { get; set; }
    public string Level { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Source { get; set; }
    public string? EventType { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? Properties { get; set; } // JSON string for additional properties
    public string? Exception { get; set; }
}
