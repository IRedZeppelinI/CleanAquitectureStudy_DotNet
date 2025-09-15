using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Infrastructure.Persistence.Configurations;

public class BookAuthorConfiguration : IEntityTypeConfiguration<BookAuthor>
{
    public void Configure(EntityTypeBuilder<BookAuthor> builder)
    {
        builder.ToTable("BookAuthors");

        builder.HasKey(ba => ba.Id);

        // 2. A combinação de BookId e AuthorId ainda tem de ser única!
        //    Criamos um índice único para garantir isto.
        builder.HasIndex(ba => new { ba.BookId, ba.AuthorId }).IsUnique();        

        // --- Relação com Book ---
        builder.HasOne(ba => ba.Book) // BookAuthor tem UM Livro
            .WithMany(b => b.BookAuthors) // Um Livro tem MUITOS BookAuthors
            .HasForeignKey(ba => ba.BookId); // A chave estrangeira

        // --- Relação com Author ---
        builder.HasOne(ba => ba.Author) // BookAuthor tem UM Autor
            .WithMany(a => a.BookAuthors) // Um Autor tem MUITOS BookAuthors
            .HasForeignKey(ba => ba.AuthorId); // A chave estrangeira
    }
}


