using ValetaxTest.Models;

namespace ValetaxTest.Services.Contracts
{
    public interface IExceptionLogger
    {
        Task LogAsync(ExceptionLog log);
    }
}
