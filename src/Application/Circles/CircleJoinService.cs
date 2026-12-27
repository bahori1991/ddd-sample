using Api.Application.Circles.Command;
using Api.Application.Circles.Exceptions;
using Api.Application.Users.Exceptions;
using Api.Domain.Circles;
using Api.Domain.Users;

namespace Api.Application.Circles;

public sealed class CircleJoinService(
    IUserRepository userRepository,
    ICircleRepository circleRepository
)
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly ICircleRepository _circleRepository = circleRepository;

    public async Task Handle(CircleJoinCommand command)
    {
        var memberId = UserId.Create(command.UserId);
        var member =
            await _userRepository.FindByIdAsync(memberId)
            ?? throw new UserNotFoundException(memberId);

        var circleId = CircleId.Create(command.CircleId);
        var circle =
            await _circleRepository.FindByIdAsync(circleId)
            ?? throw new CircleNotFoundException(circleId);

        // メンバーを追加
        circle.Join(member.Id);

        await _circleRepository.SaveAsync(circle);
    }
}
