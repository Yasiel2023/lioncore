using Application.Commands.Users;
using Application.Queries.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all users
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Application.DTOs.UserDto>>> GetAllUsers()
    {
        var users = await _mediator.Send(new GetAllUsersQuery());
        return Ok(users);
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Application.DTOs.UserDto>> GetUser(int id)
    {
        var user = await _mediator.Send(new GetUserByIdQuery(id));
        
        if (user == null)
            return NotFound();

        return Ok(user);
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Application.DTOs.UserDto>> CreateUser([FromBody] Application.DTOs.CreateUserDto createUserDto)
    {
        try
        {
            var user = await _mediator.Send(new CreateUserCommand(createUserDto));
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Update an existing user
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Application.DTOs.UserDto>> UpdateUser(int id, [FromBody] Application.DTOs.UpdateUserDto updateUserDto)
    {
        if (id != updateUserDto.Id)
            return BadRequest("ID mismatch");

        try
        {
            var user = await _mediator.Send(new UpdateUserCommand(updateUserDto));
            return Ok(user);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Delete a user
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(int id)
    {
        var result = await _mediator.Send(new DeleteUserCommand(id));
        
        if (!result)
            return NotFound();

        return NoContent();
    }
}

