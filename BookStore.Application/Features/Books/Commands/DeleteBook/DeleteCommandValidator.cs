using FluentValidation;

namespace BookStore.Application.Features.Books.Commands.DeleteBook;

public class DeleteCommandValidator :AbstractValidator<DeleteBookCommand>
{
    public DeleteCommandValidator()
    {
        RuleFor(b => b.Id)
            .GreaterThan(0)
            .WithMessage("O ID do livro é inválido.");
    }
}
