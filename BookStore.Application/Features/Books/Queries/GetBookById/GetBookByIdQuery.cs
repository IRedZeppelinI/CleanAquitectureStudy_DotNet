using BookStore.Application.Features.Books.Dtos;
using MediatR;

namespace BookStore.Application.Features.Books.Queries.GetBookById;

public class GetBookByIdQuery : IRequest<BookDto?>
{
    public int Id { get; set; }

    public GetBookByIdQuery(int id)
    {
        Id = id;
    }

}
