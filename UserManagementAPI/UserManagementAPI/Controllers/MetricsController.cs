using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Infrastructure.Data;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MetricsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public MetricsController(AppDbContext db) { _db = db; }

        [HttpGet("user-count")] // total users
        public async Task<ActionResult<int>> GetUserCount() => Ok(await _db.Users.CountAsync());

        [HttpGet("users-per-group")] // number of users per group
        public async Task<ActionResult<IEnumerable<object>>> GetUsersPerGroup()
        {
            var data = await _db.Groups
                .Select(g => new { GroupId = g.Id, GroupName = g.Name, UserCount = g.UserGroups.Count })
                .OrderByDescending(x => x.UserCount)
                .ToListAsync();
            return Ok(data);
        }
    }
}
