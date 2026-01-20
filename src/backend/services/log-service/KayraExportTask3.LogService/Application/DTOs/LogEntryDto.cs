namespace KayraExportTask3.LogService.Application.DTOs;

public class LogEntryDto
{
    public Guid Id { get; set; }
    public string Level { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Source { get; set; }
    public string? EventType { get; set; }
    public DateTime Timestamp { get; set; }
    public string? Properties { get; set; }
    public string? Exception { get; set; }
}
