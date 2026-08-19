using BibliotecaApi2.Modules.Books.Dtos;
using BibliotecaApi2.Modules.Books.Services;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi2.Modules.Books.Controllers;

[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly BookService _bookService;

    public BooksController(BookService bookService)
    {
        _bookService = bookService;
    }

    // =====================================================
    // GET: /books
    // =====================================================
    [HttpGet]
    public IActionResult GetAll()
    {
        var books = _bookService.GetAll();

        var response = books.Select(b => new BookResponseDto
        {
            Id = b.Id,
            Title = b.Title,
            Year = b.Year,
            AuthorId = b.AuthorId,
            AuthorName = b.Author.Name
        }).ToList();

        return Ok(response);
    }

    // =====================================================
    // GET: /books/{id}
    // =====================================================
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var book = _bookService.GetById(id);

        var response = new BookResponseDto
        {
            Id = book.Id,
            Title = book.Title,
            Year = book.Year,
            AuthorId = book.AuthorId,
            AuthorName = book.Author.Name
        };

        return Ok(response);
    }

    // =====================================================
    // POST: /books
    // =====================================================
    [HttpPost]
    public IActionResult Create(CreateBookDto dto)
    {
        var book = _bookService.Create(dto);

        var response = new BookResponseDto
        {
            Id = book.Id,
            Title = book.Title,
            Year = book.Year,
            AuthorId = book.AuthorId,
            AuthorName = book.Author.Name
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = book.Id },
            response
        );
    }

    // =====================================================
    // PUT: /books/{id}
    // =====================================================
    [HttpPut("{id}")]
    public IActionResult Update(
        int id,
        UpdateBookDto dto)
    {
        var book = _bookService.Update(id, dto);

        var response = new BookResponseDto
        {
            Id = book.Id,
            Title = book.Title,
            Year = book.Year,
            AuthorId = book.AuthorId,
            AuthorName = book.Author.Name
        };

        return Ok(response);
    }

    // =====================================================
    // DELETE: /books/{id}
    // =====================================================
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _bookService.Delete(id);

        return Ok(new
        {
            message = "Libro eliminado correctamente"
        });
    }
}