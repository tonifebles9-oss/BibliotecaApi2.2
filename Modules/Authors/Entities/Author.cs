using BibliotecaApi2.Modules.Books.Entities;

namespace BibliotecaApi2.Modules.Authors.Entities;

public class Author
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    // Relación Uno a Muchos
    public ICollection<Book> Books { get; set; } = new List<Book>();
}