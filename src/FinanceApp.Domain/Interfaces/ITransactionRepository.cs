namespace FinanceApp.Domain.Interfaces;

using FinanceApp.Domain.Entities;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(Guid id);
    Task<IEnumerable<Transaction>> GetByUserIdAsync(Guid userId);
    Task AddAsync(Transaction transaction);
    void Update(Transaction transaction);
    void Delete(Transaction transaction);
    Task<IEnumerable<Transaction>> GetByPeriodAsync(Guid userid, DateTime startDate, DateTime endDate);
}