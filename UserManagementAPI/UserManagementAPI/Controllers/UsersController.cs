using Microsoft.AspNetCore.Mvc;
using UserManagmentAPI.Application.DTOs.Users;
using UserManagmentAPI.Application.Interfaces;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _svc;
        public UsersController(IUserService svc) { _svc = svc; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserReadDto>>> GetAll() => Ok(await _svc.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserReadDto>> Get(int id)
            => (await _svc.GetAsync(id)) is { } dto ? Ok(dto) : NotFound();

        [HttpPost]
        public async Task<ActionResult<UserReadDto>> Create(UserCreateDto dto)
        {
            var created = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<UserReadDto>> Update(int id, UserUpdateDto dto)
            => (await _svc.UpdateAsync(id, dto)) is { } updated ? Ok(updated) : NotFound();

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
            => await _svc.DeleteAsync(id) ? NoContent() : NotFound();
    }
}
