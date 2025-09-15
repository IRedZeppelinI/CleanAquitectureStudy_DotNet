using BookStore.Domain.Entities;

namespace BookStore.Application.Interfaces;

public interface IBookRepository
{
    Task<List<Book>> GetAllAsync(CancellationToken cancellation);
    Task<Book?> GetByIdAsync(int id, CancellationToken cancellation);
    Task<Book?> GetByIdWithAuthorsAsync(int id, CancellationToken cancellationToken);
    Task AddAsync(Book book, CancellationToken cancellation);
    Task<List<Book>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken);
    Task<bool> IsIsbnUniqueAsync(string isbn, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(string title, IEnumerable<int> authorIds, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);
    Task<bool> IsIsbnUniqueAsync(string isbn, int bookIdToIgnore, CancellationToken cancellationToken);
    void DeleteBook(Book book);
    void Update(Book book);


    //Task<List<Book>> GetAllAsync(CancellationToken cancellationToken);
    //Task<Book?> FindByIdAsync(int id, CancellationToken cancellationToken);
    //Task<Book?> GetByIdWithAuthorsAsync(int id, CancellationToken cancellationToken);
    //Task AddAsync(Book book, CancellationToken cancellationToken);
    //Task<bool> IsIsbnUniqueAsync(string isbn, CancellationToken cancellationToken); // Para o Create
    //Task<bool> IsIsbnUniqueAsync(string isbn, int bookIdToIgnore, CancellationToken cancellationToken); // Para o Update
    //Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);
    //void Update(Book book);

}
