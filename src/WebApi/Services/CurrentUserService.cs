using dotnet_codespaces.Application.Common.Interfaces;
using System.Security.Claims;

namespace dotnet_codespaces.WebApi.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public string? UserId => httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
}