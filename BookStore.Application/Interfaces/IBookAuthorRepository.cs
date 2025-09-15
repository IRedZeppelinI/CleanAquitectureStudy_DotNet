using BookStore.Domain.Entities;

namespace BookStore.Application.Interfaces;

public interface IBookAuthorRepository
{
    void RemoveRange(IEnumerable<BookAuthor> bookAuthors);
    Task DeleteByBookIdAsync(int bookId, CancellationToken cancellationToken);
    void Remove(BookAuthor bookAuthor);
}
