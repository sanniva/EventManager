using EventManager.ApiService.Data.Enums;

namespace EventManager.ApiService.Controllers.Event.Dto;

using EventManager.ApiService.Data.Enums;

public record EventResponseDto(
    Guid Id,
    string Title,
    string? Description,
    DateTime StartTime,
    DateTime EndTime,
    LocationType LocationType,
    string Location,
    bool ShowAttendees,
    Creator CreatedBy,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public sealed record Creator(Guid Id, string Name);