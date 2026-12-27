using Api.Application.Circles.Command;
using Api.Application.Circles.Exceptions;
using Api.Application.Users.Exceptions;
using Api.Domain.Circles;
using Api.Domain.Users;

namespace Api.Application.Circles;

public sealed class CircleCreateService(
    IUserRepository userRepository,
    CircleService circleService,
    ICircleRepository circleRepository
)
{
    private readonly ICircleRepository _circleRepository = circleRepository;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly CircleService _circleService = circleService;

    public async Task Handle(CircleCreateCommand command)
    {
        var ownerId = UserId.Create(command.UserId);
        var owner =
            await _userRepository.FindByIdAsync(ownerId)
            ?? throw new UserNotFoundException(ownerId);

        var name = CircleName.Create(command.Name);

        if (await _circleService.Exists(name))
        {
            throw new CircleAlreadyExistsException(name);
        }

        var circle = Circle.Create(name, owner.Id);

        await _circleRepository.SaveAsync(circle);
    }
}
