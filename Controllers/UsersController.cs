using Microsoft.AspNetCore.Mvc;
using UserManagementApi.DTOs;
using UserManagementApi.Services;

namespace UserManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserReadDto>>> GetAllUsers()
    {
        var users = await userService.GetAllAsync();
        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserReadDto>> GetUserById(int id)
    {
        var user = await userService.GetByIdAsync(id);
        if (user is null)
        {
            return NotFound(new { Message = $"User with ID {id} was not found." });
        }

        return Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<UserReadDto>> CreateUser([FromBody] UserCreateDto userDto)
    {
        var createdUser = await userService.CreateAsync(userDto);
        return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UserUpdateDto userDto)
    {
        var updated = await userService.UpdateAsync(id, userDto);
        if (!updated)
        {
            return NotFound(new { Message = $"User with ID {id} was not found." });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var deleted = await userService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { Message = $"User with ID {id} was not found." });
        }

        return NoContent();
    }
}
