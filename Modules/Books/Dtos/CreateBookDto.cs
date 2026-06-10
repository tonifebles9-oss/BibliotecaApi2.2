namespace BibliotecaApi2.Modules.Books.Dtos;

public class CreateBookDto
{
    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public int Year { get; set; }
}