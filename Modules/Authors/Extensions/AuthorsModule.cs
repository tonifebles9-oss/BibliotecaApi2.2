using BibliotecaApi2.Modules.Authors.Repositories;
using BibliotecaApi2.Modules.Authors.Services;

namespace BibliotecaApi2.Modules.Authors.Extensions;

public static class AuthorsModule
{
    public static IServiceCollection AddAuthorsModule(this IServiceCollection services)
    {
        services.AddScoped<AuthorRepository>();
        services.AddScoped<AuthorService>();

        return services;
    }
}