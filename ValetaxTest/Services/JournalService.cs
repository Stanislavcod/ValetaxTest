using Microsoft.EntityFrameworkCore;
using ValetaxTest.Abstractions.Repositories;
using ValetaxTest.Exceptions;
using ValetaxTest.Models;
using ValetaxTest.Models.Dtos;
using ValetaxTest.Services.Contracts;

namespace ValetaxTest.Services;

public class JournalService : IJournalService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<ExceptionLog> _exceptionRepository;

    public JournalService(IUnitOfWork unitOfWork, IRepository<ExceptionLog> exceptionRepository)
    {
        _unitOfWork = unitOfWork;
        _exceptionRepository = exceptionRepository;
    }

    public async Task<MRange<MJournalInfo>> GetRangeAsync(int skip, int take, JournalFilter? filter, CancellationToken ct)
    {
        if (take <= 0)
            throw new SecureException("take must be positive");
        if (skip < 0)
            throw new SecureException("skip must be non-negative");

        var query = _exceptionRepository.Query();

        if (filter?.From is not null)
            query = query.Where(e => e.Timestamp >= filter.From.Value);

        if (filter?.To is not null)
            query = query.Where(e => e.Timestamp <= filter.To.Value);

        if (!string.IsNullOrWhiteSpace(filter?.Search))
            query = query.Where(e =>
                e.Message.Contains(filter.Search!) ||
                e.StackTrace.Contains(filter.Search!));

        var totalCount = await query.CountAsync(ct);

        var logs = await query
            .OrderByDescending(e => e.Timestamp)
            .Skip(skip)
            .Take(take)
            .AsNoTracking()
            .ToListAsync(ct);

        var items = logs.Select(e => new MJournalInfo(
            Id: e.Id,
            EventId: e.EventId.ToString(),
            CreatedAt: e.Timestamp
        )).ToList();

        return new MRange<MJournalInfo>(skip, totalCount, items);
    }

    public async Task<MJournal> GetSingleAsync(long id, CancellationToken ct)
    {
        var log = await _exceptionRepository.Query()
            .FirstOrDefaultAsync(e => e.Id == id, ct);

        if (log is null)
            throw new SecureException($"Journal entry {id} not found");

        var info = $@"Type: {log.Type}
            Message: {log.Message}
            Timestamp: {log.Timestamp:yyyy-MM-dd HH:mm:ss.fff} UTC
            Event ID: {log.EventId}
            Query Parameters: {log.QueryParameters ?? "N/A"}
            Body: {log.Body ?? "N/A"}
            Stack Trace:
            {log.StackTrace}";

        return new MJournal(
            Id: log.Id,
            EventId: log.EventId.ToString(),
            CreatedAt: log.Timestamp,
            Info: info
        );
    }
}
