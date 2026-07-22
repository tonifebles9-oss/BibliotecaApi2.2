namespace BibliotecaApi2.Modules.Books.Dtos;

public class BookResponseDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public int Year { get; set; }

    public int AuthorId { get; set; }

    public string AuthorName { get; set; } = string.Empty;
}