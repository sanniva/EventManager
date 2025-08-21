using EventManager.ApiService.Data.Enums;

namespace EventManager.ApiService.Controllers.Event.Dto;

using EventManager.ApiService.Data.Enums;

public sealed record AttendeeResponseDto(
    Guid AttendeeId,
    RsvpResponse Response,
    bool IsOrganizer,
    string? Comment,
    DateTime? RespondedAt,
    DateTime? UpdatedAt,
    AttendeeInfo Responder
);

public sealed record AttendeeInfo(
    Guid UserId,
    string Name
);