using Api.Domain.Users;

namespace Api.Domain.Circles;

public interface ICircleNotification
{
    void Id(CircleId id);
    void Name(CircleName name);
    void Owner(UserId owner);
    void Members(IReadOnlyList<UserId> members);
}
