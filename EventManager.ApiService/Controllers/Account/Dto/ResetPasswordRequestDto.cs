namespace EventManager.ApiService.Controllers.Account.Dto;

using System.ComponentModel.DataAnnotations;

public sealed record ResetPasswordRequestDto(
    [Required] [EmailAddress] string Email,
    [Required] string ResetCode,
    [Required] string NewPassword);