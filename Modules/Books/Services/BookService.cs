using BibliotecaApi2.Modules.Books.Dtos;
using BibliotecaApi2.Modules.Books.Entities;

namespace BibliotecaApi2.Modules.Books.Services;

public class BookService
{
    private readonly List<Book> _books = new();

    public List<Book> GetAll()
    {
        return _books;
    }

    public Book? GetById(Guid uuid)
    {
        return _books.FirstOrDefault(b => b.Uuid == uuid);
    }

    public Book Create(CreateBookDto dto)
    {
        var book = new Book
        {
            Uuid = Guid.NewGuid(),
            Title = dto.Title,
            Author = dto.Author,
            Year = dto.Year
        };

        _books.Add(book);

        return book;
    }

    public Book? Update(Guid uuid, UpdateBookDto dto)
    {
        var book = GetById(uuid);

        if (book == null)
            return null;

        if (!string.IsNullOrWhiteSpace(dto.Title))
            book.Title = dto.Title;

        if (!string.IsNullOrWhiteSpace(dto.Author))
            book.Author = dto.Author;

        if (dto.Year.HasValue)
            book.Year = dto.Year.Value;

        return book;
    }

    public bool Delete(Guid uuid)
    {
        var book = GetById(uuid);

        if (book == null)
            return false;

        _books.Remove(book);

        return true;
    }
}