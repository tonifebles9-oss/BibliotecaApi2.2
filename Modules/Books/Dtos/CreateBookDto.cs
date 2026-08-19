namespace BibliotecaApi2.Modules.Books.Dtos;

public class CreateBookDto
{
    public string Title { get; set; } = string.Empty;

    public int Year { get; set; }

    public int? AuthorId { get; set; }

    public string? AuthorName { get; set; }
}