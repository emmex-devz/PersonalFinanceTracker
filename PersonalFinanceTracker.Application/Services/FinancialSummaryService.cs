using PersonalFinanceTracker.Application.Interfaces;

namespace PersonalFinanceTracker.Application.Services
{
    public class FinancialSummaryService : IFinancialSummaryService
    {
        private readonly IFinancialSummaryRepository _repository;

        public FinancialSummaryService(IFinancialSummaryRepository repository)
        {
            _repository = repository;
        }

        public async Task<(decimal TotalIncome, decimal TotalExpenses)>
            GetSummaryAsync(int userId)
        {
            return await _repository.GetSummaryAsync(userId);
        }

        public async Task<(decimal TotalIncome, decimal TotalExpenses, int TransactionCount)>
            GetMonthlySummaryAsync(int userId, int year, int month)
        {
            return await _repository.GetMonthlySummaryAsync(userId, year, month);
        }
    }
}