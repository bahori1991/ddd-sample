using Api.Application.Users;
using Api.Application.Users.Command;
using Api.Presentation.Users.Requests;
using Api.Presentation.Users.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Api.Presentation.Users;

[ApiController]
[Route("api/users")]
public class UsersController(
    UserRegisterService registerService,
    UserGetService getService,
    UserUpdateService updateService,
    UserDeleteService deleteService
) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Register(RegisterUserRequest request)
    {
        await registerService.Handle(new UserRegisterCommand(request.Name));
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponse>> Get(long id)
    {
        var dto = await getService.Handle(new UserGetCommand(id));
        return dto is null ? NotFound() : Ok(UserResponse.From(dto));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, UpdateUserRequest request)
    {
        await updateService.Handle(new UserUpdateCommand(id, request.Name));
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(long id)
    {
        await deleteService.Handle(new UserDeleteCommand(id));
        return NoContent();
    }
}
