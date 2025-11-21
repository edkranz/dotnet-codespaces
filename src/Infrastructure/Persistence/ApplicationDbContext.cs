using Microsoft.EntityFrameworkCore;
using dotnet_codespaces.Application.Common.Interfaces;
using dotnet_codespaces.Domain.Common.Interfaces;
using dotnet_codespaces.Domain.Heroes;
using dotnet_codespaces.Domain.Teams;
using dotnet_codespaces.Infrastructure.Persistence.Configuration;
using System.Reflection;

namespace dotnet_codespaces.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<Hero> Heroes => AggregateRootSet<Hero>();

    public DbSet<Team> Teams => AggregateRootSet<Team>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder.RegisterAllInVogenEfCoreConverters();
    }

    private DbSet<T> AggregateRootSet<T>() where T : class, IAggregateRoot => Set<T>();
}