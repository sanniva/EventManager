using EventManager.Web.Components.Shared.Dtos;

namespace EventManager.Web.Components.Features.Login.Dtos;

public sealed record LoginResponseDto(string AccessToken, long ExpiresIn) 
    : AuthCredentials(AccessToken, ExpiresIn)
{
    public string? RefreshToken { get; set; }
}