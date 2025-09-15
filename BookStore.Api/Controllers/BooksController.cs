using BookStore.Application.Features.Books.Commands.CreateBook;
using BookStore.Application.Features.Books.Commands.DeleteBook;
using BookStore.Application.Features.Books.Commands.UpdateBook;
using BookStore.Application.Features.Books.Dtos;
using BookStore.Application.Features.Books.Queries.GetAllBooks;
using BookStore.Application.Features.Books.Queries.GetBookById;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : Controller
{
    private readonly IMediator _mediator;

    public BooksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<Results<Ok<List<BookDto>>, NotFound>> GetAll(CancellationToken cancellationToken)
    {
        var query = new GetAllBooksQuery();
        var result = await _mediator.Send(query, cancellationToken);
        if (result == null || !result.Any())
        {
            return TypedResults.NotFound(); //deveria devolver lista de books vazia, aqui só para exemplificar TypedResults.NotFound()
        }
        return TypedResults.Ok(result);
    }

    [HttpPost]
    public async Task<Results<CreatedAtRoute<BookDto>, ValidationProblem>> Create(
        [FromBody] CreateBookCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var newBookId = await _mediator.Send(command, cancellationToken);
            var newBookDto = await _mediator.Send(new GetBookByIdQuery(newBookId), cancellationToken);

            return TypedResults.CreatedAtRoute(newBookDto, "GetBookById", new { id = newBookId });
        }
        catch (ValidationException ex)
        {
            return TypedResults.ValidationProblem(ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
        }       

        
    }


    [HttpGet("{id}", Name = "GetBookById")]
    public async Task<Results<Ok<BookDto>, NotFound>> GetById(int id, CancellationToken cancellationToken)
    {
        var query = new GetBookByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        return result is not null ? TypedResults.Ok(result) : TypedResults.NotFound();
    }

    [HttpPut("{id:int}")]
    public async Task<Results<NoContent, NotFound, ValidationProblem>> Update(
        int id,
        [FromBody] UpdateBookCommand command,
        CancellationToken cancellationToken)
    {
        
        if (id != command.Id)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
                {
                    { "Id", new[] { "O ID da rota não corresponde ao ID do corpo do pedido." } }
                });
        }

        try
        {
            await _mediator.Send(command, cancellationToken);
            return TypedResults.NoContent();
        }
        catch (ValidationException ex)
        {
            return TypedResults.ValidationProblem(ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
        }
    }

    [HttpDelete("{id:int}", Name="Delete")]
    public async Task<Results<NoContent, NotFound, ValidationProblem>> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            var command = new DeleteBookCommand(id);
            var result = await _mediator.Send(command, cancellationToken);
            if (result)
            {
                return TypedResults.NoContent();
            }
            return TypedResults.NotFound();
        }
        catch (ValidationException ex)
        {
            return TypedResults.ValidationProblem(ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
        }
        

    }
    
}
