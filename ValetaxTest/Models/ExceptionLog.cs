namespace ValetaxTest.Models
{
    public class ExceptionLog
    {
        public long Id { get; set; }
        public Guid EventId { get; set; } = Guid.NewGuid();
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Type { get; set; } = null!;
        public string Message { get; set; } = null!;
        public string StackTrace { get; set; } = null!;
        public string? QueryParameters { get; set; }
        public string? Body { get; set; }
    }
}
