using BookStore.Application.Interfaces;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.DeleteBook;

public class DeleteBookCommandHandler : IRequestHandler<DeleteBookCommand, bool>
{
    private readonly IBookRepository _bookRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBookCommandHandler(IBookRepository bookRepository, IUnitOfWork unitOfWork)
    {
        _bookRepository = bookRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
    {
        var bookToDelete = await _bookRepository.GetByIdAsync(request.Id, cancellationToken);

        if (bookToDelete is null) return false;

        _bookRepository.DeleteBook(bookToDelete);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
