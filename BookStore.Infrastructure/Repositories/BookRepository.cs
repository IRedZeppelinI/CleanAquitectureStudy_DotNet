using BookStore.Application.Interfaces;
using BookStore.Domain.Entities;
using BookStore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _context;

    public BookRepository(AppDbContext context)
    {
        _context = context;
    }


    public async Task AddAsync(Book book, CancellationToken cancellationToken)
    {
        await _context.Books.AddAsync(book, cancellationToken);
    }

    public async Task<List<Book>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Books.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Books.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<List<Book>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken)
    {
        return await _context.Books
            .Where(b => ids.Contains(b.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(string title, IEnumerable<int> authorIds, CancellationToken cancellationToken)
    {
        return await _context.Books
            .Where(b => b.Title != null && b.Title.ToLower() == title.ToLower())
            .AnyAsync(b => b.BookAuthors.Any(ba => authorIds.Contains(ba.AuthorId)), cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Books.AnyAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<bool> IsIsbnUniqueAsync(string isbn, CancellationToken cancellationToken)
    {
        return !await _context.Books.AnyAsync(b => b.ISBN == isbn, cancellationToken);
    }

    public async Task<bool> IsIsbnUniqueAsync(string isbn, int bookIdToIgnore, CancellationToken cancellationToken)
    {
        // Verifica se existe algum livro com este ISBN,
        // ignorando o livro com o ID que passámos (o próprio livro que estamos a editar).
        return !await _context.Books.AnyAsync(b => b.ISBN == isbn && b.Id != bookIdToIgnore, cancellationToken);
    }

    public async Task<Book?> GetByIdWithAuthorsAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Books
            .Include(b => b.BookAuthors)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public void Update(Book book)
    {
        _context.Books.Update(book);
    }

    public void DeleteBook(Book book)
    {
        _context.Books.Remove(book);
    }




    //public async Task AddAsync(Book book, CancellationToken cancellationToken)
    //{
    //    await _context.Books.AddAsync(book, cancellationToken);
    //}

    //public async Task<List<Book>> GetAllAsync(CancellationToken cancellationToken)
    //{
    //    return await _context.Books.AsNoTracking().ToListAsync(cancellationToken);
    //}

    //public async Task<Book?> FindByIdAsync(int id, CancellationToken cancellationToken)
    //{
    //    return await _context.Books.FindAsync(new object[] { id }, cancellationToken);
    //}

    //public async Task<Book?> GetByIdWithAuthorsAsync(int id, CancellationToken cancellationToken)
    //{
    //    return await _context.Books
    //        .Include(b => b.BookAuthors)
    //        .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    //}

    //public async Task<bool> IsIsbnUniqueAsync(string isbn, CancellationToken cancellationToken)
    //{
    //    return !await _context.Books.AnyAsync(b => b.ISBN == isbn, cancellationToken);
    //}

    //public async Task<bool> IsIsbnUniqueAsync(string isbn, int bookIdToIgnore, CancellationToken cancellationToken)
    //{
    //    return !await _context.Books.AnyAsync(b => b.ISBN == isbn && b.Id != bookIdToIgnore, cancellationToken);
    //}

    //public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
    //{
    //    return await _context.Books.AnyAsync(b => b.Id == id, cancellationToken);
    //}

    //public void Update(Book book)
    //{
    //    // Este método diz explicitamente ao Change Tracker que a entidade foi modificada.
    //    // Isto resolve a confusão que estava a causar o erro.
    //    _context.Books.Update(book);
    //}
}
