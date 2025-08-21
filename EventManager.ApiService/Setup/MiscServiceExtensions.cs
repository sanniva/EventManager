using EventManager.ApiService.Services.CurrentUser;

namespace EventManager.ApiService.Setup;

public static class MiscServiceExtensions
{
    public static void AddXMiscServices(this IServiceCollection services)
    {
        services.AddScoped<CurrentUserService>();
    }
}