namespace FinanceApp.Domain.Entities;

using FinanceApp.Domain.Entities;
using FinanceApp.Domain.Enums;

public class Category : BaseEntity
{
    public Guid UserId { get; private set; }
    public string Name { get; private set; }
    public TransactionType Type { get; private set; }

    public Category(Guid userId, string name, TransactionType type)
    {
        UserId = userId;
        Name = name;
        Type = type;
    }

    public void UpdateName(string newName)
    {
        Name = newName;
    }
}