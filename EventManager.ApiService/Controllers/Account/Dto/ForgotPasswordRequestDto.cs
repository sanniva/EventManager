namespace EventManager.ApiService.Controllers.Account.Dto;

using System.ComponentModel.DataAnnotations;

public sealed record ForgotPasswordRequestDto(
    [Required] [EmailAddress] string Email);