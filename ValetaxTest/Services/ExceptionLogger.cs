using ValetaxTest.Data;
using ValetaxTest.Models;
using ValetaxTest.Services.Contracts;

namespace ValetaxTest.Services
{
    public class ExceptionLogger : IExceptionLogger
    {
        private readonly ApplicationDbContext _db;

        public ExceptionLogger(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task LogAsync(ExceptionLog log)
        {
            _db.ExceptionLogs.Add(log);
            await _db.SaveChangesAsync();
        }
    }
}
