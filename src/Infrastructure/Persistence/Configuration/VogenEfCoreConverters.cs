using dotnet_codespaces.Domain.Heroes;
using dotnet_codespaces.Domain.Teams;
using Vogen;

namespace dotnet_codespaces.Infrastructure.Persistence.Configuration;

[EfCoreConverter<TeamId>]
[EfCoreConverter<HeroId>]
[EfCoreConverter<MissionId>]
internal sealed partial class VogenEfCoreConverters;