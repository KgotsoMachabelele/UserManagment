using Microsoft.AspNetCore.Mvc;
using UserManagmentAPI.Application.DTOs.Groups;
using UserManagmentAPI.Application.Interfaces;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GroupsController : ControllerBase
    {
        private readonly IGroupService _groupService;

        public GroupsController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GroupReadDto>>> GetAll() =>
            Ok(await _groupService.GetAllAsync());

        [HttpPost]
        public async Task<ActionResult<GroupReadDto>> Create(GroupCreateDto dto)
        {
            var result = await _groupService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<GroupReadDto>> Update(int id, GroupUpdateDto dto)
        {
            var result = await _groupService.UpdateAsync(id, dto);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _groupService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
