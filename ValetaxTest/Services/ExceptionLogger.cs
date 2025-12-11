using ValetaxTest.Abstractions.Repositories;
using ValetaxTest.Models;
using ValetaxTest.Services.Contracts;

namespace ValetaxTest.Services
{
    public class ExceptionLogger : IExceptionLogger
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<ExceptionLog> _exceptionRepository;

        public ExceptionLogger(IUnitOfWork unitOfWork, IRepository<ExceptionLog> exceptionRepository)
        {
            _unitOfWork = unitOfWork;
            _exceptionRepository = exceptionRepository;
        }

        public async Task LogAsync(ExceptionLog log)
        {
            await _exceptionRepository.AddAsync(log);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
