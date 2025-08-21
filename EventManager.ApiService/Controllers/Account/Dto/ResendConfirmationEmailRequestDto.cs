namespace EventManager.ApiService.Controllers.Account.Dto;

using System.ComponentModel.DataAnnotations;

public sealed record ResendConfirmationEmailRequestDto(
    [Required] [EmailAddress] string Email);