namespace EventManager.ApiService.Controllers.Account.Dto;

using System.ComponentModel.DataAnnotations;

public sealed record LoginRequestDto(
    [Required] [EmailAddress] string Email,
    string Password);