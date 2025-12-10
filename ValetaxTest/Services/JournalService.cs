using Microsoft.EntityFrameworkCore;
using ValetaxTest.Abstractions.Repositories;
using ValetaxTest.Exceptions;
using ValetaxTest.Models;
using ValetaxTest.Models.Dtos;

namespace ValetaxTest.Services;

public class JournalService
{
    private readonly IUnitOfWork _unitOfWork;

    public JournalService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<MRange<MJournalInfo>> GetRangeAsync(int skip, int take, JournalFilter? filter, CancellationToken ct)
    {
        if (take <= 0)
            throw new SecureException("take must be positive");
        if (skip < 0)
            throw new SecureException("skip must be non-negative");

        var repo = _unitOfWork.Repository<ExceptionLog>();
        var query = repo.Query();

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
        var repo = _unitOfWork.Repository<ExceptionLog>();

        var log = await repo.Query()
            .FirstOrDefaultAsync(e => e.Id == id, ct);

        if (log is null)
            throw new SecureException($"Journal entry {id} not found");

        return new MJournal(
            Id: log.Id,
            EventId: log.EventId.ToString(),
            CreatedAt: log.Timestamp,
            Text: log.Message
        );
    }
}
