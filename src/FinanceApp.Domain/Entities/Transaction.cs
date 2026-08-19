namespace FinanceApp.Domain.Entities;

using FinanceApp.Domain.Enums;
using FinanceApp.Domain.Entities;

public class Transaction : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid CategoryId { get; private set; }
    public string Title { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime Date { get; private set;}
    public TransactionType Type { get; private set; }

    public Transaction (Guid userId, Guid categoryId, string title, decimal amount, DateTime date, TransactionType type)
    {
        UserId = userId;
        CategoryId = categoryId;
        Title = title;
        Amount = amount;
        Date = date;
        Type = type;
    }
}