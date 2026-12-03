namespace PersonalFinanceTracker.Application.Interfaces
{
    public interface IFinancialSummaryRepository
    {
        Task<(decimal TotalIncome, decimal TotalExpenses)> GetSummaryAsync(int userId);

        Task<(decimal TotalIncome, decimal TotalExpenses, int TransactionCount)>
            GetMonthlySummaryAsync(int userId, int year, int month);
    }
}