namespace Api.Application.Circles.Command;

public class CircleJoinCommand(long userId, long circleId)
{
    public long UserId { get; } = userId;
    public long CircleId { get; } = circleId;
}
