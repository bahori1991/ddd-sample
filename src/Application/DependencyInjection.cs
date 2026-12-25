using Api.Application.Users;
using Api.Domain.Users;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<UserService>();
        services.AddScoped<UserRegisterService>();
        services.AddScoped<UserGetService>();
        services.AddScoped<UserUpdateService>();
        services.AddScoped<UserDeleteService>();

        return services;
    }
}
