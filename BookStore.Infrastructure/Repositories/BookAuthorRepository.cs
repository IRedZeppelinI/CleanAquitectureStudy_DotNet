using BookStore.Application.Interfaces;
using BookStore.Domain.Entities;
using BookStore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Repositories;

public class BookAuthorRepository : IBookAuthorRepository
{
    private readonly AppDbContext _context;

    public BookAuthorRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task DeleteByBookIdAsync(int bookId, CancellationToken cancellationToken)
    {
        await _context.BookAuthors
            .Where(ba => ba.BookId == bookId)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public void Remove(BookAuthor bookAuthor)
    {
        _context.BookAuthors.Remove(bookAuthor);
    }

    public void RemoveRange(IEnumerable<BookAuthor> bookAuthors)
    {
        _context.BookAuthors.RemoveRange(bookAuthors);
    }
}
