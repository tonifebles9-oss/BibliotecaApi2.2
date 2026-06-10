namespace BibliotecaApi2.Modules.Books.Entities;

public class Book
{
    public Guid Uuid { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public int Year { get; set; }
}