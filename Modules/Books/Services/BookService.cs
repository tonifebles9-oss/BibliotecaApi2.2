using BibliotecaApi2.Modules.Books.Dtos;
using BibliotecaApi2.Modules.Books.Entities;
using BibliotecaApi2.Data; // ajusta este namespace a tu AppDbContext
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi2.Modules.Books.Services;

public class BookService
{
    private readonly AppDbContext _context;

    public BookService(AppDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public List<Book> GetAll()
    {
        return _context.Books.ToList();
    }

    // GET BY ID
    public Book? GetById(int id)
    {
        return _context.Books.FirstOrDefault(b => b.Id == id);
    }

    // CREATE
    public Book Create(CreateBookDto dto)
    {
        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            Year = dto.Year
        };

        _context.Books.Add(book);
        _context.SaveChanges(); // 🔥 GUARDA EN POSTGRESQL

        return book;
    }

    // UPDATE
    public Book? Update(int id, UpdateBookDto dto)
    {
        var book = _context.Books.FirstOrDefault(b => b.Id == id);

        if (book == null)
            return null;

        if (!string.IsNullOrWhiteSpace(dto.Title))
            book.Title = dto.Title;

        if (!string.IsNullOrWhiteSpace(dto.Author))
            book.Author = dto.Author;

        if (dto.Year.HasValue)
            book.Year = dto.Year.Value;

        _context.SaveChanges();

        return book;
    }

    // DELETE
    public bool Delete(int id)
    {
        var book = _context.Books.FirstOrDefault(b => b.Id == id);

        if (book == null)
            return false;

        _context.Books.Remove(book);
        _context.SaveChanges();

        return true;
    }
}