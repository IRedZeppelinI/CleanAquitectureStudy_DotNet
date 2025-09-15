namespace BookStore.Domain.Entities;

public class Publisher
{
    public int Id { get; set; }
    public string Name { get; set; }

    
    public ICollection<Book> Books { get; set; } = new List<Book>();

    public Publisher(string name)
    {
        Name = name;
    }

    private Publisher() // Construtor para o EF Core
    {
        Name = string.Empty;
    }
}