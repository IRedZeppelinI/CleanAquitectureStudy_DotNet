namespace BookStore.Domain.Entities;

public class Book
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string ISBN { get; set; }

    // Relação N-N com Author (via BookAuthor)
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();


    public int PublisherId { get; set; }
    
    public Publisher? Publisher { get; set; }

    public Book(string isbn)
    {
        ISBN = isbn;
    }


    private Book()
    {
        ISBN = string.Empty;
    }

}
