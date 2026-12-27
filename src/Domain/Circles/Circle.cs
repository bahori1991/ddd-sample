using Api.Domain.Users;
using Api.Primitives;

namespace Api.Domain.Circles;

public sealed class Circle : Entity<CircleId>
{
    private CircleName Name = null!;
    private readonly UserId Owner;
    private readonly List<UserId> Members = [];
    private const int MAX_MEMBERS_OF_CIRCLE = 30;

    // for EF Core
    private Circle() { }

    private Circle(CircleName name, UserId owner)
    {
        Name = name;
        Owner = owner;
        Members = [];
    }

    private Circle(CircleId id, CircleName name, UserId owner, List<UserId> members)
    {
        Id = id;
        Name = name;
        Owner = owner;
        Members = members;
    }

    public static Circle Create(CircleName name, UserId owner)
    {
        return new Circle(name, owner);
    }

    public static Circle Reconstitute(
        CircleId id,
        CircleName name,
        UserId owner,
        List<UserId> members
    )
    {
        return new Circle(id, name, owner, members);
    }

    public void ChangeCircleName(CircleName name)
    {
        Name = name;
    }

    public void Join(UserId memberId)
    {
        if (IsFull())
        {
            throw new CircleMemberIsFullException(Id);
        }

        if (IsMemberExists(memberId))
        {
            throw new CircleMemberAlreadyExistsException(Id, memberId);
        }

        Members.Add(memberId);
    }

    public bool IsMemberExists(UserId id)
    {
        return Members.Any(u => u == id);
    }

    public bool IsFull()
    {
        List<UserId> ownerAndMembers = [Owner, .. Members];
        return ownerAndMembers.Count >= MAX_MEMBERS_OF_CIRCLE;
    }

    public void Notify(ICircleNotification note)
    {
        note.Id(Id);
        note.Name(Name);
        note.Owner(Owner);
        note.Members(Members);
    }
}
