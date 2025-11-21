namespace dotnet_codespaces.Application.Common.Interfaces;

public interface ICurrentUserService
{
    string? UserId { get; }
}