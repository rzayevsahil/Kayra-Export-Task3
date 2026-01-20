using KayraExportTask3.LogService.Application.DTOs;
using KayraExportTask3.LogService.Infrastructure.Data;
using KayraExportTask3.Shared.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KayraExportTask3.LogService.Application.Queries;

public class GetLogsQuery : IRequest<Result<List<LogEntryDto>>>
{
    public string? Level { get; set; }
    public string? Source { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

public class GetLogsQueryHandler : IRequestHandler<GetLogsQuery, Result<List<LogEntryDto>>>
{
    private readonly LogDbContext _context;

    public GetLogsQueryHandler(LogDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<LogEntryDto>>> Handle(GetLogsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.LogEntries.AsQueryable();

        if (!string.IsNullOrEmpty(request.Level))
        {
            query = query.Where(l => l.Level == request.Level);
        }

        if (!string.IsNullOrEmpty(request.Source))
        {
            query = query.Where(l => l.Source == request.Source);
        }

        if (request.FromDate.HasValue)
        {
            query = query.Where(l => l.Timestamp >= request.FromDate.Value);
        }

        if (request.ToDate.HasValue)
        {
            query = query.Where(l => l.Timestamp <= request.ToDate.Value);
        }

        var logs = await query
            .OrderByDescending(l => l.Timestamp)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(l => new LogEntryDto
            {
                Id = l.Id,
                Level = l.Level,
                Message = l.Message,
                Source = l.Source,
                EventType = l.EventType,
                Timestamp = l.Timestamp,
                Properties = l.Properties,
                Exception = l.Exception
            })
            .ToListAsync(cancellationToken);

        return Result.Success(logs);
    }
}
