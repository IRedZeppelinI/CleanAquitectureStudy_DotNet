using BookStore.Domain.Entities;

namespace BookStore.Infrastructure.Persistence;

public static class AppDbContextSeed
{
    public static async Task SeedSampleDataAsync(AppDbContext context)
    {
        // O seeder só é executado se a base de dados estiver completamente vazia.
        if (!context.Books.Any() && !context.Authors.Any())
        {
            // Criar Editoras (Publishers)
            var publisherOReilly = new Publisher("O'Reilly Media");
            var publisherManning = new Publisher("Manning Publications");

            // Criar Autores (Authors)
            var authorRobertMartin = new Author { Name = "Robert C. Martin" };
            var authorMartinFowler = new Author { Name = "Martin Fowler" };
            var authorEricEvans = new Author { Name = "Eric Evans" };

            // Criar Livros (Books) e associá-los
            var bookCleanCode = new Book("9780132350884")
            {
                Title = "Clean Code: A Handbook of Agile Software Craftsmanship",
                Publisher = publisherOReilly
            };

            var bookDomainDrivenDesign = new Book("9780321125217")
            {
                Title = "Domain-Driven Design: Tackling Complexity in the Heart of Software",
                Publisher = publisherManning
            };

            var bookRefactoring = new Book("9780134757599")
            {
                Title = "Refactoring: Improving the Design of Existing Code",
                Publisher = publisherManning
            };

            // Adicionar as entidades ao DbContext
            await context.Publishers.AddRangeAsync(publisherOReilly, publisherManning);
            await context.Authors.AddRangeAsync(authorRobertMartin, authorMartinFowler, authorEricEvans);
            await context.Books.AddRangeAsync(bookCleanCode, bookDomainDrivenDesign, bookRefactoring);

            // Criar as relações Muitos-para-Muitos na tabela de junção
            await context.BookAuthors.AddRangeAsync(
                new BookAuthor { Book = bookCleanCode, Author = authorRobertMartin, Role = "Author" },
                new BookAuthor { Book = bookDomainDrivenDesign, Author = authorEricEvans, Role = "Author" },
                new BookAuthor { Book = bookRefactoring, Author = authorMartinFowler, Role = "Author" }
            );

            // Gravar todas as alterações na base de dados numa única transação
            await context.SaveChangesAsync();
        }
    }
}