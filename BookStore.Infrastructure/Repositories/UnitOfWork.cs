using BookStore.Application.Interfaces;
using BookStore.Infrastructure.Persistence;

namespace BookStore.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    //private IBookRepository _books;
    //private IBookAuthorRepository _bookAuthors;
    //public IBookRepository Books { get; }
    //public IBookAuthorRepository BookAuthors { get; }

    public UnitOfWork(
        AppDbContext context,
        IBookRepository bookRepository,
        IBookAuthorRepository bookAuthorRepository)
    {
        _context = context;
        //Books = bookRepository;
        //BookAuthors = bookAuthorRepository;
    }

    


    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
