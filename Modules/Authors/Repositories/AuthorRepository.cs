using BibliotecaApi2.Data;

namespace BibliotecaApi2.Modules.Authors.Repositories;

public class AuthorRepository
{
    private readonly AppDbContext _context;

    public AuthorRepository(AppDbContext context)
    {
        _context = context;
    }
}