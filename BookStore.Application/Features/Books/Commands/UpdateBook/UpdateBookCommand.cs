using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdateBook;

public class UpdateBookCommand : IRequest
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int PublisherId { get; set; }
    public List<int> AuthorIds { get; set; } = new();
}
