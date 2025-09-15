namespace BookStore.Domain.Entities;

public class BookAuthor
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!; 

    
    public string Role { get; set; } = "Author"; // e.g., "Author", "Illustrator"
}
