using BibliotecaApi2.Modules.Books.Entities;

namespace BibliotecaApi2.Modules.Books.Repositories;

public interface IBookRepository
{
    Task<List<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);
    Task<Book> AddAsync(Book book);
}