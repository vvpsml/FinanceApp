using FinanceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinanceApp.Infrastructure.Data.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        // Nome da tabela
        builder.ToTable("Transactions");

        // Chave primária
        builder.HasKey(t => t.Id);

        // Configuração das propriedades
        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(t => t.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
        
        builder.Property(t => t.Date)
            .IsRequired();
        
        builder.Property(t => t.Type)
            .IsRequired();

        builder.Property(t => t.UserId)
            .IsRequired();
        
        builder.Property(t => t.CategoryId)
            .IsRequired();

    }
}