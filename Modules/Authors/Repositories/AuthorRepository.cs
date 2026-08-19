using BibliotecaApi2.Data;
using BibliotecaApi2.Modules.Authors.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi2.Modules.Authors.Repositories;

public class AuthorRepository
{
    private readonly AppDbContext _context;

    public AuthorRepository(AppDbContext context)
    {
        _context = context;
    }

    // Obtener todos los autores
    public async Task<List<Author>> GetAllAsync()
    {
        return await _context.Authors
            .Include(a => a.Books)
            .ToListAsync();
    }

    // Obtener autor por ID
    public async Task<Author?> GetByIdAsync(int id)
    {
        return await _context.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    // Buscar autor por nombre
    public async Task<Author?> GetByNameAsync(string name)
    {
        return await _context.Authors
            .FirstOrDefaultAsync(a =>
                a.Name.ToLower() == name.ToLower());
    }

    // Crear autor
    public async Task<Author> CreateAsync(Author author)
    {
        _context.Authors.Add(author);

        await _context.SaveChangesAsync();

        return author;
    }

    // Guardar cambios
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    // Eliminar autor
    public async Task DeleteAsync(Author author)
    {
        _context.Authors.Remove(author);

        await _context.SaveChangesAsync();
    }
}