namespace FinanceApp.Domain.Interfaces;

using FinanceApp.Domain.Entities;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(Guid id);
    Task<IEnumerable<Category>> GetByUserIdAsync(Guid userId);
    Task AddAsync(Category category);
    void Update(Category category);
    void Delete(Category category);
}