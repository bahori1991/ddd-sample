using Api.Application.Circles.Command;
using Api.Application.Circles.Exceptions;
using Api.Application.Users.Exceptions;
using Api.Domain.Circles;
using Api.Domain.Users;

namespace Api.Application.Circles;

public sealed class CircleInviteService(
    IUserRepository userRepository,
    ICircleRepository circleRepository
)
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly ICircleRepository _circleRepository = circleRepository;

    public async Task Handle(CircleInviteCommand command)
    {
        var fromUserId = UserId.Create(command.FromUserId);
        var fromUser =
            await _userRepository.FindByIdAsync(fromUserId)
            ?? throw new UserNotFoundException(fromUserId);

        var invitedUserId = UserId.Create(command.InvitedUserId);
        var invitedUser =
            await _userRepository.FindByIdAsync(invitedUserId)
            ?? throw new UserNotFoundException(invitedUserId);

        var circleId = CircleId.Create(command.CircleId);
        var circle =
            await _circleRepository.FindByIdAsync(circleId)
            ?? throw new CircleNotFoundException(circleId);
    }
}
