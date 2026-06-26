using BibliotecaApi2.Modules.Books.Services;

namespace BibliotecaApi2.Modules.Books;

public static class BooksModule
{
    public static IServiceCollection AddBooksModule(this IServiceCollection services)
    {
        services.AddScoped<BookService>();

        return services;
    }
}