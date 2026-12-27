namespace Api.Application.Circles.Command;

public class CircleInviteCommand(long fromUserId, long invitedUserId, long circleId)
{
    public long FromUserId { get; } = fromUserId;
    public long InvitedUserId { get; } = invitedUserId;
    public long CircleId { get; } = circleId;
}
