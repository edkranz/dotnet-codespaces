using dotnet_codespaces.Application.Common.Interfaces;
using dotnet_codespaces.WebApi.HealthChecks;
using dotnet_codespaces.WebApi.Services;

namespace dotnet_codespaces.WebApi;
// TODO: Can we remove this?
// #pragma warning disable IDE0055

public static class DependencyInjection
{
    public static void AddWebApi(this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.AddOpenApi();

        services.AddHealthChecks(config);
    }
}
// #pragma warning restore IDE0055