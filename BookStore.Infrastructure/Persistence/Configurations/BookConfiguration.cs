using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Persistence.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.ISBN)
            .IsRequired()
            .HasMaxLength(13);

        builder.HasIndex(b => b.ISBN)
            .IsUnique();

        builder.Property(b => b.Title)
            .HasMaxLength(250);

        // --- Configuração da Relação Um-para-Muitos com Publisher ---
        builder.HasOne(b => b.Publisher) // Um Livro tem UMA Editora
            .WithMany(p => p.Books)      // Uma Editora tem MUITOS Livros
            .HasForeignKey(b => b.PublisherId) // A chave estrangeira está em Book.PublisherId
            .OnDelete(DeleteBehavior.Restrict); // Impede que uma editora seja apagada se tiver livros associados
    }
}


