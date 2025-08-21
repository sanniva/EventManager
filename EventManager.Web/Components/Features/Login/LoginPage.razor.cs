using EventManager.Web.Components.Features.Login.Dtos;
using EventManager.Web.Components.Features.Login.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.FluentUI.AspNetCore.Components;

namespace EventManager.Web.Components.Features.Login;

public partial class LoginPage : ComponentBase
{
    private LoginModel LoginModel { get; } = new();

    [Inject] private NavigationManager NavigationManager { get; set; }
    [Inject] private IToastService ToastService { get; set; }
    [Inject] private ProtectedLocalStorage ProtectedLocalStorage { get; set; }
    [Inject] private IHttpClientFactory ClientFactory { get; set; }

    private async Task SubmitAsync()
    {
        var requestDto = new LoginRequestDto(LoginModel.Email, LoginModel.Password);
        var client = ClientFactory.CreateClient(Constants.HttpClients.EventingApi.Name);

        var response = await client.PostAsJsonAsync("api/account/login", requestDto);

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
            ArgumentNullException.ThrowIfNull(content);

            await ProtectedLocalStorage.SetAsync(nameof(Constants.UserContextKey.AccessToken), content.AccessToken);
            NavigationManager.NavigateTo("/event", replace: true);
            return;
        }

        try
        {
            var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            ToastService.ShowError(problemDetails?.Detail ?? Constants.ErrorMessages.SomethingWentWrong);
        }
        catch
        {
            ToastService.ShowError(Constants.ErrorMessages.SomethingWentWrong);
        }
    }
}