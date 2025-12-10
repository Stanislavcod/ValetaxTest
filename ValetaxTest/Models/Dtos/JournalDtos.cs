namespace ValetaxTest.Models.Dtos;

public record JournalRangeRequest(int Skip, int Take, JournalFilter? Filter);

public record JournalFilter(DateTime? From, DateTime? To, string? Search);

public record MJournal(long Id, string EventId, DateTime CreatedAt, string Text);

public record MJournalInfo(long Id, string EventId, DateTime CreatedAt);

public record MRange<T>(int Skip, int Count, IReadOnlyList<T> Items);
