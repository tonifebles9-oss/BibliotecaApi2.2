using bibliotecaApi2.Exceptions;
using BibliotecaApi2.Modules.Authors.Dtos;
using BibliotecaApi2.Modules.Authors.Entities;
using BibliotecaApi2.Modules.Authors.Repositories;

namespace BibliotecaApi2.Modules.Authors.Services;

public class AuthorService
{
    private readonly AuthorRepository _repository;

    public AuthorService(AuthorRepository repository)
    {
        _repository = repository;
    }

    // GET ALL
    public async Task<List<Author>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    // GET BY ID
    public async Task<Author> GetByIdAsync(int id)
    {
        var author = await _repository.GetByIdAsync(id);

        if (author == null)
        {
            throw new NotFoundException(
                $"El autor con ID {id} no existe.");
        }

        return author;
    }

    // CREATE
    public async Task<Author> CreateAsync(CreateAuthorDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new BadRequestException(
                "El nombre del autor es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(dto.Country))
        {
            throw new BadRequestException(
                "El país del autor es obligatorio.");
        }

        var existingAuthor =
            await _repository.GetByNameAsync(dto.Name.Trim());

        if (existingAuthor != null)
        {
            throw new ConflictException(
                $"El autor '{dto.Name}' ya existe.");
        }

        var author = new Author
        {
            Name = dto.Name.Trim(),
            Country = dto.Country.Trim()
        };

        return await _repository.CreateAsync(author);
    }

    // UPDATE
    public async Task<Author> UpdateAsync(
        int id,
        UpdateAuthorDto dto)
    {
        var author = await _repository.GetByIdAsync(id);

        if (author == null)
        {
            throw new NotFoundException(
                $"El autor con ID {id} no existe.");
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new BadRequestException(
                "El nombre del autor es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(dto.Country))
        {
            throw new BadRequestException(
                "El país del autor es obligatorio.");
        }

        var authorWithSameName =
            await _repository.GetByNameAsync(dto.Name.Trim());

        if (authorWithSameName != null &&
            authorWithSameName.Id != id)
        {
            throw new ConflictException(
                $"Ya existe otro autor con el nombre '{dto.Name}'.");
        }

        author.Name = dto.Name.Trim();
        author.Country = dto.Country.Trim();

        await _repository.SaveChangesAsync();

        return author;
    }

    // DELETE
    public async Task DeleteAsync(int id)
    {
        var author = await _repository.GetByIdAsync(id);

        if (author == null)
        {
            throw new NotFoundException(
                $"El autor con ID {id} no existe.");
        }

        await _repository.DeleteAsync(author);
    }
}