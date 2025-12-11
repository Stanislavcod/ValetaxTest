using ValetaxTest.Models.Dtos;

namespace ValetaxTest.Services.Contracts;

public interface IJournalService
{
    Task<MRange<MJournalInfo>> GetAsync(int skip, int take, JournalFilter? filter, CancellationToken ct);
    Task<MJournal> GetAsync(long id, CancellationToken ct);
}

