using BookStore.Application.Interfaces;
using FluentValidation;

namespace BookStore.Application.Features.Books.Commands.CreateBook;

public class CreateBookCommandValidator : AbstractValidator<CreateBookCommand>
{
    private readonly IBookRepository _bookRepository;

    public CreateBookCommandValidator(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;

        RuleFor(c => c.Title)
            .NotEmpty().WithMessage("O título é obrigatório.")
            .MaximumLength(250).WithMessage("O título não pode exceder 250 caracteres.");

        RuleFor(c => c.Isbn)
            .NotEmpty().WithMessage("O ISBN é obrigatório.")
            .Length(13).WithMessage("O ISBN deve ter exatamente 13 caracteres.")
            .MustAsync(BeUniqueIsbn).WithMessage("Já existe um livro com este ISBN.");

        RuleFor(c => c.PublisherId)
            .GreaterThan(0).WithMessage("O ID da editora é inválido.");

        RuleFor(c => c.AuthorIds)
            .NotEmpty().WithMessage("Tem de selecionar pelo menos um autor.");

        RuleFor(x => x) 
            .MustAsync(BeUniqueBook)
            .WithMessage("Já existe um livro com este título e autor.");
    }

    private async Task<bool> BeUniqueIsbn(string isbn, CancellationToken cancellationToken)
    {
        return await _bookRepository.IsIsbnUniqueAsync(isbn, cancellationToken);
    }

    private async Task<bool> BeUniqueBook(CreateBookCommand command, CancellationToken cancellationToken)
    {
        var exists = await _bookRepository.ExistsAsync(command.Title, command.AuthorIds, cancellationToken);
        return !exists; 
    }
}


