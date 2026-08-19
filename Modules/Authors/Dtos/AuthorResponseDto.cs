namespace BibliotecaApi2.Modules.Authors.Dtos;

public class AuthorResponseDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public List<BookAuthorDto> Books { get; set; } = new();
}

public class BookAuthorDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public int Year { get; set; }
}