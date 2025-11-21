using dotnet_codespaces.Domain.Heroes;
using dotnet_codespaces.Domain.Teams;

namespace dotnet_codespaces.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Hero> Heroes { get; }
    DbSet<Team> Teams { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}