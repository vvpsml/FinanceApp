using FinanceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinanceApp.Infrastructure.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        // Nome da tabela
        builder.ToTable("Categories");

        // Chave primária
        builder.HasKey(c => c.Id);

        // Configuração das propriedades
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(c => c.Type)
            .IsRequired();

        builder.Property(c => c.UserId)
            .IsRequired();

    }
}