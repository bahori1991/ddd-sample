using Api.Domain.Users;

namespace Api.Domain.Circles;

public class CircleMemberAlreadyExistsException(CircleId circleId, UserId userId)
    : Exception($"サークル: '{circleId.Value}' には、ユーザー: '{userId.Value}' が存在しています")
{
    public CircleId CircleId { get; } = circleId;
    public UserId UserId { get; } = userId;
}
