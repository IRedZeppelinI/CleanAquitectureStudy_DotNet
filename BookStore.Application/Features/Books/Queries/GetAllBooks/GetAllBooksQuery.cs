using BookStore.Application.Features.Books.Dtos;
using MediatR;

namespace BookStore.Application.Features.Books.Queries.GetAllBooks;

public class GetAllBooksQuery : IRequest<List<BookDto>>
{

}
