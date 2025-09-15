using BookStore.Application.Interfaces;
using BookStore.Domain.Entities;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace BookStore.Application.Features.Books.Commands.UpdateBook;

public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand>
{
    private readonly IBookRepository _bookRepository;
    private readonly IBookAuthorRepository _bookAuthorRepository;
    private readonly IUnitOfWork _unitOfWork;

    // Injeta todas as dependências necessárias diretamente
    public UpdateBookCommandHandler(
        IBookRepository bookRepository,
        IBookAuthorRepository bookAuthorRepository,
        IUnitOfWork unitOfWork)
    {
        _bookRepository = bookRepository;
        _bookAuthorRepository = bookAuthorRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateBookCommand request, CancellationToken cancellationToken)
    {

        // VERIFICAÇÃO DEFENSIVA: Idealmente, o pipeline de validação do MediatR
        // deveria intercetar este erro. No entanto, para garantir 100% de robustez
        // contra violações de chave única, a verificação é repetida aqui.        
        var isIsbnUnique = await _bookRepository.IsIsbnUniqueAsync(request.Isbn, request.Id, cancellationToken);
        if (!isIsbnUnique)
        {
            // Se o ISBN já existe noutro livro, lançamos uma ValidationException manualmente.
            // O Controller vai apanhá-la e devolver um erro 400 (Bad Request).
            throw new ValidationException(new[]
            {
                new ValidationFailure(nameof(request.Isbn), "Já existe outro livro com este ISBN.")
            });
        }
        // --- FIM DA VERIFICAÇÃO DEFENSIVA ---

        // O validador já garantiu que o livro existe.
        var bookEntity = await _bookRepository.GetByIdWithAuthorsAsync(request.Id, cancellationToken);

        // Defesa extra, embora o validador deva apanhar isto.
        if (bookEntity is null) return;

        // Atualizar as propriedades simples
        bookEntity.Title = request.Title;
        bookEntity.ISBN = request.Isbn;
        bookEntity.PublisherId = request.PublisherId;

        // Gerir a coleção de autores (a sua lógica estava boa, apenas a refatorar ligeiramente)
        UpdateBookAuthors(request.AuthorIds, bookEntity);

        // Apenas a UnitOfWork é usada para guardar.
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private void UpdateBookAuthors(IEnumerable<int> requestedAuthorIds, Book bookEntity)
    {
        var authorIds = requestedAuthorIds.ToHashSet();
        var existingAuthorIds = bookEntity.BookAuthors.Select(ba => ba.AuthorId).ToHashSet();

        // Remover autores que já não estão no pedido
        var authorsToRemove = bookEntity.BookAuthors.Where(ba => !authorIds.Contains(ba.AuthorId)).ToList();
        if (authorsToRemove.Any())
        {
            _bookAuthorRepository.RemoveRange(authorsToRemove);
        }

        // Adicionar novos autores
        var authorIdsToAdd = authorIds.Where(id => !existingAuthorIds.Contains(id)).ToList();
        foreach (var authorId in authorIdsToAdd)
        {
            bookEntity.BookAuthors.Add(new BookAuthor
            {
                BookId = bookEntity.Id,
                AuthorId = authorId
            });
        }
    }
}