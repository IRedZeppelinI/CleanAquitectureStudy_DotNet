namespace BookStore.Application.Interfaces;

public interface IUnitOfWork
{
    //IBookRepository Books { get; }
    //IBookAuthorRepository BookAuthors { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
