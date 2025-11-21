using dotnet_codespaces.Application.Common.Interfaces;
using dotnet_codespaces.Domain.Common.Base;
using dotnet_codespaces.Infrastructure.Persistence;
using dotnet_codespaces.WebApi;
using System.Reflection;

namespace dotnet_codespaces.Architecture.UnitTests.Common;

public abstract class TestBase
{
    protected static readonly Assembly DomainAssembly = typeof(AggregateRoot<>).Assembly;
    protected static readonly Assembly ApplicationAssembly = typeof(IApplicationDbContext).Assembly;
    protected static readonly Assembly InfrastructureAssembly = typeof(ApplicationDbContext).Assembly;
    protected static readonly Assembly PresentationAssembly = typeof(IWebApiMarker).Assembly;
}