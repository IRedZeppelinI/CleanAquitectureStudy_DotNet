-----

# API de Livraria com Arquitetura Limpa (Clean Architecture)

Este projeto serve como uma implementação de referência para a construção de APIs robustas e escaláveis em ASP.NET Core, utilizando os princípios da Arquitetura Limpa (Clean Architecture). Ele demonstra padrões de design modernos e o uso de bibliotecas populares no ecossistema .NET para criar uma aplicação bem estruturada e fácil de manter.

## Tecnologias e Bibliotecas Principais

A solução utiliza um conjunto de ferramentas modernas e padrão de indústria para o desenvolvimento de APIs .NET:

  * **.NET 9:** A versão mais recente do framework da Microsoft.
  * **ASP.NET Core:** Para a construção da camada de API.
  * **Entity Framework Core:** O ORM (Mapeador Objeto-Relacional) para a persistência de dados.
  * **MediatR:** Uma biblioteca para implementar o padrão CQRS (Command Query Responsibility Segregation), desacoplando o envio de pedidos da sua execução.
  * **FluentValidation:** Para a criação de regras de validação de negócio de forma declarativa e robusta.
  * **AutoMapper:** Para o mapeamento de objetos, principalmente entre entidades de domínio e DTOs (Data Transfer Objects).
  * **Swashbuckle:** Para a geração automática de documentação da API através do Swagger/OpenAPI.

## Visão Geral da Arquitetura

A solução está dividida em quatro projetos, cada um com uma responsabilidade clara, seguindo os princípios da Arquitetura Limpa. A regra fundamental é a **Regra da Dependência**: as dependências fluem sempre das camadas exteriores para as interiores.

**Fluxo de Dependência:** `Api` → `Application` & `Infrastructure` → `Domain`

```
+---------------------+      +------------------------+
|   BookStore.Api     | ---> | BookStore.Infrastructure |
| (Controllers, DI)   |      | (EF Core, Repositories)  |
+---------------------+      +------------------------+
        |                              |
        |                              ▼
        ▼
+---------------------+      +------------------------+
| BookStore.Application | ---> |    BookStore.Domain      |
| (Lógica de Negócio) |      |   (Entidades Core)       |
+---------------------+      +------------------------+
```

### 1\. `BookStore.Domain`

O coração da aplicação. Não depende de nenhum outro projeto.

  * **Responsabilidade:** Conter as entidades de negócio (`Book`, `Author`, `Publisher`) e a lógica de domínio mais fundamental.
  * **Conteúdo Típico:** Classes de entidade (POCOs).

### 2\. `BookStore.Application`

Contém toda a lógica de negócio e orquestração da aplicação.

  * **Responsabilidade:** Implementar os casos de uso do sistema. Define as interfaces que a camada de `Infrastructure` deve implementar (ex: `IBookRepository`, `IUnitOfWork`), invertendo o controlo.
  * **Dependências:** Depende apenas do `Domain`.
  * **Conteúdo Típico:**
      * **Commands e Queries (CQRS):** Classes que representam as ações e consultas.
      * **Handlers:** Onde a lógica é executada (usando MediatR).
      * **Interfaces:** Contratos para a camada de infraestrutura (`IBookRepository`).
      * **Validators:** Regras de validação (usando FluentValidation).
      * **Mapping Profiles:** Regras de mapeamento (usando AutoMapper).

### 3\. `BookStore.Infrastructure`

Implementa as preocupações externas, como o acesso a dados.

  * **Responsabilidade:** Implementar as interfaces definidas na camada `Application`. Lida com a base de dados, serviços de email, etc.
  * **Dependências:** Depende da `Application`.
  * **Conteúdo Típico:**
      * `DbContext` do Entity Framework Core.
      * Implementações concretas dos Repositórios (`BookRepository`).
      * Configurações de entidades (Fluent API).
      * Migrações da base de dados.

### 4\. `BookStore.Api`

O ponto de entrada da aplicação.

  * **Responsabilidade:** Expor a funcionalidade da aplicação através de uma API REST. Lida com pedidos HTTP, autenticação e serialização. É uma camada "fina", com o mínimo de lógica.
  * **Dependências:** Depende da `Application` e da `Infrastructure` (para a configuração da Injeção de Dependência).
  * **Conteúdo Típico:**
      * Controllers.
      * `Program.cs` (configuração de serviços e do pipeline HTTP).

## Padrões Chave e Implementações

Esta secção detalha como as bibliotecas principais foram usadas para implementar padrões de design robustos.

### CQRS com MediatR

O padrão CQRS separa as operações de escrita (Commands) das operações de leitura (Queries). O MediatR ajuda a implementar isto de forma limpa.

**Exemplo de fluxo de um Comando (`Delete`):**

1.  O `BooksController` recebe o pedido e cria um comando.

    ```csharp
    // Em BooksController.cs
    [HttpDelete("{id:int}")]
    public async Task<Results<NoContent, NotFound, ValidationProblem>> Delete(int id, CancellationToken cancellationToken)
    {
        var command = new DeleteBookCommand(id);
        var result = await _mediator.Send(command, cancellationToken);
        // ...
    }
    ```

2.  O MediatR encontra o `Handler` correspondente e executa-o.

    ```csharp
    // Em DeleteBookCommandHandler.cs
    public class DeleteBookCommandHandler : IRequestHandler<DeleteBookCommand, bool>
    {
        // ... injeção de dependências ...

        public async Task<bool> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {
            var bookToDelete = await _bookRepository.GetByIdAsync(request.Id, cancellationToken);
            if (bookToDelete is null) return false;
            _bookRepository.Delete(bookToDelete);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
    ```

### Validação com FluentValidation

As regras de validação são definidas em classes separadas, mantendo os `Commands` limpos.

**Exemplo de um Validador (`Delete`):**

```csharp
// Em DeleteCommandValidator.cs
public class DeleteCommandValidator : AbstractValidator<DeleteBookCommand>
{
    public DeleteCommandValidator()
    {
        RuleFor(b => b.Id)
            .GreaterThan(0)
            .WithMessage("O ID do livro é inválido.");
    }
}
```

Um `IPipelineBehavior` do MediatR (`ValidationBehavior.cs`) foi configurado para executar automaticamente todos os validadores antes dos `handlers`.

### Mapeamento com AutoMapper

O AutoMapper remove a necessidade de código de mapeamento manual e repetitivo.

**1. Definição do Perfil de Mapeamento:**

```csharp
// Em MappingProfile.cs
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Mapear da Entidade para o DTO
        CreateMap<Book, BookDto>();

        // Mapear do Comando para a Entidade
        CreateMap<CreateBookCommand, Book>();
    }
}
```

**2. Uso no Handler (Exemplo de Query):**

```csharp
// Em GetAllBooksQueryHandler.cs
public class GetAllBooksQueryHandler : IRequestHandler<GetAllBooksQuery, List<BookDto>>
{
    private readonly IBookRepository _bookRepository;
    private readonly IMapper _mapper;

    // ... construtor ...

    public async Task<List<BookDto>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
    {
        var books = await _bookRepository.GetAllAsync(cancellationToken);
        // Uma linha para fazer todo o mapeamento
        return _mapper.Map<List<BookDto>>(books);
    }
}
```

### Repositório e Unit of Work

Este padrão abstrai a lógica de acesso a dados e centraliza o controlo transacional.

  * **Repositório (`IBookRepository`):** Define os métodos para aceder aos dados de uma entidade específica (`Book`). A sua implementação em `Infrastructure` usa o `DbContext`.
  * **Unit of Work (`IUnitOfWork`):** A sua única responsabilidade é expor o método `SaveChangesAsync()`, garantindo que todas as alterações (feitas através de um ou mais repositórios) são guardadas na base de dados de forma atómica.

## Como Executar o Projeto

1.  **Pré-requisitos:**

      * SDK do .NET 9 ou superior.
      * SQL Server (ou outro SGBD, ajustando o provider e a connection string).

2.  **Configuração:**

      * Abra o ficheiro `BookStore.Api/appsettings.json` e configure a sua `DefaultConnection`.
      * No terminal, na pasta do projeto `BookStore.Infrastructure`, execute as migrações para criar a base de dados:
        ```shell
        dotnet ef database update --startup-project ../BookStore.Api
        ```

3.  **Execução:**

      * Execute o projeto `BookStore.Api`.
      * Aceda à documentação interativa da API em `https://localhost:<porta>/swagger`.