using AutoMapper;
using BookStore.Application.Interfaces;
using BookStore.Domain.Entities;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.CreateBook;

public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBookRepository _bookRepository;
    private readonly IMapper _mapper;

    public CreateBookCommandHandler(IUnitOfWork unitOfWork, IBookRepository bookRepository, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _bookRepository = bookRepository;
        _mapper = mapper;
    }

    public async Task<int> Handle(CreateBookCommand request, CancellationToken cancellationToken)
    {
        //var newBook = new Book(request.Isbn)
        //{
        //    Title = request.Title,
        //    PublisherId = request.PublisherId
        //};
        var newBook = _mapper.Map<Book>(request);

        foreach (var authorId in request.AuthorIds)
        {
            var bookAuthor = new BookAuthor()
            {
                AuthorId = authorId,
                Book = newBook
            };
            newBook.BookAuthors.Add(bookAuthor);
        }

        await _bookRepository.AddAsync(newBook, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return newBook.Id;
    }
}
