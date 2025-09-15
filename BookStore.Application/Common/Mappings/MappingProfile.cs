using AutoMapper;
using BookStore.Application.Features.Books.Commands.CreateBook;
using BookStore.Application.Features.Books.Dtos;
using BookStore.Domain.Entities;

namespace BookStore.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile() 
    {
        // Esta linha ensina o AutoMapper a converter um objeto "Book"
        // num objeto "BookDto". Ele mapeia as propriedades com o
        // mesmo nome automaticamente (Id, Title, Isbn).
        CreateMap<Book, BookDto>();

        CreateMap<CreateBookCommand, Book>();
    }
}
