using CommunicationService.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;

namespace CommunicationService.Controllers;

public class BaseController : ControllerBase
{
    protected AppDbContext _db { get; init; }


    public BaseController(AppDbContext db)
    {
        _db = db;
    }

    protected Guid UserId => Guid.TryParse(User.FindFirst("id")?.Value, out var guid) ? guid : Guid.Empty;


}