using EventManager.ApiService.Data;

namespace EventManager.ApiService.Controllers.Attendee;

using EventManager.ApiService.Data;

public class AttendeesController(
    EventingDbContext dbContext
) : ApiBaseController;