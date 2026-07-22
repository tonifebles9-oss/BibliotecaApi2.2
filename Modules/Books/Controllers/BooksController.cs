using BibliotecaApi2.Data;
using BibliotecaApi2.Modules.Books.Dtos;
using BibliotecaApi2.Modules.Books.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi2.Modules.Books.Controllers;

[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;

    public BooksController(AppDbContext context)
    {
        _context = context;
    }


    // GET: /books
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var books = await _context.Books
            .Include(b => b.Author)
            .Select(b => new BookResponseDto
            {
                Id = b.Id,
                Title = b.Title,
                Year = b.Year,
                AuthorId = b.AuthorId,
                AuthorName = b.Author.Name
            })
            .ToListAsync();

        return Ok(books);
    }


    // GET: /books/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _context.Books
            .Include(b => b.Author)
            .Where(b => b.Id == id)
            .Select(b => new BookResponseDto
            {
                Id = b.Id,
                Title = b.Title,
                Year = b.Year,
                AuthorId = b.AuthorId,
                AuthorName = b.Author.Name
            })
            .FirstOrDefaultAsync();


        if (book == null)
        {
            return NotFound(new
            {
                message = "Libro no encontrado"
            });
        }


        return Ok(book);
    }


    // POST: /books
    [HttpPost]
    public async Task<IActionResult> Create(CreateBookDto dto)
    {
        var authorExists = await _context.Authors
            .AnyAsync(a => a.Id == dto.AuthorId);


        if (!authorExists)
        {
            return BadRequest(new
            {
                message = "El autor no existe"
            });
        }


        var book = new Book
        {
            Title = dto.Title,
            Year = dto.Year,
            AuthorId = dto.AuthorId
        };


        _context.Books.Add(book);
        await _context.SaveChangesAsync();


        var response = await _context.Books
            .Include(b => b.Author)
            .Where(b => b.Id == book.Id)
            .Select(b => new BookResponseDto
            {
                Id = b.Id,
                Title = b.Title,
                Year = b.Year,
                AuthorId = b.AuthorId,
                AuthorName = b.Author.Name
            })
            .FirstAsync();


        return CreatedAtAction(
            nameof(GetById),
            new { id = book.Id },
            response
        );
    }



    // PUT: /books/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateBookDto dto)
    {
        var book = await _context.Books
            .FirstOrDefaultAsync(b => b.Id == id);


        if (book == null)
        {
            return NotFound(new
            {
                message = "Libro no encontrado"
            });
        }


        var authorExists = await _context.Authors
            .AnyAsync(a => a.Id == dto.AuthorId);


        if (!authorExists)
        {
            return BadRequest(new
            {
                message = "El autor no existe"
            });
        }


        book.Title = dto.Title;
        book.Year = dto.Year;
        book.AuthorId = dto.AuthorId;


        await _context.SaveChangesAsync();


        return Ok(new
        {
            message = "Libro actualizado correctamente"
        });
    }



    // DELETE: /books/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books
            .FirstOrDefaultAsync(b => b.Id == id);


        if (book == null)
        {
            return NotFound(new
            {
                message = "Libro no encontrado"
            });
        }


        _context.Books.Remove(book);

        await _context.SaveChangesAsync();


        return Ok(new
        {
            message = "Libro eliminado correctamente"
        });
    }
}