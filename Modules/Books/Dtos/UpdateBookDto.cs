namespace BibliotecaApi2.Modules.Books.Dtos;

public class UpdateBookDto
{
    public string? Title { get; set; }

    public string? Author { get; set; }

    public int? Year { get; set; }
}