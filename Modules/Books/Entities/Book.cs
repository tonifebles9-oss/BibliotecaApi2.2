using BibliotecaApi2.Modules.Authors.Entities;

namespace BibliotecaApi2.Modules.Books.Entities;

public class Book
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public int Year { get; set; }

    // Clave foránea
    public int AuthorId { get; set; }

    // Propiedad de navegación
    public Author Author { get; set; } = null!;
}