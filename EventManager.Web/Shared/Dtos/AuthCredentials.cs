namespace EventManager.Web.Components.Shared.Dtos;

public record AuthCredentials(
    string AccessToken,
    long ExpiresIn);