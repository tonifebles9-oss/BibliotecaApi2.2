using BibliotecaApi2.Modules.Books.Dtos;
using BibliotecaApi2.Modules.Books.Services;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApi2.Modules.Books.Controllers;

[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly BookService _service;

    public BooksController(BookService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{uuid}")]
    public IActionResult GetById(Guid uuid)
    {
        var book = _service.GetById(uuid);

        if (book == null)
            return NotFound();

        return Ok(book);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateBookDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("El título es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Author))
            return BadRequest("El autor es obligatorio.");

        var book = _service.Create(dto);

        return Created($"/books/{book.Uuid}", book);
    }

    [HttpPatch("{uuid}")]
    public IActionResult Update(Guid uuid, [FromBody] UpdateBookDto dto)
    {
        var book = _service.Update(uuid, dto);

        if (book == null)
            return NotFound();

        return Ok(book);
    }

    [HttpDelete("{uuid}")]
    public IActionResult Delete(Guid uuid)
    {
        var deleted = _service.Delete(uuid);

        if (!deleted)
            return NotFound();

        return Ok("Libro eliminado correctamente.");
    }
}