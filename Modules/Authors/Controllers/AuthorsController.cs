using BibliotecaApi2.Modules.Authors.Dtos;
using BibliotecaApi2.Modules.Authors.Services;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi2.Modules.Authors.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthorsController : ControllerBase
{
    private readonly AuthorService _authorService;

    public AuthorsController(AuthorService authorService)
    {
        _authorService = authorService;
    }

    // =====================================================
    // GET /api/authors
    // =====================================================
    [HttpGet]
    public async Task<IActionResult> GetAuthors()
    {
        var authors = await _authorService.GetAllAsync();

        var response = authors.Select(a => new AuthorResponseDto
        {
            Id = a.Id,
            Name = a.Name,
            Country = a.Country,

            Books = a.Books
                .Select(b => new BookAuthorDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Year = b.Year
                })
                .ToList()
        }).ToList();

        return Ok(response);
    }

    // =====================================================
    // GET /api/authors/{id}
    // =====================================================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAuthor(int id)
    {
        var author = await _authorService.GetByIdAsync(id);

        var response = new AuthorResponseDto
        {
            Id = author.Id,
            Name = author.Name,
            Country = author.Country,

            Books = author.Books
                .Select(b => new BookAuthorDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Year = b.Year
                })
                .ToList()
        };

        return Ok(response);
    }

    // =====================================================
    // POST /api/authors
    // =====================================================
    [HttpPost]
    public async Task<IActionResult> CreateAuthor(
        CreateAuthorDto dto)
    {
        var author = await _authorService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetAuthor),
            new { id = author.Id },
            new
            {
                id = author.Id,
                name = author.Name,
                country = author.Country
            }
        );
    }

    // =====================================================
    // PUT /api/authors/{id}
    // =====================================================
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAuthor(
        int id,
        UpdateAuthorDto dto)
    {
        var author = await _authorService.UpdateAsync(
            id,
            dto);

        return Ok(new
        {
            id = author.Id,
            name = author.Name,
            country = author.Country
        });
    }

    // =====================================================
    // DELETE /api/authors/{id}
    // =====================================================
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAuthor(int id)
    {
        await _authorService.DeleteAsync(id);

        return Ok(new
        {
            message = "Autor eliminado correctamente."
        });
    }
}