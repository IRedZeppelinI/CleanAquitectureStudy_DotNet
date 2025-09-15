using AutoMapper;
using BookStore.Application.Features.Books.Dtos;
using BookStore.Application.Interfaces;
using MediatR;

namespace BookStore.Application.Features.Books.Queries.GetAllBooks;

public class GetAllBooksQueryHandler : IRequestHandler<GetAllBooksQuery, List<BookDto>>
{
    private readonly IBookRepository _bookRepository;
    private readonly IMapper _mapper;

    public GetAllBooksQueryHandler(IBookRepository bookRepository, IMapper mapper)
    {
        _bookRepository = bookRepository;
        _mapper = mapper;
    }

    public async Task<List<BookDto>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
    {
        var books = await _bookRepository.GetAllAsync(cancellationToken).ConfigureAwait(false);

        return _mapper.Map<List<BookDto>>(books);
     
    }
}
