using BibliotecaApi2.Modules.Authors.Repositories;

namespace BibliotecaApi2.Modules.Authors.Services;

public class AuthorService
{
    private readonly AuthorRepository _repository;

    public AuthorService(AuthorRepository repository)
    {
        _repository = repository;
    }
}