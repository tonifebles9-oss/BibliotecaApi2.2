using BibliotecaApi2.Data;
using bibliotecaApi2.Exceptions;
using BibliotecaApi2.Modules.Authors.Entities;
using BibliotecaApi2.Modules.Books.Dtos;
using BibliotecaApi2.Modules.Books.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi2.Modules.Books.Services;

public class BookService
{
    private readonly AppDbContext _context;

    public BookService(AppDbContext context)
    {
        _context = context;
    }

    // =====================================================
    // GET ALL
    // =====================================================
    public List<Book> GetAll()
    {
        return _context.Books
            .Include(b => b.Author)
            .ToList();
    }

    // =====================================================
    // GET BY ID
    // =====================================================
    public Book GetById(int id)
    {
        var book = _context.Books
            .Include(b => b.Author)
            .FirstOrDefault(b => b.Id == id);

        if (book == null)
        {
            throw new NotFoundException(
                $"El libro con ID {id} no existe.");
        }

        return book;
    }

    // =====================================================
    // CREATE
    // =====================================================
    public Book Create(CreateBookDto dto)
    {
        // Validar título
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            throw new BadRequestException(
                "El título del libro es obligatorio.");
        }

        // Validar año
        if (dto.Year <= 0)
        {
            throw new BadRequestException(
                "El año del libro debe ser mayor que 0.");
        }

        Author? author = null;

        // -------------------------------------------------
        // BUSCAR AUTOR POR ID
        // -------------------------------------------------
        if (dto.AuthorId.HasValue)
        {
            author = _context.Authors
                .FirstOrDefault(a =>
                    a.Id == dto.AuthorId.Value);

            if (author == null)
            {
                throw new NotFoundException(
                    $"El autor con ID {dto.AuthorId.Value} no existe.");
            }
        }

        // -------------------------------------------------
        // BUSCAR AUTOR POR NOMBRE
        // -------------------------------------------------
        if (!string.IsNullOrWhiteSpace(dto.AuthorName))
        {
            var authorByName = _context.Authors
                .FirstOrDefault(a =>
                    a.Name.ToLower() ==
                    dto.AuthorName.ToLower());

            if (authorByName == null)
            {
                throw new NotFoundException(
                    $"El autor '{dto.AuthorName}' no existe.");
            }

            // Si se enviaron ID y nombre,
            // ambos deben pertenecer al mismo autor.
            if (author != null &&
                author.Id != authorByName.Id)
            {
                throw new BadRequestException(
                    "El authorId y el authorName no corresponden al mismo autor.");
            }

            author = authorByName;
        }

        // -------------------------------------------------
        // VERIFICAR QUE EXISTA AUTOR
        // -------------------------------------------------
        if (author == null)
        {
            throw new BadRequestException(
                "Debes proporcionar authorId o authorName.");
        }

        // -------------------------------------------------
        // CREAR LIBRO
        // -------------------------------------------------
        var book = new Book
        {
            Title = dto.Title,
            Year = dto.Year,
            AuthorId = author.Id
        };

        _context.Books.Add(book);

        _context.SaveChanges();

        // -------------------------------------------------
        // DEVOLVER LIBRO CON AUTOR
        // -------------------------------------------------
        return _context.Books
            .Include(b => b.Author)
            .First(b => b.Id == book.Id);
    }

    // =====================================================
    // UPDATE
    // =====================================================
    public Book Update(int id, UpdateBookDto dto)
    {
        var book = _context.Books
            .FirstOrDefault(b => b.Id == id);

        if (book == null)
        {
            throw new NotFoundException(
                $"El libro con ID {id} no existe.");
        }

        // -------------------------------------------------
        // ACTUALIZAR TÍTULO
        // -------------------------------------------------
        if (!string.IsNullOrWhiteSpace(dto.Title))
        {
            book.Title = dto.Title;
        }

        // -------------------------------------------------
        // ACTUALIZAR AÑO
        // -------------------------------------------------
        if (dto.Year.HasValue)
        {
            if (dto.Year.Value <= 0)
            {
                throw new BadRequestException(
                    "El año del libro debe ser mayor que 0.");
            }

            book.Year = dto.Year.Value;
        }

        Author? author = null;

        // -------------------------------------------------
        // BUSCAR AUTOR POR ID
        // -------------------------------------------------
        if (dto.AuthorId.HasValue)
        {
            author = _context.Authors
                .FirstOrDefault(a =>
                    a.Id == dto.AuthorId.Value);

            if (author == null)
            {
                throw new NotFoundException(
                    $"El autor con ID {dto.AuthorId.Value} no existe.");
            }
        }

        // -------------------------------------------------
        // BUSCAR AUTOR POR NOMBRE
        // -------------------------------------------------
        if (!string.IsNullOrWhiteSpace(dto.AuthorName))
        {
            var authorByName = _context.Authors
                .FirstOrDefault(a =>
                    a.Name.ToLower() ==
                    dto.AuthorName.ToLower());

            if (authorByName == null)
            {
                throw new NotFoundException(
                    $"El autor '{dto.AuthorName}' no existe.");
            }

            // Comprobar que ID y nombre sean del mismo autor.
            if (author != null &&
                author.Id != authorByName.Id)
            {
                throw new BadRequestException(
                    "El authorId y el authorName no corresponden al mismo autor.");
            }

            author = authorByName;
        }

        // -------------------------------------------------
        // ACTUALIZAR AUTOR
        // -------------------------------------------------
        if (author != null)
        {
            book.AuthorId = author.Id;
        }

        _context.SaveChanges();

        // -------------------------------------------------
        // DEVOLVER LIBRO ACTUALIZADO CON AUTOR
        // -------------------------------------------------
        return _context.Books
            .Include(b => b.Author)
            .First(b => b.Id == book.Id);
    }

    // =====================================================
    // DELETE
    // =====================================================
    public bool Delete(int id)
    {
        var book = _context.Books
            .FirstOrDefault(b => b.Id == id);

        if (book == null)
        {
            throw new NotFoundException(
                $"El libro con ID {id} no existe.");
        }

        _context.Books.Remove(book);

        _context.SaveChanges();

        return true;
    }
}