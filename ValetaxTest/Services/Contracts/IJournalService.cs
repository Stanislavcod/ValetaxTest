using ValetaxTest.Models.Dtos;

namespace ValetaxTest.Services.Contracts;

public interface IJournalService
{
    Task<MRange<MJournalInfo>> GetRangeAsync(int skip, int take, JournalFilter? filter, CancellationToken ct);
    Task<MJournal> GetSingleAsync(long id, CancellationToken ct);
}

