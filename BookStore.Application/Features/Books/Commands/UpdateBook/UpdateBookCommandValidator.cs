using BookStore.Application.Interfaces;
using FluentValidation;

namespace BookStore.Application.Features.Books.Commands.UpdateBook;

public class UpdateBookCommandValidator : AbstractValidator<UpdateBookCommand>
{
    private readonly IBookRepository _bookRepository;

    public UpdateBookCommandValidator(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;

        // Regra 1: O livro a ser atualizado tem de existir
        RuleFor(c => c.Id)
            .MustAsync(BookMustExist).WithMessage("O livro especificado não foi encontrado.");

        RuleFor(c => c.Title)
            .NotEmpty().WithMessage("O título é obrigatório.")
            .MaximumLength(250);

        RuleFor(c => c.Isbn)
            .NotEmpty()
            .Length(13);

        RuleFor(c => c.PublisherId)
            .GreaterThan(0);

        RuleFor(c => c.AuthorIds)
            .NotEmpty();

        // Regra 2: O ISBN tem de ser único, ignorando o livro atual
        RuleFor(c => c.Isbn)
            .MustAsync(async (command, isbn, context, cancellationToken) =>
                await BeUniqueIsbn(isbn, command.Id, cancellationToken))
            .WithMessage("Já existe outro livro com este ISBN.");
    }
    
    // Método para a Regra 1
    private async Task<bool> BookMustExist(int id, CancellationToken cancellationToken)
    {
        return await _bookRepository.ExistsAsync(id, cancellationToken);
    }

    // Método para a Regra 2
    private async Task<bool> BeUniqueIsbn(string isbn, int bookId, CancellationToken cancellationToken)
    {
        return await _bookRepository.IsIsbnUniqueAsync(isbn, bookId, cancellationToken);
    }
}
